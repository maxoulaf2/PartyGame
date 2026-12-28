using PartyGame.Contracts.Buzzer;
using PartyGame.Contracts.Packs;
using PartyGame.Contracts.Top;
using PartyGame.Engine.Effects;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.Modes.Top;
using PartyGame.Engine.State;
using EngineBuzzer = PartyGame.Engine.Modes.Common.Buzzer;

namespace PartyGame.Engine.Tests.Modes.Top;

/// <summary>
/// A question of a top round: asked by the game master, which opens the buzzer, then answered out loud by the players who
/// buzz, each answer revealing one of the ranking or blocking its player for a while.
/// </summary>
public sealed class TopModeTests
{
    private static readonly string[] _players = ["Zoé", "Max", "Léa"];

    private static readonly TopRoundDescriptor _round =
        TopGames.Round(TopGames.FilmQuestion, TopGames.IllustratedQuestion, TopGames.LastQuestion);

    private static GameState NewGame => TopGames.Started(_round, _players);

    [Theory]
    [InlineData(1, 4, 500)]
    [InlineData(2, 4, 400)]
    [InlineData(4, 4, 200)]
    [InlineData(2, 3, 350)]
    [InlineData(2, 2, 200)]
    [InlineData(1, 10, 500)]
    [InlineData(2, 10, 467)] // 300 × 8 / 9 = 266.67
    public void PointsOf_Rank_AddsTheBonusInProportionOfTheAnswersBelow(int rank, int count, int expected) =>
        Assert.Equal(expected, TopMode.PointsOf(_round, rank, count));

    [Fact]
    public void Validate_RoundWithinItsConstraints_ReportsNothing() =>
        Assert.Empty(TopGames.Mode.Validate(_round, "$.rounds[0]"));

    [Fact]
    public void Validate_AnswersTooLongOrRepeated_ReportsEach()
    {
        // Given: an empty answer, one of 61 characters, and one repeating another once normalized
        var round = TopGames.Round(
            TopGames.FilmQuestion,
            TopGames.LastQuestion with { Answers = ["Inde", "", new string('x', 61), "l'inde !"] });

        // When
        var problems = TopGames.Mode.Validate(round, "$.rounds[1]");

        // Then
        Assert.Equal(
            [
                "TopAnswerLengthOutOfRange $.rounds[1].questions[1].answers[1] max=60",
                "TopAnswerLengthOutOfRange $.rounds[1].questions[1].answers[2] max=60",
                "TopAnswerDuplicated $.rounds[1].questions[1].answers[3] answer=l'inde !",
            ],
            problems.Select(p => $"{p.Code} {p.Path} {string.Join(",", p.Parameters.Select(kv => $"{kv.Key}={kv.Value}"))}"));
    }

    [Fact]
    public void Start_Round_AnnouncesTheFirstQuestionBuzzerClosed()
    {
        // When
        var transition = TopGames.Mode.Start(_round, Games.NewLobby(), Games.Context());

        // Then
        var round = Assert.IsType<TopRound>(transition.State);
        Assert.Equal((1, TopPhase.Ready), (round.QuestionNumber, round.Phase));
        Assert.Empty(transition.Effects);
    }

    [Fact]
    public void Handle_AskQuestion_OpensTheBuzzerAndShowsTheQuestionWithItsHiddenRanking()
    {
        // When
        var state = TopGames.Asked(NewGame);

        // Then
        Assert.Equal(TopPhase.Open, TopGames.RoundOf(state).Phase);
        var view = Assert.IsType<TopDisplayView>(TopGames.Snapshots.ForDisplay(state).RoundView);
        Assert.Equal(TopGames.FilmQuestion.Text, view.Text);
        Assert.Equal([1, 2, 3, 4], view.Answers.Select(a => a.Rank));
        Assert.All(view.Answers, answer => Assert.Null(answer.Text));
    }

