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
/// The slides shown full screen on the TV screen before a round, which the game master moves on from.
/// </summary>
public sealed class SlidesTests : IAsyncDisposable
{
    private const string Code = "482913";
    private const string Image = "gags/chat-qui-rate-son-saut.png";
    private const string Caption = "Le félin manque sa cible";
    private const string Punchline = "Pourquoi les plongeurs plongent-ils en arrière ?";

    private readonly TempDirectory _logs = new();
    private readonly TempDirectory _packs = new();
    private readonly WebApplicationFactory<Program> _factory;

    public SlidesTests()
    {
        TestPacks.Write(_packs.Path, "soiree", TestPacks.QuizWithSlides("Soirée test", Image, Caption, Punchline));
        TestPacks.WriteMedia(_packs.Path, "soiree", Image, [0x89, 0x50, 0x4E, 0x47]);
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
    public async Task NextSlide_AsGameMaster_ShowsEachSlideOnTheTvThenAnnouncesTheRound()
    {
        // Given
        await using var display = await HubClients.ConnectAsync(_factory);
        await using var gameMaster = await ConnectAsync(Role.GameMaster, Code);
        await using var zoe = await HubClients.ConnectAsync(_factory);
        Assert.Null((await display.InvokeAsync<AnnouncementResult>(GameHub.Announce, new Announcement(Role.Display, null), Ct)).Refusal);
        Assert.Null((await zoe.InvokeAsync<JoinResult>(GameHub.JoinGame, new JoinRequest("Zoé"), Ct)).Refusal);
        using var toDisplay = new ReceivedSnapshots(display);
        using var toGameMaster = new ReceivedSnapshots(gameMaster);
        using var toZoe = new ReceivedSnapshots(zoe);

        // When: the game starts on the first slide, the game master moves on twice
        Assert.Null((await gameMaster.InvokeAsync<StartGameResult>(GameHub.StartGame, Ct)).Refusal);
        await Task.WhenAll(FlushAsync(display), FlushAsync(gameMaster), FlushAsync(zoe));
        var first = (toDisplay.Display[^1], toGameMaster.GameMaster[^1], toZoe.Player[^1]);
        var roundId = Game.State.CurrentRound!.Id;
        await gameMaster.InvokeAsync(GameHub.NextSlide, Message(new NextSlideRequest(roundId, 1, SkipRest: false)), Ct);
        await Task.WhenAll(FlushAsync(display), FlushAsync(gameMaster));
        var second = (toDisplay.Display[^1], toGameMaster.GameMaster[^1]);
        await gameMaster.InvokeAsync(GameHub.NextSlide, Message(new NextSlideRequest(roundId, 2, SkipRest: false)), Ct);
        await Task.WhenAll(FlushAsync(display), FlushAsync(gameMaster), FlushAsync(zoe));

        // Then: the TV and the console see the slide, the phone waits
        Assert.Equal((Phase.Slide, Phase.Slide, Phase.Slide), (first.Item1.Phase, first.Item2.Phase, first.Item3.Phase));
        Assert.Equal(first.Item1.Slide, first.Item2.Slide);
        Assert.Equal((1, 2, Caption, null), (first.Item1.Slide!.Number, first.Item1.Slide.Count, first.Item1.Slide.Text, first.Item1.Slide.VideoUrl));
        Assert.StartsWith("/media/", first.Item1.Slide.ImageUrl, StringComparison.Ordinal);
        Assert.Equal(new SlideView(2, 2, null, null, Punchline), second.Item1.Slide);
        Assert.Equal((Phase.RoundIntro, null), (toDisplay.Display[^1].Phase, toDisplay.Display[^1].Slide));
        Assert.Equal(Phase.RoundIntro, toZoe.Player[^1].Phase);

        // Neither the slides, nor where the image lies, reach the phone; the punchline shows only once its turn comes.
        LeakAssert.NoSecretReceived(Viewer.PhoneOf("Zoé"), toZoe.Json, new Secret(Caption, Audience.Players), new Secret(Punchline, Audience.Players), new Secret("chat-qui-rate-son-saut", Audience.Everyone));
        LeakAssert.NoSecretReceived(Viewer.Display, toDisplay.Json.Take(toDisplay.Json.Count - 2), new Secret(Punchline, Audience.Everyone));
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"roundId":"pas-un-guid","slideNumber":1,"skipRest":false}""")]
    [InlineData("null")]
    public async Task NextSlide_Malformed_IsIgnoredWithAWarning(string json)
    {
        // Given
        await using var gameMaster = await ConnectAsync(Role.GameMaster, Code);
        await using var zoe = await HubClients.ConnectAsync(_factory);
        Assert.Null((await zoe.InvokeAsync<JoinResult>(GameHub.JoinGame, new JoinRequest("Zoé"), Ct)).Refusal);
        Assert.Null((await gameMaster.InvokeAsync<StartGameResult>(GameHub.StartGame, Ct)).Refusal);
        var state = Game.State;

        // When
        await gameMaster.InvokeAsync(GameHub.NextSlide, JsonDocument.Parse(json).RootElement, Ct);

        // Then
        Assert.Same(state, Game.State);
        Assert.Contains(
            LoggedEvent.ReadAll(_logs),
            e => e.Level == "Warning" && e.Template.StartsWith("Malformed", StringComparison.Ordinal)
                && e.Line.Contains(GameHub.NextSlide, StringComparison.Ordinal));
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
