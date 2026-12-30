using PartyGame.Contracts;
using PartyGame.Contracts.Buzzer;
using PartyGame.Contracts.OpenQuestion;
using PartyGame.Contracts.Packs;
using PartyGame.Contracts.Quiz;
using PartyGame.Contracts.Top;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.Modes.Top;
using PartyGame.Engine.State;
using PartyGame.Engine.Tests.Modes.OpenQuestion;
using PartyGame.Engine.Tests.Modes.Quiz;
using PartyGame.Engine.Tests.Modes.QuizBuzzer;
using PartyGame.Engine.Tests.Modes.Top;

namespace PartyGame.Engine.Tests.Modes;

/// <summary>
/// The images of a question the game master shows one at a time, the same way in every game mode with questions.
/// </summary>
public sealed class QuestionImagesTests
{
    private const string Quiz = "quiz";
    private const string Buzzer = "buzzer";
    private const string OpenQuestion = "openquestion";
    private const string Top = "top";

    public static TheoryData<string> Modes => [Quiz, Buzzer, OpenQuestion, Top];

    [Theory]
    [MemberData(nameof(Modes))]
    public void Show_Question_ShowsItsFirstImageAndTellsTheGameMasterTheNext(string mode)
    {
        // Given
        var table = TableOf(mode);
        var hidden = table.Started;

        // When
        var shown = table.Shown;

        // Then
        Assert.Null(table.DisplayUrl(hidden));
        Assert.Equal(new QuestionIllustration(1, 3, Url(hidden, 0), Url(hidden, 1), Shown: false, FullScreen: false), table.Images(hidden));
        Assert.Equal(Url(shown, 0), table.DisplayUrl(shown));
        Assert.Equal(new QuestionIllustration(1, 3, Url(shown, 0), Url(shown, 1), Shown: true, FullScreen: false), table.Images(shown));
    }

    [Theory]
    [MemberData(nameof(Modes))]
    public void Handle_ShowImage_ChangesTheImageForwardAndBackAndNothingElse(string mode)
    {
        // Given
        var table = TableOf(mode);

        // When
        var last = Handled(table, table.Shown, 3);
        var back = Handled(table, last.State, 1);

        // Then
        Assert.Null(last.Rejection);
        Assert.Empty(last.Effects);
        Assert.Equal(Url(last.State, 2), table.DisplayUrl(last.State));
        Assert.Equal(new QuestionIllustration(3, 3, Url(last.State, 2), NextUrl: null, Shown: true, FullScreen: false), table.Images(last.State));
        Assert.Null(back.Rejection);
        Assert.Equal(table.Shown.CurrentRound!.State, back.State.CurrentRound!.State);
    }

    [Theory]
    [MemberData(nameof(Modes))]
    public void Handle_ShowImageOfAHiddenQuestion_IsRejected(string mode) =>
        AssertRejected(TableOf(mode), TableOf(mode).Started, 2, RejectionReason.PhaseMismatch);

    [Theory]
    [MemberData(nameof(Modes))]
    public void Handle_ShowImageOfAnotherQuestion_IsRejected(string mode) =>
        AssertRejected(TableOf(mode), TableOf(mode).Shown, 2, RejectionReason.QuestionMismatch, questionNumber: 2);

    [Theory]
    [MemberData(nameof(Modes))]
    public void Handle_ShowImageAlreadyShown_IsRejected(string mode) =>
        AssertRejected(TableOf(mode), TableOf(mode).Shown, 1, RejectionReason.PresentationStepMismatch);

    [Theory]
    [MemberData(nameof(Modes))]
    public void Handle_ShowUnknownImage_IsRejected(string mode)
    {
        AssertRejected(TableOf(mode), TableOf(mode).Shown, 0, RejectionReason.ImageUnknown);
        AssertRejected(TableOf(mode), TableOf(mode).Shown, 4, RejectionReason.ImageUnknown);
    }

