using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.DependencyInjection;
using PartyGame.Contracts;
using PartyGame.Server.Games;
using PartyGame.Server.Hubs;

namespace PartyGame.Server.Tests.Hubs;

public sealed class RemovePlayerTests : IAsyncDisposable
{
    private const string Code = "482913";

    private readonly TempDirectory _logs = new();
    private readonly WebApplicationFactory<Program> _factory;

    public RemovePlayerTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseScratchDirectory(_logs.Path)
            .UseSetting("GameMaster:Code", Code));
    }

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private GameLoop Game => _factory.Services.GetRequiredService<GameLoop>();

    public async ValueTask DisposeAsync()
    {
        await _factory.DisposeAsync();
        _logs.Dispose();
    }

    [Fact]
    public async Task RemovePlayer_AsGameMaster_TellsThePhoneAndDropsThePlayerEverywhere()
    {
        // Given
        await using var display = await HubClients.ConnectAsync(_factory);
        await using var gameMaster = await ConnectGameMasterAsync();
        await using var zoe = await HubClients.ConnectAsync(_factory);
        await using var max = await HubClients.ConnectAsync(_factory);
        using var toDisplay = new ReceivedSnapshots(display);
        using var toGameMaster = new ReceivedSnapshots(gameMaster);
        var removed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var _ = zoe.On(nameof(IGameClient.ReceivePlayerRemoved), () => removed.TrySetResult());
        await AnnounceAsync(display, Role.Display);
        var zoeId = await JoinAsync(zoe, "Zoé");
        var maxId = await JoinAsync(max, "Max");

        // When
        await RemoveAsync(gameMaster, zoeId);

        // Then
        await removed.Task.WaitAsync(TimeSpan.FromSeconds(10), Ct);
        await Task.WhenAll(FlushAsync(display), FlushAsync(gameMaster));
        Assert.Equal([maxId], toGameMaster.GameMaster[^1].Players.Select(p => p.Id));
        Assert.Equal(["Max"], toDisplay.Display[^1].Players.Select(p => p.Nickname));
        Assert.Contains(LoggedEvent.ReadAll(_logs), e => e.Template.Contains("removed from the lobby", StringComparison.Ordinal));
    }

    [Fact]
    public async Task RemovePlayer_RemovedPhone_RegistersAgainOnTheSameConnectionAndItsOldTokenIsUnknown()
    {
        // Given
        await using var gameMaster = await ConnectGameMasterAsync();
        await using var zoe = await HubClients.ConnectAsync(_factory);
        var joined = await zoe.InvokeAsync<JoinResult>(GameHub.JoinGame, new JoinRequest("Zoé"), Ct);
        await RemoveAsync(gameMaster, joined.PlayerId!.Value);

        // When
        var again = await zoe.InvokeAsync<JoinResult>(GameHub.JoinGame, new JoinRequest("Zoé"), Ct);
        await using var other = await HubClients.ConnectAsync(_factory);
        var resumed = await other.InvokeAsync<ResumeSessionResult>(GameHub.ResumeSession, new ResumeSessionRequest(joined.Token!), Ct);

        // Then
        Assert.Null(again.Refusal);
        Assert.NotEqual(joined.PlayerId, again.PlayerId);
        Assert.Equal(ResumeSessionRefusal.SessionUnknown, resumed.Refusal);
        Assert.Equal(again.PlayerId, Assert.Single(Game.State.Players).Id);
    }

    [Fact]
    public async Task RemovePlayer_UnknownPlayer_ChangesNothing()
    {
        // Given
        await using var gameMaster = await ConnectGameMasterAsync();
        await using var zoe = await HubClients.ConnectAsync(_factory);
        await JoinAsync(zoe, "Zoé");
        var state = Game.State;

        // When
        await RemoveAsync(gameMaster, new PlayerId(Guid.NewGuid()));

        // Then
        Assert.Same(state, Game.State);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(Role.Display)]
    public async Task RemovePlayer_NotAuthenticatedAsGameMaster_IsIgnored(Role? role)
    {
        // Given
        await using var connection = await HubClients.ConnectAsync(_factory);
        await using var zoe = await HubClients.ConnectAsync(_factory);
        if (role is { } announced)
        {
            await AnnounceAsync(connection, announced);
        }

        var zoeId = await JoinAsync(zoe, "Zoé");
        var state = Game.State;

        // When
        await RemoveAsync(connection, zoeId);

        // Then
        Assert.Same(state, Game.State);
        Assert.Contains(LoggedEvent.ReadAll(_logs), e => e.Template.Contains("not authenticated as game master", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("{}", "$")]
    [InlineData("""{ "playerId": "not a guid" }""", "$.playerId")]
    [InlineData("null", "$")]
    public async Task RemovePlayer_MalformedMessage_IsIgnoredAndLogsWarning(string message, string expectedPath)
    {
        // Given
        await using var gameMaster = await ConnectGameMasterAsync();
        using var json = JsonDocument.Parse(message);
        var state = Game.State;

        // When
        await gameMaster.InvokeAsync(GameHub.RemovePlayer, json.RootElement, Ct);

        // Then
        Assert.Same(state, Game.State);
        var warning = Assert.Single(LoggedEvent.ReadAll(_logs), e => e.Template.StartsWith("Malformed", StringComparison.Ordinal));
        Assert.Equal("Warning", warning.Level);
        Assert.Contains($"\"JsonPath\":\"{expectedPath}\"", warning.Line, StringComparison.Ordinal);
    }

    private async Task<HubConnection> ConnectGameMasterAsync()
    {
        var connection = await HubClients.ConnectAsync(_factory);
        await AnnounceAsync(connection, Role.GameMaster, Code);
        return connection;
    }

    private static async Task AnnounceAsync(HubConnection connection, Role role, string? code = null)
    {
        var result = await connection.InvokeAsync<AnnouncementResult>(GameHub.Announce, new Announcement(role, code), Ct);
        Assert.Null(result.Refusal);
    }

    private static async Task<PlayerId> JoinAsync(HubConnection connection, string nickname)
    {
        var result = await connection.InvokeAsync<JoinResult>(GameHub.JoinGame, new JoinRequest(nickname), Ct);
        Assert.Null(result.Refusal);
        return result.PlayerId!.Value;
    }

    private static Task RemoveAsync(HubConnection connection, PlayerId playerId) =>
        connection.InvokeAsync(GameHub.RemovePlayer, new RemovePlayerRequest(playerId), Ct);

    private Task FlushAsync(HubConnection connection) => HubClients.FlushAsync<GameHub>(_factory, connection);
}
