using PartyGame.Contracts.Pinpoint;
using PartyGame.Engine.Effects;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.Modes.Pinpoint;
using PartyGame.Engine.State;
using static PartyGame.Engine.Tests.Modes.Pinpoint.PinpointGames;

namespace PartyGame.Engine.Tests.Modes.Pinpoint;

/// <summary>
/// The transitions of a pinpoint round, and the inputs it rejects.
/// </summary>
public sealed class PinpointModeTests
{
    [Fact]
    public void Handle_ShowImage_ShowsItOnEveryScreenWithoutTheClue()
    {
        var state = Observing(Started());

        var url = state.Media.UrlOf(Map);
        Assert.Equal((url, null), (DisplayView(state).ImageUrl, DisplayView(state).Text));
        var phone = PlayerView(state, 1);
        Assert.Equal((url, true, PinpointQuestionPhase.Observing), (phone.ImageUrl, phone.Participating, phone.Phase));
    }

    [Fact]
    public void Handle_ShowClue_StartsTheCountdownForThePlayersRegistered()
    {
        var observing = Observing(Started());

        var transition = PinpointGames.Engine.Handle(observing, ShowClue(observing), Games.Context());

        var closeAt = Games.Now.AddSeconds(30);
        var timer = Assert.IsType<ScheduleTimer>(Assert.Single(transition.Effects));
        Assert.Equal((PinpointMode.AnswersTimer, closeAt), (timer.TimerId, timer.DueAt));
        var view = DisplayView(transition.State);
        Assert.Equal((MapQuestion.Text, closeAt.ToUnixTimeMilliseconds(), 0, 3), (view.Text, view.AnswersCloseAt, view.AnsweredCount, view.ParticipantCount));
    }

    [Fact]
    public void Handle_ShowClueOfAQuestionWithItsOwnTime_ClosesAfterIt()
    {
        var state = Answering(Accepted(Started(), Skip(Started())));

        Assert.Equal(Games.Now.AddSeconds(15), RoundOf(state).AnswersCloseAt);
    }

    [Fact]
    public void Handle_MarkerMoved_KeepsTheLastOneWithoutCountingItUntilConfirmed()
    {
        var state = Answering(Started());
        state = Accepted(state, Place(state, 1, 10, 20, confirmed: false));
        state = Accepted(state, Place(state, 1, 30.5, 40, confirmed: false));

        Assert.Equal((new PinpointSpot(30.5, 40), false), (PlayerView(state, 1).Marker, PlayerView(state, 1).Confirmed));
        Assert.Equal(0, DisplayView(state).AnsweredCount);
        Assert.Equal(new PinpointSpot(30.5, 40), GameMasterView(state).Markers[0].Spot);

        state = Accepted(state, Place(state, 1, 31, 41));
        Assert.Equal((new PinpointSpot(31, 41), true), (PlayerView(state, 1).Marker, PlayerView(state, 1).Confirmed));
        Assert.Equal(1, DisplayView(state).AnsweredCount);
    }

    [Fact]
    public void Handle_LastConfirmation_LocksTheMarkersAndStopsTheCountdown()
    {
        var state = Answering(Started(), (1, 10, 10), (2, 20, 20));

        var transition = PinpointGames.Engine.Handle(state, Place(state, 3, 30, 30), Games.Context());

        Assert.Equal(PinpointPhase.Locked, RoundOf(transition.State).Phase);
        Assert.Equal(PinpointMode.AnswersTimer, Assert.IsType<CancelTimer>(Assert.Single(transition.Effects)).TimerId);
        Assert.Null(DisplayView(transition.State).AnswersCloseAt);
    }

    [Fact]
    public void Handle_CountdownElapsed_LocksTheMarkersNotConfirmedToo()
    {
        var state = Answering(Started());
        state = Accepted(state, Place(state, 1, 50, 50, confirmed: false));
        state = Accepted(state, TimerElapsed(state));
        Assert.Equal(PinpointPhase.Locked, RoundOf(state).Phase);

        state = Accepted(state, Reveal(state));

        Assert.Equal((1000, 0), (state.Players[0].Score, state.Players[1].Score));
        Assert.Equal(["Max", "Léa"], DisplayView(state).Reveal!.WithoutMarker);
    }

    [Fact]
    public void Handle_Reveal_RanksTheMarkersAndAwardsThePoints()
    {
        // Given: on an image twice as wide as high, 10 % of the width for Zoé, 5 % of it (10 % of the height) for Max
        var state = Locked(Started(), (1, 60, 50), (2, 50, 60), (3, 0, 0));
        Assert.All(state.Players, player => Assert.Equal(0, player.Score));

        // When
        state = Accepted(state, Reveal(state));

        // Then: Max is the closest; Zoé is 5 % farther, a fifth of the falloff; Léa is too far
        Assert.Equal([800, 1000, 0], state.Players.Select(player => player.Score));
        Assert.Equal(
            [
                new PinpointRevealedMarker(1, "Max", new PinpointSpot(50, 60), 1000),
                new PinpointRevealedMarker(2, "Zoé", new PinpointSpot(60, 50), 800),
                new PinpointRevealedMarker(3, "Léa", new PinpointSpot(0, 0), 0),
            ],
            DisplayView(state).Reveal!.Markers);
        var phone = PlayerView(state, 1);
        Assert.Equal((new PinpointArea(50, 50, 0), 800), (phone.Target, phone.Points));
    }