    [Theory]
    [InlineData(Quiz)]
    [InlineData(OpenQuestion)]
    public void Handle_ShowImageOnceTheRevealTookItAway_IsRejected(string mode)
    {
        // Given
        var table = TableOf(mode);

        // Then: the console shows no image either
        AssertRejected(table, table.Revealed, 2, RejectionReason.PhaseMismatch);
        Assert.Null(table.Images(table.Revealed));
    }

    [Theory]
    [InlineData(Buzzer)]
    [InlineData(Top)]
    public void Handle_ShowImageOnceRevealed_ChangesItWhereTheTvStillShowsIt(string mode)
    {
        // Given
        var table = TableOf(mode);

        // When
        var transition = Handled(table, table.Revealed, 2);

        // Then
        Assert.Null(transition.Rejection);
        Assert.Equal(Url(transition.State, 1), table.DisplayUrl(transition.State));
    }

    [Theory]
    [MemberData(nameof(Modes))]
    public void Handle_ShowImageFullScreen_FillsTheTvUntilTheGameMasterReducesItAndChangesNothingElse(string mode)
    {
        // Given
        var table = TableOf(mode);

        // When
        var full = Handled(table, table.Shown, 1, fullScreen: true);
        var next = Handled(table, full.State, 2, fullScreen: true);
        var reduced = Handled(table, Handled(table, next.State, 2).State, 1);

        // Then
        Assert.False(table.DisplayFullScreen(table.Shown));
        Assert.Null(full.Rejection);
        Assert.Empty(full.Effects);
        Assert.True(table.DisplayFullScreen(full.State));
        Assert.Equal(new QuestionIllustration(1, 3, Url(full.State, 0), Url(full.State, 1), Shown: true, FullScreen: true), table.Images(full.State));
        Assert.True(table.DisplayFullScreen(next.State));
        Assert.Equal(Url(next.State, 1), table.DisplayUrl(next.State));
        Assert.Equal(table.Shown.CurrentRound!.State, reduced.State.CurrentRound!.State);
    }

    [Theory]
    [MemberData(nameof(Modes))]
    public void Handle_ShowImageFullScreenTwice_IsRejected(string mode)
    {
        // Given
        var table = TableOf(mode);
        var full = Handled(table, table.Shown, 1, fullScreen: true).State;

        // When
        var again = Handled(table, full, 1, fullScreen: true);

        // Then
        Assert.Equal(RejectionReason.PresentationStepMismatch, again.Rejection);
        Assert.Same(full, again.State);
    }

    [Theory]
    [MemberData(nameof(Modes))]
    public void Handle_ShowImageFullScreenOfAHiddenQuestion_IsRejected(string mode) =>
        Assert.Equal(RejectionReason.PhaseMismatch, Handled(TableOf(mode), TableOf(mode).Started, 1, fullScreen: true).Rejection);

    [Theory]
    [InlineData(Quiz, false)]
    [InlineData(OpenQuestion, false)]
    [InlineData(Buzzer, true)]
    [InlineData(Top, true)]
    public void Handle_Reveal_EndsTheFullScreenWhichComesBackWhereTheTvStillShowsTheImage(string mode, bool comesBack)
    {
        // Given
        var table = TableOf(mode);
        var full = Handled(table, table.Shown, 1, fullScreen: true).State;

        // When
        var revealed = table.Reveal(full);
        var again = Handled(table, revealed, 1, fullScreen: true);

        // Then
        Assert.False(table.DisplayFullScreen(revealed));
        Assert.Equal(comesBack ? null : RejectionReason.PhaseMismatch, again.Rejection);
        Assert.Equal(comesBack, table.DisplayFullScreen(again.State));
    }

