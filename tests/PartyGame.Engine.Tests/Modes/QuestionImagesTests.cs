using PartyGame.Contracts;
using PartyGame.Contracts.Buzzer;
using PartyGame.Contracts.OpenQuestion;
using PartyGame.Contracts.Packs;
using PartyGame.Contracts.Quiz;
using PartyGame.Contracts.Top;
using PartyGame.Engine.Inputs;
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
        Assert.Equal(new QuestionIllustration(1, 3, Url(hidden, 0), Url(hidden, 1), Shown: false), table.Images(hidden));
        Assert.Equal(Url(shown, 0), table.DisplayUrl(shown));
        Assert.Equal(new QuestionIllustration(1, 3, Url(shown, 0), Url(shown, 1), Shown: true), table.Images(shown));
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
        Assert.Equal(new QuestionIllustration(3, 3, Url(last.State, 2), NextUrl: null, Shown: true), table.Images(last.State));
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
    public void LocateMedia_AnyImageOfTheQuestion_GivesItsNumber(string mode)
    {
        var state = TableOf(mode).Shown;
        Assert.All(_images, image => Assert.Equal(1, TableOf(mode).Locate(state, image)));
    }

    private static readonly MediaPath[] _images = [.. BuzzerGames.ManyImagesQuestion.Images];

    private static string Url(GameState state, int imageIndex) => state.Media.UrlOf(_images[imageIndex]);

    private static Transition Handled(Table table, GameState state, int imageNumber, int? questionNumber = null) =>
        table.Engine.Handle(state, table.ShowImage(state, imageNumber, questionNumber), Games.Context());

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
        Func<GameState, int, int?, GameInput> ShowImage,
        Func<GameState, string?> DisplayUrl,
        Func<GameState, QuestionIllustration?> Images,
        Func<GameState, MediaPath, int?> Locate);

    private static Table TableOf(string mode)
    {
        switch (mode)
        {
            case Quiz:
                var quiz = QuizGames.Started([QuizGames.Round(QuizGames.ManyImagesQuestion)], ["Zoé"]);
                return new(
                    QuizGames.Engine, quiz, QuizGames.Shown(quiz), QuizGames.Revealed(quiz), QuizGames.ShowImage,
                    state => ((QuizDisplayView)QuizGames.Snapshots.ForDisplay(state).RoundView!).ImageUrl,
                    state => ((QuizGameMasterView)QuizGames.Snapshots.ForGameMaster(state).RoundView!).Illustration,
                    (state, media) => QuizGames.Mode.LocateMedia(QuizGames.RoundOf(state), media));
            case Buzzer:
                var buzzer = BuzzerGames.Started(BuzzerGames.Round(BuzzerGames.ManyImagesQuestion), "Zoé");
                var asked = BuzzerGames.Asked(buzzer);
                return new(
                    BuzzerGames.Engine, buzzer, asked, BuzzerGames.Accepted(asked, BuzzerGames.RevealAnswer(asked)), BuzzerGames.ShowImage,
                    state => ((BuzzerDisplayView)BuzzerGames.Snapshots.ForDisplay(state).RoundView!).ImageUrl,
                    state => ((BuzzerGameMasterView)BuzzerGames.Snapshots.ForGameMaster(state).RoundView!).Illustration,
                    (state, media) => BuzzerGames.Mode.LocateMedia(BuzzerGames.RoundOf(state), media));
            case OpenQuestion:
                var open = OpenQuestionGames.Started([OpenQuestionGames.Round(OpenQuestionGames.ManyImagesQuestion)], ["Zoé"]);
                return new(
                    OpenQuestionGames.Engine, open, OpenQuestionGames.Answering(open), OpenQuestionGames.Revealed(open, []), OpenQuestionGames.ShowImage,
                    state => ((OpenQuestionDisplayView)OpenQuestionGames.Snapshots.ForDisplay(state).RoundView!).ImageUrl,
                    state => ((OpenQuestionGameMasterView)OpenQuestionGames.Snapshots.ForGameMaster(state).RoundView!).Illustration,
                    (state, media) => OpenQuestionGames.Mode.LocateMedia(OpenQuestionGames.RoundOf(state), media));
            default:
                var top = TopGames.Started(TopGames.Round(TopGames.ManyImagesQuestion), "Zoé");
                var topAsked = TopGames.Asked(top);
                return new(
                    TopGames.Engine, top, topAsked, TopGames.Accepted(topAsked, TopGames.RevealAnswers(topAsked)), TopGames.ShowImage,
                    state => ((TopDisplayView)TopGames.Snapshots.ForDisplay(state).RoundView!).ImageUrl,
                    state => ((TopGameMasterView)TopGames.Snapshots.ForGameMaster(state).RoundView!).Illustration,
                    (state, media) => TopGames.Mode.LocateMedia(TopGames.RoundOf(state), media));
        }
    }
}
