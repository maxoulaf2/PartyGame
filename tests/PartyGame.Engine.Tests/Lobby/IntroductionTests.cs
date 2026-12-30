using PartyGame.Contracts;
using PartyGame.Contracts.Packs;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.Packs;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Tests.Lobby;

/// <summary>
/// The slides of <c>global.json</c> the TV screen shows before the lobby, one after the other at the request of the game
/// master, while the phones register as usual.
/// </summary>
public sealed class IntroductionTests
{
    private static readonly MediaPath _image = new("intro/affiche-de-la-soiree.png");

    [Fact]
    public void Create_WithIntro_ShowsItsFirstSlideToTheTvAndTheGameMasterOnly()
    {
        // When
        var state = Games.Accepted(Introduced(), Games.Join("Zoé"));

        // Then
        var display = Games.Snapshots.ForDisplay(state);
        var gameMaster = Games.Snapshots.ForGameMaster(state);
        Assert.Equal((Phase.Lobby, Phase.Lobby), (display.Phase, gameMaster.Phase));
        Assert.Equal(new SlideView(1, 2, state.GlobalMedia.UrlOf(_image), VideoUrl: null, "Bienvenue"), display.Slide);
        Assert.Equal(display.Slide, gameMaster.Slide);
        Assert.True(gameMaster.PackCatalog!.HasIntro);
        Assert.Equal(Phase.Lobby, Games.Snapshots.ForPlayer(state, state.Players[0]).Phase);
    }

    [Fact]
    public void Create_WithoutIntro_OpensTheLobby()
    {
        // When
        var state = Games.NewLobby();

        // Then
        Assert.Null(state.IntroSlideIndex);
        Assert.Null(Games.Snapshots.ForDisplay(state).Slide);
        Assert.False(Games.Snapshots.ForGameMaster(state).PackCatalog!.HasIntro);
    }

    [Fact]
    public void Handle_NextIntroSlide_ShowsEachSlideThenTheLobby()
    {
        // When
        var second = Games.Accepted(Introduced(), Next(1));
        var lobby = Games.Accepted(second, Next(2));

        // Then
        Assert.Equal(new SlideView(2, 2, null, null, "Prêts ?"), Games.Snapshots.ForDisplay(second).Slide);
        Assert.Null(lobby.IntroSlideIndex);
        Assert.Null(Games.Snapshots.ForDisplay(lobby).Slide);
    }

    [Fact]
    public void Handle_NextIntroSlideSkippingTheRest_OpensTheLobby() =>
        Assert.Null(Games.Accepted(Introduced(), Next(1, skipRest: true)).IntroSlideIndex);

    [Fact]
    public void Handle_NextIntroSlideTwice_MovesOnOnce() =>
        AssertRejected(RejectionReason.SlideMismatch, Games.Accepted(Introduced(), Next(1)), Next(1));

    [Fact]
    public void Handle_NextIntroSlideOnceOver_IsRejected() => AssertRejected(RejectionReason.NoSlideShown, Over(), Next(1));

    [Fact]
    public void Handle_StartGameDuringTheIntro_IsRejected() =>
        AssertRejected(RejectionReason.IntroInProgress, Games.Accepted(Introduced(), Games.Join("Zoé")), Games.Start());

    [Fact]
    public void Handle_StartPreviewDuringTheIntro_IsRejected() =>
        AssertRejected(RejectionReason.IntroInProgress, Introduced(), new StartPreview(Games.PackId, Games.Now));

    [Fact]
    public void Handle_ReplayIntro_StartsOverAndEndsThePreview()
    {
        // Given
        var previewed = Games.Accepted(Over(), new StartPreview(Games.PackId, Games.Now));

        // When
        var state = Games.Accepted(previewed, new ReplayIntro(Games.Now));

        // Then
        Assert.Equal((0, null), (state.IntroSlideIndex, state.Preview));
    }

    [Fact]
    public void Handle_ReplayIntroDuringTheIntro_IsRejected() =>
        AssertRejected(RejectionReason.IntroInProgress, Games.Accepted(Introduced(), Next(1)), new ReplayIntro(Games.Now));

    [Fact]
    public void Handle_ReplayIntroWithoutAny_IsRejected() =>
        AssertRejected(RejectionReason.IntroMissing, Games.NewLobby(), new ReplayIntro(Games.Now));