    [Fact]
    public void Handle_PlayerJoinedAfterTheClue_PlaysFromTheNextQuestion()
    {
        var state = Accepted(Answering(Started()), Games.Join("Tom", player: 4));

        Assert.False(PlayerView(state, 4).Participating);
        AssertRejected(state, Place(state, 4, 10, 10), RejectionReason.NotParticipating);
        state = Accepted(state, TimerElapsed(state));
        state = Accepted(state, Reveal(state));
        Assert.Null(PlayerView(state, 4).Points);
        state = Accepted(state, Next(state));
        Assert.True(PlayerView(state, 4).Participating);
    }

    [Fact]
    public void Handle_NextQuestion_MovesOnThenEndsTheRound()
    {
        var state = Revealed(Started(), (1, 10, 10));
        state = Accepted(state, Next(state));
        Assert.Equal((2, PinpointPhase.Presentation), (RoundOf(state).QuestionNumber, RoundOf(state).Phase));
        Assert.Empty(RoundOf(state).Markers);

        state = Revealed(state);
        state = Accepted(state, Next(state));

        Assert.Equal(GamePhase.Finished, state.Phase);
    }

    [Fact]
    public void Handle_SkipWhileAnswering_StopsTheCountdownWithoutPoints()
    {
        var state = Answering(Started(), (1, 50, 50));

        var transition = PinpointGames.Engine.Handle(state, Skip(state), Games.Context());

        Assert.IsType<CancelTimer>(Assert.Single(transition.Effects));
        Assert.Equal(2, RoundOf(transition.State).QuestionNumber);
        Assert.All(transition.State.Players, player => Assert.Equal(0, player.Score));
    }

    [Theory]
    [InlineData(-0.1, 50)]
    [InlineData(100.1, 50)]
    [InlineData(50, -0.1)]
    [InlineData(50, 100.1)]
    [InlineData(double.NaN, 50)]
    [InlineData(50, double.PositiveInfinity)]
    public void Handle_MarkerOutsideTheImage_IsRejected(double x, double y)
    {
        var state = Answering(Started());

        AssertRejected(state, Place(state, 1, x, y), RejectionReason.MarkerOutsideImage);
    }

    [Fact]
    public void Handle_MarkerOutOfItsTime_IsRejected()
    {
        var started = Started();
        AssertRejected(started, Place(started, 1, 1, 1), RejectionReason.PhaseMismatch);
        var observing = Observing(started);
        AssertRejected(observing, Place(observing, 1, 1, 1), RejectionReason.PhaseMismatch);
        var answering = Answering(started, (1, 10, 10));
        AssertRejected(answering, Place(answering, 1, 1, 1), RejectionReason.AlreadyAnswered);
        AssertRejected(answering, Place(answering, 2, 1, 1, questionNumber: 2), RejectionReason.QuestionMismatch);
        AssertRejected(answering, Place(answering, 2, 1, 1, receivedAt: RoundOf(answering).AnswersCloseAt), RejectionReason.AnswerTooLate);
        var locked = Locked(started);
        AssertRejected(locked, Place(locked, 2, 1, 1), RejectionReason.PhaseMismatch);
    }

    [Fact]
    public void Handle_GameMasterIntentOutOfItsPhase_IsRejected()
    {
        var started = Started();
        var states = new[] { started, Observing(started), Answering(started), Locked(started), Revealed(started) };
        Func<GameState, int?, GameMasterRoundInput>[] intents = [ShowImage, ShowClue, Reveal, Next, Skip];
        PinpointPhase[][] accepted =
        [
            [PinpointPhase.Presentation],
            [PinpointPhase.Observing],
            [PinpointPhase.Locked],
            [PinpointPhase.Revealed],
            [PinpointPhase.Presentation, PinpointPhase.Observing, PinpointPhase.Answering, PinpointPhase.Locked],
        ];

        foreach (var state in states)
        {
            foreach (var (intent, phases) in intents.Zip(accepted))
            {
                AssertRejected(state, intent(state, 2), RejectionReason.QuestionMismatch);
                if (!phases.Contains(RoundOf(state).Phase))
                {
                    AssertRejected(state, intent(state, null), RejectionReason.PhaseMismatch);
                }
            }
        }
    }

    [Fact]
    public void Handle_ObsoleteTimer_IsRejected()
    {
        var answering = Answering(Started());
        AssertRejected(answering, TimerElapsed(answering, Games.Now), RejectionReason.UnexpectedTimer);
        var locked = Locked(Started());
        AssertRejected(locked, TimerElapsed(locked), RejectionReason.UnexpectedTimer);
    }

    [Fact]
    public void LocateMedia_ImageOfSeveralQuestions_NamesTheOneInProgress()
    {
        var round = Round(MapQuestion, PortraitQuestion, MapQuestion);

        Assert.Equal(1, Mode.LocateMedia(new PinpointRound(round, 0, PinpointPhase.Observing), Map));
        Assert.Equal(3, Mode.LocateMedia(new PinpointRound(round, 2, PinpointPhase.Observing), Map));
        Assert.Equal(2, Mode.LocateMedia(new PinpointRound(round, 0, PinpointPhase.Observing), Portrait));
        Assert.Null(Mode.LocateMedia(new PinpointRound(round, 0, PinpointPhase.Observing), new("images/autre.png")));
    }

    private static GameState Started() => PinpointGames.Started(Round(MapQuestion, PortraitQuestion), "Zoé", "Max", "Léa");

    private static void AssertRejected(GameState state, GameInput input, RejectionReason reason)
    {
        var transition = PinpointGames.Engine.Handle(state, input, Games.Context());
        Assert.Equal(reason, transition.Rejection);
        Assert.Empty(transition.Effects);
        Assert.Same(state.CurrentRound, transition.State.CurrentRound);
    }
}
