using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using PartyGame.Contracts;
using PartyGame.Contracts.Serialization;
using PartyGame.Server.Games;
using PartyGame.Server.Hubs;
using PartyGame.Server.Packs;
using PartyGame.Server.Tests.Packs;

namespace PartyGame.Server.Tests.Hubs;

/// <summary>
/// Teams created by the game master and joined by the players through the hub.
/// </summary>
public sealed class TeamsTests : IAsyncDisposable
{
    private const string Code = "482913";

    private readonly TempDirectory _logs = new();
    private readonly TempDirectory _packs = new();
    private readonly WebApplicationFactory<Program> _factory;

    public TeamsTests()
    {
        TestPacks.Write(_packs.Path, "soiree", TestPacks.Quiz("Soirée test", "Manche"));
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseScratchDirectory(_logs.Path)
            .UseSetting("GameMaster:Code", Code)
            .UseSetting(PacksOptions.DirectorySetting, _packs.Path));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private GameLoop Game => _factory.Services.GetRequiredService<GameLoop>();

    public async ValueTask DisposeAsync()
    {
        await _factory.DisposeAsync();
        _logs.Dispose();
        _packs.Dispose();
    }

    [Fact]
    public async Task ChooseTeam_TeamsCreatedByTheGameMaster_PlacesThePlayerOfTheConnection()
    {
        // Given
        await using var gameMaster = await ConnectGameMasterAsync();
        await using var zoe = await JoinAsync("Zoé");
        await using var max = await JoinAsync("Max");
        Assert.Null((await NameAsync(gameMaster, "Rennes"))?.Refusal);
        Assert.Null((await NameAsync(gameMaster, "Lutins"))?.Refusal);
        await FlushAsync(zoe);
        using var toZoe = new ReceivedSnapshots(zoe);

        // When
        var teams = Game.State.Teams;
        await SendAsync(zoe, GameHub.ChooseTeam, new ChooseTeamRequest(null, teams[1].Id));
        await SendAsync(gameMaster, GameHub.AssignTeam, new AssignTeamRequest(Game.State.Players[1].Id, teams[1].Id));
        await FlushAsync(zoe);

        // Then
        Assert.Equal(("Lutins", true), (toZoe.Player[^1].TeamName, toZoe.Player[^1].CanChooseTeam));
        Assert.Equal(["Zoé", "Max"], toZoe.Player[^1].Teams[1].Members);

        // The empty team keeps the game from starting, until it is deleted, then the lack of a second one.
        Assert.Equal(StartGameRefusal.TeamEmpty, await StartAsync(gameMaster));
        await SendAsync(gameMaster, GameHub.DeleteTeam, new DeleteTeamRequest(teams[1].Id));
        Assert.Equal(StartGameRefusal.NotEnoughTeams, await StartAsync(gameMaster));
        Assert.Null((await NameAsync(gameMaster, "Ours"))?.Refusal);
        Assert.Equal(StartGameRefusal.PlayersWithoutTeam, await StartAsync(gameMaster));
        await gameMaster.InvokeAsync(GameHub.DistributePlayers, Ct);
        Assert.Null(await StartAsync(gameMaster));
    }

    [Fact]
    public async Task NameTeam_InvalidOrTakenName_TellsWhy()
    {
        await using var gameMaster = await ConnectGameMasterAsync();
        await NameAsync(gameMaster, "Rennes");
        await NameAsync(gameMaster, "Lutins");
        var rennes = Game.State.Teams[0].Id;

        Assert.Equal(NameTeamRefusal.NameTaken, (await NameAsync(gameMaster, "RENNES"))?.Refusal);
        Assert.Equal(NameTeamRefusal.NameInvalid, (await NameAsync(gameMaster, " "))?.Refusal);
        Assert.Equal(NameTeamRefusal.NameTaken, (await RenameAsync(gameMaster, new RenameTeamRequest(rennes, "lutins")))?.Refusal);
        Assert.Null((await RenameAsync(gameMaster, new RenameTeamRequest(rennes, "Ours")))?.Refusal);
        Assert.Equal("Ours", Game.State.Teams[0].Name);
    }

    [Theory]
    [InlineData(GameHub.CreateTeam)]
    [InlineData(GameHub.RenameTeam)]
    [InlineData(GameHub.DeleteTeam)]
    [InlineData(GameHub.AssignTeam)]
    [InlineData(GameHub.ChooseTeam)]
    public async Task TeamIntent_MalformedMessage_IsIgnoredWithAWarning(string method)
    {
        await using var gameMaster = await ConnectGameMasterAsync();
        var version = Game.State.Version;

        await gameMaster.InvokeAsync(method, JsonDocument.Parse("""{ "unexpected": 1 }""").RootElement, Ct);

        Assert.Equal(version, Game.State.Version);
        Assert.Contains(LoggedEvent.ReadAll(_logs), e => e.Level == "Warning" && e.Line.Contains(method, StringComparison.Ordinal));
    }

    [Fact]
    public async Task TeamIntents_FromThoseWhoMayNot_AreIgnored()
    {
        // Given
        await using var gameMaster = await ConnectGameMasterAsync();
        await using var zoe = await JoinAsync("Zoé");
        await NameAsync(gameMaster, "Rennes");
        var team = Game.State.Teams[0].Id;
        var version = Game.State.Version;

        // When: a phone acts as the game master, and a console as a player
        Assert.Null(await NameAsync(zoe, "Pirates"));
        await SendAsync(zoe, GameHub.DeleteTeam, new DeleteTeamRequest(team));
        await SendAsync(zoe, GameHub.AssignTeam, new AssignTeamRequest(Game.State.Players[0].Id, team));
        await zoe.InvokeAsync(GameHub.DistributePlayers, Ct);
        await SendAsync(gameMaster, GameHub.ChooseTeam, new ChooseTeamRequest(null, team));

        // Then
        Assert.Equal(version, Game.State.Version);
    }

    private async Task<HubConnection> ConnectGameMasterAsync()
    {
        var connection = await HubClients.ConnectAsync(_factory);
        var result = await connection.InvokeAsync<AnnouncementResult>(GameHub.Announce, new Announcement(Role.GameMaster, Code), Ct);
        Assert.Null(result.Refusal);
        return connection;
    }

    private async Task<HubConnection> JoinAsync(string nickname)
    {
        var connection = await HubClients.ConnectAsync(_factory);
        var result = await connection.InvokeAsync<JoinResult>(GameHub.JoinGame, new JoinRequest(nickname), Ct);
        Assert.Null(result.Refusal);
        return connection;
    }

    private static async Task<StartGameRefusal?> StartAsync(HubConnection connection) =>
        (await connection.InvokeAsync<StartGameResult>(GameHub.StartGame, Ct)).Refusal;

    private static Task<NameTeamResult?> NameAsync(HubConnection connection, string name) =>
        connection.InvokeAsync<NameTeamResult?>(GameHub.CreateTeam, Json(new CreateTeamRequest(name)), Ct);

    private static Task<NameTeamResult?> RenameAsync(HubConnection connection, RenameTeamRequest request) =>
        connection.InvokeAsync<NameTeamResult?>(GameHub.RenameTeam, Json(request), Ct);

    private static Task SendAsync<T>(HubConnection connection, string method, T request) =>
        connection.InvokeAsync(method, Json(request), Ct);

    private static JsonElement Json<T>(T request) => JsonSerializer.SerializeToElement(request, ContractJsonOptions.Default);

    private Task FlushAsync(HubConnection connection) => HubClients.FlushAsync<GameHub>(_factory, connection);
}