    [Fact]
    public void Handle_EarliestPressAfterArbitration_HasTheHand()
    {
        // When
        var state = TopGames.Answering(NewGame, (2, 40), (3, 10));

        // Then
        var round = TopGames.RoundOf(state);
        Assert.Equal((TopPhase.Answering, Games.PlayerIdOf(3)), (round.Phase, round.Buzzer.Winner));
    }

    [Fact]
    public void Handle_JudgeAnswerOfTheRanking_RevealsItAwardsItsPointsAndReopensTheBuzzer()
    {
        // Given
        var state = TopGames.Answering(NewGame, (2, 0));

        // When
        var transition = TopGames.Handled(state, TopGames.Judge(state, rank: 2));

        // Then
        var round = TopGames.RoundOf(transition.State);
        Assert.Equal([0, 400, 0], transition.State.Players.Select(player => player.Score));
        Assert.Equal((TopPhase.Open, 2), (round.Phase, round.Buzzer.Opening));
        var view = Assert.IsType<TopDisplayView>(TopGames.Snapshots.ForDisplay(transition.State).RoundView);
        Assert.Equal(new TopAnswerView(2, "Bienvenue chez les Ch'tis", 400, true, "Max"), view.Answers[1]);
        Assert.Null(view.Answers[0].Text);
    }

    [Fact]
    public void Handle_JudgeAnswerWithAQueue_HandsOverToTheNextWithoutReopening()
    {
        // Given: Max pressed first, Léa in the same window
        var state = TopGames.Answering(NewGame, (2, 0), (3, 10));

        // When
        var transition = TopGames.Handled(state, TopGames.Judge(state, rank: 2));

        // Then
        var round = TopGames.RoundOf(transition.State);
        Assert.Equal([0, 400, 0], transition.State.Players.Select(player => player.Score));
        Assert.Equal((TopPhase.Answering, Games.PlayerIdOf(3), 2), (round.Phase, round.Buzzer.Winner, round.Buzzer.Opening));
    }

    [Fact]
    public void Handle_WrongAnswerWithAQueue_BlocksThePlayerAndHandsOverToTheNext()
    {
        // Given
        var state = TopGames.Answering(NewGame, (1, 0), (2, 10));

        // When
        var judged = TopGames.Accepted(state, TopGames.Judge(state, rank: null));

        // Then
        var round = TopGames.RoundOf(judged);
        Assert.Equal((TopPhase.Answering, Games.PlayerIdOf(2)), (round.Phase, round.Buzzer.Winner));
        Assert.Equal(Games.Now.AddSeconds(10), round.BlockedUntil[Games.PlayerIdOf(1)]);
        var view = Assert.IsType<TopPlayerView>(TopGames.Snapshots.ForPlayer(state, state.Players[1]).RoundView);
        Assert.Equal((BuzzerButtonState.Queued, (int?)2), (view.Buzzer, view.QueueRank));
    }

    [Fact]
    public void Handle_JudgeLastHiddenAnswer_RevealsTheQuestionBuzzerClosed()
    {
        // When
        var state = TopGames.Played(TopGames.AtQuestion(NewGame, 1), (1, 2), (2, 1));

        // Then
        var round = TopGames.RoundOf(state);
        Assert.Equal(TopPhase.Revealed, round.Phase);
        Assert.False(round.Buzzer.IsOpen);
        Assert.Equal([200, 500, 0], state.Players.Select(player => player.Score));
    }

    [Fact]
    public void Handle_JudgeAnswerOutOfTheRanking_BlocksThePlayerForThePenaltyWithoutPoints()
    {
        // Given
        var state = TopGames.Answering(NewGame, (1, 0));

        // When
        var judged = TopGames.Accepted(state, TopGames.Judge(state, rank: null));

        // Then
        var round = TopGames.RoundOf(judged);
        Assert.Equal(TopPhase.Open, round.Phase);
        Assert.Equal(Games.Now.AddSeconds(10), round.BlockedUntil[Games.PlayerIdOf(1)]);
        Assert.All(judged.Players, player => Assert.Equal(0, player.Score));
        var view = Assert.IsType<TopPlayerView>(TopGames.Snapshots.ForPlayer(judged, judged.Players[0]).RoundView);
        Assert.Equal((BuzzerButtonState.Open, Games.Now.AddSeconds(10).ToUnixTimeMilliseconds()), (view.Buzzer, view.BlockedUntil));
    }

