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
using PartyGame.Tests.Shared.Leaks;

namespace PartyGame.Server.Tests.Hubs;

/// <summary>
/// The slides of <c>global.json</c> shown full screen on the TV screen before the lobby, which the game master moves on from.
/// </summary>
public sealed class IntroTests : IAsyncDisposable
{
    private const string Code = "482913";

    private readonly TempDirectory _logs = new();
    private readonly TempDirectory _packs = new();
    private readonly WebApplicationFactory<Program> _factory;

    public IntroTests()
    {
        TestPacks.Write(_packs.Path, "soiree", TestPacks.Quiz("Soirée test", "Échauffement"));
        File.WriteAllText(
            Path.Combine(_packs.Path, "global.json"),
            """{ "formatVersion": 1, "intro": [{ "text": "Bienvenue à la soirée" }, { "text": "Rangez vos téléphones" }] }""");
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
    public async Task NextIntroSlide_AsGameMaster_ShowsEachSlideOnTheTvThenTheLobbyAndReplaysIt()
    {
        // Given: a phone registers during the introduction
        await using var display = await ConnectAsync(Role.Display, code: null);
        await using var gameMaster = await ConnectAsync(Role.GameMaster, Code);
        await using var zoe = await HubClients.ConnectAsync(_factory);
        using var toDisplay = new ReceivedSnapshots(display);
        using var toZoe = new ReceivedSnapshots(zoe);
        Assert.Null((await zoe.InvokeAsync<JoinResult>(GameHub.JoinGame, new JoinRequest("Zoé"), Ct)).Refusal);
        await FlushAsync(display);
        var first = toDisplay.Display[^1];

        // When
        var refused = await gameMaster.InvokeAsync<StartGameResult>(GameHub.StartGame, Ct);
        await gameMaster.InvokeAsync(GameHub.NextIntroSlide, Message(new NextIntroSlideRequest(1, SkipRest: false)), Ct);
        await FlushAsync(display);
        var second = toDisplay.Display[^1];
        await gameMaster.InvokeAsync(GameHub.NextIntroSlide, Message(new NextIntroSlideRequest(2, SkipRest: false)), Ct);
        await FlushAsync(display);
        var lobby = toDisplay.Display[^1];
        await gameMaster.InvokeAsync(GameHub.ReplayIntro, Ct);
        await Task.WhenAll(FlushAsync(display), FlushAsync(zoe));

        // Then
        Assert.Equal(StartGameRefusal.IntroInProgress, refused.Refusal);
        Assert.Equal((Phase.Lobby, new SlideView(1, 2, null, null, "Bienvenue à la soirée")), (first.Phase, first.Slide));
        Assert.Equal(new SlideView(2, 2, null, null, "Rangez vos téléphones"), second.Slide);
        Assert.Equal((Phase.Lobby, null), (lobby.Phase, lobby.Slide));
        Assert.Equal(1, toDisplay.Display[^1].Slide?.Number);
        LeakAssert.NoSecretReceived(
            Viewer.PhoneOf("Zoé"),
            toZoe.Json,
            new Secret("Bienvenue à la soirée", Audience.Players),
            new Secret("Rangez vos téléphones", Audience.Players));
    }

    [Fact]
    public async Task IntroIntents_WithoutTheGameMasterCode_AreIgnored()
    {
        // Given
        await using var zoe = await HubClients.ConnectAsync(_factory);
        var state = Game.State;

        // When
        await Record.ExceptionAsync(() => zoe.InvokeAsync(GameHub.NextIntroSlide, Message(new NextIntroSlideRequest(1, SkipRest: true)), Ct));

        // Then
        Assert.Same(state, Game.State);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"slideNumber":"un","skipRest":false}""")]
    [InlineData("null")]
    public async Task NextIntroSlide_Malformed_IsIgnoredWithAWarning(string json)
    {
        // Given
        await using var gameMaster = await ConnectAsync(Role.GameMaster, Code);
        var state = Game.State;

        // When
        await gameMaster.InvokeAsync(GameHub.NextIntroSlide, JsonDocument.Parse(json).RootElement, Ct);

        // Then
        Assert.Same(state, Game.State);
        Assert.Contains(
            LoggedEvent.ReadAll(_logs),
            e => e.Level == "Warning" && e.Template.StartsWith("Malformed", StringComparison.Ordinal)
                && e.Line.Contains(GameHub.NextIntroSlide, StringComparison.Ordinal));
    }

    private static JsonElement Message<T>(T message) => JsonSerializer.SerializeToElement(message, ContractJsonOptions.Default);

    private async Task<HubConnection> ConnectAsync(Role role, string? code)
    {
        var connection = await HubClients.ConnectAsync(_factory);
        Assert.Null((await connection.InvokeAsync<AnnouncementResult>(GameHub.Announce, new Announcement(role, code), Ct)).Refusal);
        return connection;
    }

    private Task FlushAsync(HubConnection connection) => HubClients.FlushAsync<GameHub>(_factory, connection);
}