    [Fact]
    public void Handle_ReplayIntroOnceStarted_IsRejected() =>
        AssertRejected(RejectionReason.GameAlreadyStarted, Games.InPhase(GamePhase.Round, "Zoé"), new ReplayIntro(Games.Now));

    [Fact]
    public void Handle_PacksLoadedDuringTheIntro_StartsItOver()
    {
        // When
        var state = Games.Accepted(Games.Accepted(Introduced(), Next(1)), new PacksLoaded(CatalogWith(Slide("Nouvelle version"))));

        // Then
        Assert.Equal(new SlideView(1, 1, null, null, "Nouvelle version"), Games.Snapshots.ForDisplay(state).Slide);
    }

    [Fact]
    public void Handle_PacksLoadedWithoutIntroAnymore_OpensTheLobby() =>
        Assert.Null(Games.Accepted(Introduced(), new PacksLoaded(CatalogWith())).IntroSlideIndex);

    [Fact]
    public void Handle_PacksLoadedOnceTheIntroIsOver_StaysInTheLobby() =>
        Assert.Null(Games.Accepted(Over(), new PacksLoaded(CatalogWith(Slide("Nouvelle version")))).IntroSlideIndex);

    [Fact]
    public void Handle_ReturnToLobby_DoesNotPlayTheIntroAgain()
    {
        // Given
        var played = Games.PlayedUpTo(GamePhase.Round, Games.Accepted(Over(), Games.Join("Zoé")));

        // When
        var state = Games.Accepted(played, Games.ReturnToLobby(played));

        // Then
        Assert.Equal((GamePhase.Lobby, null), (state.Phase, state.IntroSlideIndex));
    }

    [Fact]
    public void Handle_SavedGameFound_ShowsTheIntroOnlyOnceDiscarded()
    {
        // Given
        var saved = Games.InPhase(GamePhase.Round, "Zoé");
        var pending = Pending(saved);

        // When
        var discarded = Games.Accepted(pending, Games.Discard(pending));
        var resumed = Games.Accepted(pending, Games.Resume(pending));

        // Then
        Assert.Null(Games.Snapshots.ForDisplay(pending).Slide);
        Assert.Equal(0, discarded.IntroSlideIndex);
        Assert.Null(resumed.IntroSlideIndex);
    }

    [Fact]
    public void Handle_ResumeOfALobbySavedDuringTheIntro_GoesBackToItsSlide()
    {
        // Given
        var pending = Pending(Games.Accepted(Introduced(), Next(1)));

        // When
        var resumed = Games.Accepted(pending, Games.Resume(pending));

        // Then
        Assert.Equal(1, resumed.IntroSlideIndex);
    }

    /// <summary>A server just started with an introduction of two slides, on the first one.</summary>
    internal static GameState Introduced() =>
        GameState.Create(new GameId(new Guid(1, 0, 0, new byte[8])), Games.JoinAddressCandidates[0].Address, Games.JoinAddressCandidates, _catalog, new Random(42));

    private static readonly PackCatalog _catalog = CatalogWith(new Slide { Image = _image, Text = "Bienvenue" }, Slide("Prêts ?"));

    private static GameState Over() => Games.Accepted(Introduced(), Next(1, skipRest: true));

    private static GameState Pending(GameState saved) =>
        GameState.CreateResumePending(new GameId(Guid.NewGuid()), null, [], _catalog, new Random(42), new PendingGame(saved, Games.SavedAt, []));

    private static NextIntroSlide Next(int slideNumber, bool skipRest = false) => new(slideNumber, skipRest, Games.Now);

    private static Slide Slide(string text) => new() { Text = text };

    private static PackCatalog CatalogWith(params Slide[] slides) =>
        new(Games.PackDirectory, [Games.Pack])
        {
            Global = new GlobalSettings(new GlobalDescriptor { FormatVersion = 1, Intro = [.. slides] }, [])
            {
                Media = [.. slides.Select(slide => slide.Image).OfType<MediaPath>()],
            },
        };

    private static void AssertRejected(RejectionReason reason, GameState state, GameInput input)
    {
        var transition = Games.Engine.Handle(state, input, Games.Context());
        Assert.Equal(reason, transition.Rejection);
        Assert.Same(state, transition.State);
    }
}