    [Fact]
    public void Handle_BuzzDuringThePenalty_IsRejected()
    {
        // Given
        var state = TopGames.Played(NewGame, (1, null));

        // When
        var transition = TopGames.Engine.Handle(state, TopGames.Buzz(state, 1, Games.Now.AddSeconds(9)), Games.Context());

        // Then
        Assert.Equal(RejectionReason.PlayerBlocked, transition.Rejection);
    }

    [Fact]
    public void Handle_BuzzOnceThePenaltyIsOver_IsAccepted()
    {
        // Given
        var state = TopGames.Played(NewGame, (1, null));
        var later = new GameContext(Games.Now.AddSeconds(10), new Random(42));

        // When
        var transition = TopGames.Engine.Handle(state, TopGames.Buzz(state, 1, Games.Now.AddSeconds(10)), later);

        // Then
        Assert.Null(transition.Rejection);
        Assert.Equal(TopPhase.Arbitrating, TopGames.RoundOf(transition.State).Phase);
    }

    [Fact]
    public void Handle_RevealAnswers_ShowsTheRestWithoutPointsAndCancelsTheArbitration()
    {
        // Given
        var state = TopGames.Buzzed(TopGames.Played(NewGame, (2, 1)), (3, 0));

        // When
        var transition = TopGames.Handled(state, TopGames.RevealAnswers(state));

        // Then
        Assert.Equal(new CancelTimer(EngineBuzzer.ArbitrationTimer), Assert.Single(transition.Effects));
        Assert.Equal([0, 500, 0], transition.State.Players.Select(player => player.Score));
        var view = Assert.IsType<TopDisplayView>(TopGames.Snapshots.ForDisplay(transition.State).RoundView);
        Assert.Equal(TopQuestionPhase.Revealed, view.Phase);
        Assert.Equal(TopGames.FilmQuestion.Answers, view.Answers.Select(a => a.Text));
        Assert.Equal(["Max", null, null, null], view.Answers.Select(a => a.FoundBy));
    }

    [Fact]
    public void Handle_NextQuestionOnceRevealed_AnnouncesTheNextOne()
    {
        // Given
        var state = TopGames.Accepted(TopGames.Asked(NewGame), TopGames.RevealAnswers(TopGames.Asked(NewGame)));

        // When
        var next = TopGames.Accepted(state, TopGames.NextQuestion(state));

        // Then
        var round = TopGames.RoundOf(next);
        Assert.Equal((2, TopPhase.Ready), (round.QuestionNumber, round.Phase));
        Assert.Empty(round.BlockedUntil);
    }

    [Fact]
    public void Handle_NextQuestionAfterTheLast_EndsTheRound()
    {
        // Given
        var asked = TopGames.Asked(TopGames.AtQuestion(NewGame, 2));
        var state = TopGames.Accepted(asked, TopGames.RevealAnswers(asked));

        // When
        var transition = TopGames.Handled(state, TopGames.NextQuestion(state));

        // Then
        Assert.Equal(GamePhase.Finished, transition.State.Phase);
    }

    [Fact]
    public void Handle_SkipQuestion_KeepsThePointsWonAndAnnouncesTheNextOne()
    {
        // Given
        var state = TopGames.Answering(TopGames.Played(NewGame, (2, 4)), (1, 0));

        // When
        var skipped = TopGames.Accepted(state, TopGames.SkipQuestion(state));

        // Then
        Assert.Equal([0, 200, 0], skipped.Players.Select(player => player.Score));
        Assert.Equal((2, TopPhase.Ready), (TopGames.RoundOf(skipped).QuestionNumber, TopGames.RoundOf(skipped).Phase));
    }

