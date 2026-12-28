using PartyGame.Contracts;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Tests.Rounds;

/// <summary>
/// The slides shown full screen on the TV screen before a round is announced, one after the other at the request of the
/// game master.
/// </summary>
public sealed class SlideTests
{
    [Fact]
    public void Handle_StartGameWithSlidesBeforeTheFirstRound_ShowsTheFirstSlideToTheTvAndTheGameMasterOnly()
    {
        // Given / When
        var state = Started();

        // Then
        Assert.Equal((GamePhase.RoundIntro, 0), (state.Phase, state.CurrentRound!.SlideIndex));
        var display = Games.Snapshots.ForDisplay(state);
        var gameMaster = Games.Snapshots.ForGameMaster(state);
        var player = Games.Snapshots.ForPlayer(state, state.Players[0]);
        Assert.Equal((Phase.Slide, Phase.Slide, Phase.Slide), (display.Phase, gameMaster.Phase, player.Phase));
        var expected = new SlideView(1, 3, state.Media.UrlOf(Games.SlideImage), VideoUrl: null, Games.SlideCaption);
        Assert.Equal(expected, display.Slide);
        Assert.Equal(expected, gameMaster.Slide);
        Assert.Null(display.RoundView);
    }

    [Fact]
    public void Handle_NextSlide_ShowsTheNextOne()
    {
        // Given
        var state = Started();

        // When
        var transition = Games.Engine.Handle(state, Games.NextSlide(state), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        Assert.Equal(1, transition.State.CurrentRound!.SlideIndex);
        Assert.Equal(
            new SlideView(2, 3, ImageUrl: null, transition.State.Media.UrlOf(Games.SlideVideo), Text: null),
            Games.Snapshots.ForDisplay(transition.State).Slide);
    }

    [Fact]
    public void Handle_NextSlideOnTheLast_AnnouncesTheRound()
    {
        // Given
        var state = Games.Accepted(Started(), Games.NextSlide(Started()));
        state = Games.Accepted(state, Games.NextSlide(state));

        // When
        var transition = Games.Engine.Handle(state, Games.NextSlide(state), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        Assert.Null(transition.State.CurrentRound!.SlideIndex);
        var display = Games.Snapshots.ForDisplay(transition.State);
        Assert.Equal((Phase.RoundIntro, null), (display.Phase, display.Slide));
    }

    [Fact]
    public void Handle_NextSlideSkippingTheRest_AnnouncesTheRound()
    {
        // Given
        var state = Started();

        // When
        var transition = Games.Engine.Handle(state, Games.NextSlide(state, skipRest: true), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        Assert.Equal((GamePhase.RoundIntro, null), (transition.State.Phase, transition.State.CurrentRound!.SlideIndex));
    }

    [Fact]
    public void Handle_NextSlideTwice_MovesOnOnce()
    {
        // Given
        var shown = Started();
        var state = Games.Accepted(shown, Games.NextSlide(shown));

        // When
        var transition = Games.Engine.Handle(state, Games.NextSlide(shown), Games.Context());

        // Then
        Assert.Equal(RejectionReason.SlideMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_NextSlideNamingAnotherRound_IsRejected()
    {
        // Given
        var state = Started();

        // When
        var transition = Games.Engine.Handle(state, new NextSlide(new RoundId(Guid.NewGuid()), 1, SkipRest: false, Games.Now), Games.Context());

        // Then
        Assert.Equal(RejectionReason.RoundMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Theory]
    [InlineData(GamePhase.Lobby)]
    [InlineData(GamePhase.RoundIntro)]
    [InlineData(GamePhase.Round)]
    [InlineData(GamePhase.BetweenRounds)]
    [InlineData(GamePhase.Finished)]
    public void Handle_NextSlideWithoutSlideShown_IsRejected(GamePhase phase)
    {
        // Given: the slides skipped once the round is announced, or a pack without any
        var state = phase == GamePhase.RoundIntro
            ? Games.SlidesSkipped(Started())
            : Games.PlayedUpTo(phase, Games.SlideLobbyWith("Zoé"));
        var roundId = state.CurrentRound?.Id ?? new RoundId(Guid.NewGuid());

        // When
        var transition = Games.Engine.Handle(state, new NextSlide(roundId, 1, SkipRest: false, Games.Now), Games.Context());

        // Then
        Assert.Equal(RejectionReason.NoSlideShown, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_StartRoundDuringTheSlides_IsRejected()
    {
        // Given
        var state = Started();

        // When
        var transition = Games.Engine.Handle(state, Games.StartRound(state), Games.Context());

        // Then
        Assert.Equal(RejectionReason.SlidesInProgress, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_NextSlideWhilePaused_IsRejected()
    {
        // Given
        var state = Games.Accepted(Started(), new PauseGame(Started().GameId, Paused: true, Games.Now));

        // When
        var transition = Games.Engine.Handle(state, Games.NextSlide(state), Games.Context());

        // Then
        Assert.Equal(RejectionReason.GamePaused, transition.Rejection);
    }

    [Fact]
    public void Handle_NextRoundWithSlides_ShowsItsFirstSlide()
    {
        // Given
        var state = Games.PlayedUpTo(GamePhase.BetweenRounds, Games.SlideLobbyWith("Zoé"));

        // When
        var transition = Games.Engine.Handle(state, Games.NextRound(state), Games.Context(seed: 43));

        // Then
        Assert.Equal((1, 0), (transition.State.CurrentRound!.Index, transition.State.CurrentRound.SlideIndex));
        Assert.Equal(new SlideView(1, 1, null, null, Games.SlideTeaser), Games.Snapshots.ForGameMaster(transition.State).Slide);
    }

    [Fact]
    public void ForDisplay_PreviewOfARoundWithSlides_ShowsItsSlidesFirst()
    {
        // Given
        var lobby = Games.Accepted(Games.LobbyWith("Zoé"), Games.Loaded(Games.Pack, Games.SlidePack()));
        var state = Games.Accepted(lobby, new StartPreview("humour", Games.Now));

        // When
        var slide = Games.Snapshots.ForDisplay(state).Preview!;
        var step = Games.Snapshots.ForDisplay(Games.Accepted(state, new ShowPreviewStep(1, 4, PlayExcerpt: false, Games.Now))).Preview!;

        // Then
        Assert.Equal((new RoundStep(1, 3 + FakeMode.PreviewStepCount), null), (slide.Step, slide.View));
        Assert.Equal(new SlideView(1, 3, state.Preview!.Media.UrlOf(Games.SlideImage), null, Games.SlideCaption), slide.Slide);
        Assert.Equal(new RoundStep(4, 3 + FakeMode.PreviewStepCount), step.Step);
        Assert.NotNull(step.View);
        Assert.Null(step.Slide);
    }

    [Fact]
    public void Handle_ShowPreviewStepPastTheSlidesAndTheStepsOfTheRound_IsRejected()
    {
        // Given
        var lobby = Games.Accepted(Games.LobbyWith("Zoé"), Games.Loaded(Games.Pack, Games.SlidePack()));
        var state = Games.Accepted(lobby, new StartPreview("humour", Games.Now));

        // When
        var transition = Games.Engine.Handle(state, new ShowPreviewStep(1, 4 + FakeMode.PreviewStepCount, PlayExcerpt: false, Games.Now), Games.Context());

        // Then
        Assert.Equal(RejectionReason.PreviewStepUnknown, transition.Rejection);
    }

    /// <summary>A game of <see cref="Games.SlidePack"/>, just started: the first slide of the first round is shown.</summary>
    private static GameState Started() => Games.Accepted(Games.SlideLobbyWith("Zoé"), Games.Start());
}