    [Fact]
    public void Handle_QuizChoiceShown_EndsTheFullScreen()
    {
        // Given
        var shown = QuizGames.Shown(TableOf(Quiz).Started, choiceCount: 0);
        var full = QuizGames.Accepted(shown, QuizGames.ShowImage(shown, 1, fullScreen: true));

        // Then
        Assert.True(QuizGames.RoundOf(full).ImageFullScreen);
        Assert.False(QuizGames.RoundOf(QuizGames.Shown(full, choiceCount: 1)).ImageFullScreen);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Handle_BuzzerJudgment_EndsTheFullScreenOnlyWhenCorrect(bool correct)
    {
        // Given: a buzz leaves the image full screen
        var shown = TableOf(Buzzer).Shown;
        var full = BuzzerGames.Accepted(shown, BuzzerGames.ShowImage(shown, 1, fullScreen: true));
        var buzzed = BuzzerGames.Accepted(full, BuzzerGames.Buzz(full, 1));
        var answering = BuzzerGames.Accepted(buzzed, BuzzerGames.ArbitrationElapsed(buzzed));

        // When
        var judged = BuzzerGames.Accepted(answering, BuzzerGames.Judge(answering, correct));

        // Then
        Assert.True(BuzzerGames.RoundOf(answering).ImageFullScreen);
        Assert.Equal(!correct, BuzzerGames.RoundOf(judged).ImageFullScreen);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(null)]
    public void Handle_TopJudgment_EndsTheFullScreenOnlyWhenAnAnswerIsFound(int? rank)
    {
        // Given
        var shown = TableOf(Top).Shown;
        var full = TopGames.Accepted(shown, TopGames.ShowImage(shown, 1, fullScreen: true));
        var buzzed = TopGames.Accepted(full, TopGames.Buzz(full, 1));
        var answering = TopGames.Accepted(buzzed, TopGames.ArbitrationElapsed(buzzed));

        // When
        var judged = TopGames.Accepted(answering, TopGames.Judge(answering, rank));

        // Then: the question goes on, its other answers hidden
        Assert.Equal(TopPhase.Open, TopGames.RoundOf(judged).Phase);
        Assert.Equal(rank is null, TopGames.RoundOf(judged).ImageFullScreen);
    }

    [Theory]
    [MemberData(nameof(Modes))]
    public void LocateMedia_AnyImageOfTheQuestion_GivesItsNumber(string mode)
    {
        var state = TableOf(mode).Shown;
        Assert.All(_images, image => Assert.Equal(1, TableOf(mode).Locate(state, image)));
    }

    private static readonly MediaPath[] _images = [.. BuzzerGames.ManyImagesQuestion.Images];

    private static string Url(GameState state, int imageIndex) => state.Media.UrlOf(_images[imageIndex]);

    private static Transition Handled(Table table, GameState state, int imageNumber, int? questionNumber = null, bool fullScreen = false) =>
        table.Engine.Handle(state, table.ShowImage(state, imageNumber, questionNumber, fullScreen), Games.Context());

    private static void AssertRejected(Table table, GameState state, int imageNumber, RejectionReason expected, int? questionNumber = null)
    {
        var transition = Handled(table, state, imageNumber, questionNumber);
        Assert.Equal(expected, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    /// <summary>
    /// A game of one mode whose only question has three images, before and after it shows on the TV screen, then revealed.
    /// </summary>
    private sealed record Table(
        GameEngine Engine,
        GameState Started,
        GameState Shown,
        GameState Revealed,
        Func<GameState, int, int?, bool, GameInput> ShowImage,
        Func<GameState, string?> DisplayUrl,
        Func<GameState, bool> DisplayFullScreen,
        Func<GameState, QuestionIllustration?> Images,
        Func<GameState, MediaPath, int?> Locate,
        Func<GameState, GameState> Reveal);

    private static GameState RevealOpenQuestion(GameState state)
    {
        state = OpenQuestionGames.Accepted(state, OpenQuestionGames.AnswersTimerElapsed(state));
        return OpenQuestionGames.Accepted(state, OpenQuestionGames.RevealAnswer(state));
    }

    private static Table TableOf(string mode)
    {
        switch (mode)
        {
            case Quiz:
                var quiz = QuizGames.Started([QuizGames.Round(QuizGames.ManyImagesQuestion)], ["Zoé"]);
                return new(
                    QuizGames.Engine, quiz, QuizGames.Shown(quiz), QuizGames.Revealed(quiz), QuizGames.ShowImage,
                    state => ((QuizDisplayView)QuizGames.Snapshots.ForDisplay(state).RoundView!).ImageUrl,
                    state => ((QuizDisplayView)QuizGames.Snapshots.ForDisplay(state).RoundView!).ImageFullScreen,
                    state => ((QuizGameMasterView)QuizGames.Snapshots.ForGameMaster(state).RoundView!).Illustration,
                    (state, media) => QuizGames.Mode.LocateMedia(QuizGames.RoundOf(state), media),
                    state => QuizGames.Revealed(state));
            case Buzzer:
                var buzzer = BuzzerGames.Started(BuzzerGames.Round(BuzzerGames.ManyImagesQuestion), "Zoé");
                var asked = BuzzerGames.Asked(buzzer);
                return new(
                    BuzzerGames.Engine, buzzer, asked, BuzzerGames.Accepted(asked, BuzzerGames.RevealAnswer(asked)), BuzzerGames.ShowImage,
                    state => ((BuzzerDisplayView)BuzzerGames.Snapshots.ForDisplay(state).RoundView!).ImageUrl,
                    state => ((BuzzerDisplayView)BuzzerGames.Snapshots.ForDisplay(state).RoundView!).ImageFullScreen,
                    state => ((BuzzerGameMasterView)BuzzerGames.Snapshots.ForGameMaster(state).RoundView!).Illustration,
                    (state, media) => BuzzerGames.Mode.LocateMedia(BuzzerGames.RoundOf(state), media),
                    state => BuzzerGames.Accepted(state, BuzzerGames.RevealAnswer(state)));
            case OpenQuestion:
                var open = OpenQuestionGames.Started([OpenQuestionGames.Round(OpenQuestionGames.ManyImagesQuestion)], ["Zoé"]);
                return new(
                    OpenQuestionGames.Engine, open, OpenQuestionGames.Answering(open), OpenQuestionGames.Revealed(open, []), OpenQuestionGames.ShowImage,
                    state => ((OpenQuestionDisplayView)OpenQuestionGames.Snapshots.ForDisplay(state).RoundView!).ImageUrl,
                    state => ((OpenQuestionDisplayView)OpenQuestionGames.Snapshots.ForDisplay(state).RoundView!).ImageFullScreen,
                    state => ((OpenQuestionGameMasterView)OpenQuestionGames.Snapshots.ForGameMaster(state).RoundView!).Illustration,
                    (state, media) => OpenQuestionGames.Mode.LocateMedia(OpenQuestionGames.RoundOf(state), media),
                    RevealOpenQuestion);
            default:
                var top = TopGames.Started(TopGames.Round(TopGames.ManyImagesQuestion), "Zoé");
                var topAsked = TopGames.Asked(top);
                return new(
                    TopGames.Engine, top, topAsked, TopGames.Accepted(topAsked, TopGames.RevealAnswers(topAsked)), TopGames.ShowImage,
                    state => ((TopDisplayView)TopGames.Snapshots.ForDisplay(state).RoundView!).ImageUrl,
                    state => ((TopDisplayView)TopGames.Snapshots.ForDisplay(state).RoundView!).ImageFullScreen,
                    state => ((TopGameMasterView)TopGames.Snapshots.ForGameMaster(state).RoundView!).Illustration,
                    (state, media) => TopGames.Mode.LocateMedia(TopGames.RoundOf(state), media),
                    state => TopGames.Accepted(state, TopGames.RevealAnswers(state)));
        }
    }
}