    public static TheoryData<string, Func<GameState, GameState>, Func<GameState, GameInput>, RejectionReason> Rejections => new()
    {
        { "ask twice", TopGames.Asked, s => TopGames.AskQuestion(s), RejectionReason.PhaseMismatch },
        { "ask another question", s => s, s => TopGames.AskQuestion(s, questionNumber: 2), RejectionReason.QuestionMismatch },
        { "judge with nobody in hand", TopGames.Asked, s => TopGames.Judge(s, 1), RejectionReason.PhaseMismatch },
        { "judge an earlier opening", s => TopGames.Answering(TopGames.Played(s, (1, null)), (2, 0)), s => TopGames.Judge(s, 1, opening: 1), RejectionReason.BuzzerOpeningMismatch },
        { "judge a rank out of the ranking", s => TopGames.Answering(s, (1, 0)), s => TopGames.Judge(s, 5), RejectionReason.ChoiceUnknown },
        { "judge a rank found already", s => TopGames.Answering(TopGames.Played(s, (1, 2)), (2, 0)), s => TopGames.Judge(s, 2), RejectionReason.ElementAlreadyFound },
        { "reveal before asking", s => s, s => TopGames.RevealAnswers(s), RejectionReason.PhaseMismatch },
        { "reveal twice", s => TopGames.Accepted(TopGames.Asked(s), TopGames.RevealAnswers(TopGames.Asked(s))), s => TopGames.RevealAnswers(s), RejectionReason.PhaseMismatch },
        { "next before the reveal", TopGames.Asked, s => TopGames.NextQuestion(s), RejectionReason.PhaseMismatch },
        { "skip once revealed", s => TopGames.Accepted(TopGames.Asked(s), TopGames.RevealAnswers(TopGames.Asked(s))), s => TopGames.SkipQuestion(s), RejectionReason.PhaseMismatch },
        { "skip another question", TopGames.Asked, s => TopGames.SkipQuestion(s, questionNumber: 2), RejectionReason.QuestionMismatch },
        { "buzz before asking", s => s, s => TopGames.Buzz(s, 1), RejectionReason.BuzzerClosed },
        { "buzz on another question", TopGames.Asked, s => TopGames.Buzz(s, 1, questionNumber: 2), RejectionReason.QuestionMismatch },
        { "buzz an earlier opening", s => TopGames.Played(s, (1, 1)), s => TopGames.Buzz(s, 2, opening: 1), RejectionReason.BuzzerOpeningMismatch },
        { "buzz twice", s => TopGames.Buzzed(s, (1, 0)), s => TopGames.Buzz(s, 1), RejectionReason.AlreadyBuzzed },
    };

    [Theory]
    [MemberData(nameof(Rejections))]
    public void Handle_InvalidIntent_IsRejectedWithoutChange(
        string scenario, Func<GameState, GameState> given, Func<GameState, GameInput> input, RejectionReason expected)
    {
        // Given
        var state = given(NewGame);

        // When
        var transition = TopGames.Engine.Handle(state, input(state), Games.Context());

        // Then
        Assert.True(expected == transition.Rejection, $"{scenario}: {transition.Rejection}");
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Preview_Question_ShowsTheWholeRankingFoundByNobody()
    {
        // When
        var preview = TopGames.Mode.Preview(_round, 1, null);

        // Then
        var round = Assert.IsType<TopRound>(preview.Round);
        Assert.Equal((2, TopPhase.Revealed), (round.QuestionNumber, round.Phase));
        Assert.Equal(3, TopGames.Mode.CountPreviewSteps(_round));
    }

    [Fact]
    public void ResumeRound_PenaltyInProgress_KeepsItsEnd()
    {
        // Given
        var state = TopGames.Played(NewGame, (1, null));
        var round = TopGames.RoundOf(state);

        // When
        var resumed = TopGames.Mode.ResumeRound(round, state, TimeSpan.FromMinutes(5), Games.Context());

        // Then
        Assert.Equal(round.BlockedUntil, Assert.IsType<TopRound>(resumed.State).BlockedUntil);
    }
}
