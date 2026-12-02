using System.Collections.Immutable;
using PartyGame.Contracts.Packs;
using PartyGame.Contracts.Quiz;
using PartyGame.Engine.Effects;
using PartyGame.Engine.Modes.Quiz;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Tests.Modes.Quiz;

/// <summary>
/// The presentation of a quiz question: hidden on the TV screen at first, then shown by the game master as they read it
/// out, the question with its image, then its choices one by one, which the phones unlock as they show.
/// </summary>
public sealed class QuizPresentationTests
{
    private static readonly string[] _players = ["Zoé", "Max"];

    private static readonly ImmutableArray<QuizRoundDescriptor> _rounds =
        [QuizGames.Round(QuizGames.CapitalQuestion, QuizGames.IllustratedQuestion)];

    [Fact]
    public void Start_Round_HidesTheQuestionFromTheTvScreenButNotFromTheConsole()
    {
        // Given
        var state = QuizGames.Started(_rounds, _players);

        // When
        var display = DisplayOf(state);
        var gameMaster = GameMasterOf(state);

        // Then: the TV screen gets the four choices to lay them out at once, none of them shown
        Assert.Equal((QuizQuestionPhase.Presentation, null, null, 0), (display.Phase, display.Text, display.ImageUrl, display.ShownChoiceCount));
        Assert.Equal(["Canberra", "Sydney", "Melbourne", "Perth"], display.Choices.Select(c => c.Text));
        Assert.Equal((QuizGames.CapitalQuestion.Text, false), (gameMaster.Text, gameMaster.QuestionShown));
        Assert.Equal(["Canberra", "Sydney", "Melbourne", "Perth"], gameMaster.Choices.Select(c => c.Text));
        Assert.All(gameMaster.Choices, choice => Assert.False(choice.Shown));
    }

    [Fact]
    public void ProjectForPlayer_QuestionHidden_ShowsAButtonPerChoiceAllLocked()
    {
        // Given
        var state = QuizGames.Started(_rounds, _players);

        // When
        var view = PlayerOf(state);

        // Then: the phones have shown every button from the start
        Assert.Equal([QuizChoiceLetter.A, QuizChoiceLetter.B, QuizChoiceLetter.C, QuizChoiceLetter.D], view.Choices);
        Assert.Equal(0, view.ShownChoiceCount);
    }

    [Fact]
    public void ProjectForPlayer_ChoiceShown_UnlocksItsButton()
    {
        // Given
        var state = QuizGames.Shown(QuizGames.Started(_rounds, _players), choiceCount: 2);

        // When
        state = QuizGames.Accepted(state, QuizGames.ShowChoice(state, QuizChoiceLetter.C));

        // Then
        Assert.Equal(3, PlayerOf(state).ShownChoiceCount);
    }

    [Fact]
    public void Handle_ShowQuestion_ShowsItsTextOnTheTvScreenWithoutItsChoices()
    {
        // Given
        var state = QuizGames.Started(_rounds, _players);

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowQuestion(state), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        Assert.Empty(transition.Effects);
        var display = DisplayOf(transition.State);
        Assert.Equal((QuizQuestionPhase.Presentation, QuizGames.CapitalQuestion.Text), (display.Phase, display.Text));
        Assert.Equal(0, display.ShownChoiceCount);
        var gameMaster = GameMasterOf(transition.State);
        Assert.True(gameMaster.QuestionShown);
        Assert.All(gameMaster.Choices, choice => Assert.False(choice.Shown));
    }

    [Fact]
    public void Handle_ShowQuestion_IllustratedQuestion_ShowsItsImageWithItsText()
    {
        // Given
        var state = QuizGames.AtQuestion(QuizGames.Started(_rounds, _players), 1);
        Assert.Null(DisplayOf(state).ImageUrl);

        // When
        var shown = QuizGames.Accepted(state, QuizGames.ShowQuestion(state));

        // Then
        Assert.Equal(state.Media.UrlOf(QuizGames.Flag), DisplayOf(shown).ImageUrl);
    }

    [Fact]
    public void Handle_ShowQuestionTwice_IsRejected()
    {
        // Given: sent again, or by a second console
        var state = QuizGames.Shown(QuizGames.Started(_rounds, _players), choiceCount: 0);

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowQuestion(state), Games.Context());

        // Then
        Assert.Equal(RejectionReason.PresentationStepMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_ShowQuestion_OtherQuestion_IsRejected()
    {
        // Given
        var state = QuizGames.Started(_rounds, _players);

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowQuestion(state, questionNumber: 2), Games.Context());

        // Then
        Assert.Equal(RejectionReason.QuestionMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_ShowQuestion_CountdownRunning_IsRejected()
    {
        // Given
        var state = QuizGames.Answering(QuizGames.Started(_rounds, _players));

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowQuestion(state), Games.Context());

        // Then
        Assert.Equal(RejectionReason.PhaseMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_ShowChoice_NextOne_ShowsItOnTheTvScreen()
    {
        // Given
        var state = QuizGames.Shown(QuizGames.Started(_rounds, _players), choiceCount: 0);

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowChoice(state, QuizChoiceLetter.A), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        Assert.Empty(transition.Effects);
        Assert.Equal(1, DisplayOf(transition.State).ShownChoiceCount);
        Assert.Equal([true, false, false, false], GameMasterOf(transition.State).Choices.Select(c => c.Shown));
        Assert.Equal(QuizQuestionPhase.Presentation, DisplayOf(transition.State).Phase);
    }

    [Fact]
    public void Handle_ShowChoice_OneByOne_ShowsThemInTheOrderOfTheirLetters()
    {
        // Given
        var state = QuizGames.Shown(QuizGames.Started(_rounds, _players), choiceCount: 2);

        // When
        state = QuizGames.Accepted(state, QuizGames.ShowChoice(state, QuizChoiceLetter.C));

        // Then
        Assert.Equal(3, DisplayOf(state).ShownChoiceCount);
        Assert.Equal(["Canberra", "Sydney", "Melbourne"], DisplayOf(state).Choices.Take(3).Select(c => c.Text));
        Assert.Equal([QuizChoiceLetter.A, QuizChoiceLetter.B, QuizChoiceLetter.C], DisplayOf(state).Choices.Take(3).Select(c => c.Letter));
        Assert.Equal([true, true, true, false], GameMasterOf(state).Choices.Select(c => c.Shown));
    }

    [Fact]
    public void Handle_ShowChoice_ShuffledChoices_ShowsThemInTheOrderShown()
    {
        // Given
        var state = QuizGames.Shown(QuizGames.Started([_rounds[0] with { ShuffleChoices = true }], _players), choiceCount: 0);
        var first = QuizGames.CapitalQuestion.Choices[QuizGames.RoundOf(state).ChoiceOrder[0]].Text;

        // When
        state = QuizGames.Accepted(state, QuizGames.ShowChoice(state, QuizChoiceLetter.A));

        // Then
        Assert.Equal(new QuizChoiceView(QuizChoiceLetter.A, first), DisplayOf(state).Choices[0]);
    }

    [Fact]
    public void Handle_ShowChoice_BeforeTheQuestion_IsRejected()
    {
        // Given
        var state = QuizGames.Started(_rounds, _players);

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowChoice(state, QuizChoiceLetter.A), Games.Context());

        // Then
        Assert.Equal(RejectionReason.PresentationStepMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_ShowChoice_AlreadyShown_IsRejected()
    {
        // Given: sent again, or by a second console
        var state = QuizGames.Shown(QuizGames.Started(_rounds, _players), choiceCount: 1);

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowChoice(state, QuizChoiceLetter.A), Games.Context());

        // Then
        Assert.Equal(RejectionReason.PresentationStepMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_ShowChoice_AfterTheNextOne_IsRejected()
    {
        // Given
        var state = QuizGames.Shown(QuizGames.Started(_rounds, _players), choiceCount: 1);

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowChoice(state, QuizChoiceLetter.C), Games.Context());

        // Then
        Assert.Equal(RejectionReason.PresentationStepMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Theory]
    [InlineData(QuizChoiceLetter.C)]
    [InlineData((QuizChoiceLetter)7)]
    [InlineData((QuizChoiceLetter)(-1))]
    public void Handle_ShowChoice_LetterTheQuestionHasNot_IsRejected(QuizChoiceLetter letter)
    {
        // Given: the illustrated question has two choices, the first one shown
        var state = QuizGames.Shown(QuizGames.AtQuestion(QuizGames.Started(_rounds, _players), 1), choiceCount: 1);

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowChoice(state, letter), Games.Context());

        // Then
        Assert.Equal(RejectionReason.ChoiceUnknown, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_ShowChoice_OtherQuestion_IsRejected()
    {
        // Given
        var state = QuizGames.Shown(QuizGames.Started(_rounds, _players), choiceCount: 0);

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowChoice(state, QuizChoiceLetter.A, questionNumber: 2), Games.Context());

        // Then
        Assert.Equal(RejectionReason.QuestionMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_ShowChoice_CountdownRunning_IsRejected()
    {
        // Given: every choice shows once the countdown runs
        var state = QuizGames.Answering(QuizGames.Started(_rounds, _players));

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowChoice(state, QuizChoiceLetter.A), Games.Context());

        // Then
        Assert.Equal(RejectionReason.PhaseMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_ShowAllChoices_QuestionHidden_ShowsTheQuestionAndEveryChoiceAndStartsTheCountdown()
    {
        // Given: Noé joins before anything shows, and takes part
        var state = QuizGames.AtQuestion(QuizGames.Started(_rounds, _players), 1);
        state = QuizGames.Accepted(state, Games.Join("Noé", player: 3));

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowAllChoices(state), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        var display = DisplayOf(transition.State);
        Assert.Equal(
            (QuizQuestionPhase.Answering, QuizGames.IllustratedQuestion.Text, state.Media.UrlOf(QuizGames.Flag), 2),
            (display.Phase, display.Text, display.ImageUrl, display.ShownChoiceCount));
        Assert.NotNull(display.AnswersCloseAt);
        Assert.All(GameMasterOf(transition.State).Choices, choice => Assert.True(choice.Shown));
        Assert.Equal(3, QuizGames.RoundOf(transition.State).Participants.Length);
        Assert.IsType<ScheduleTimer>(Assert.Single(transition.Effects));
    }

    [Fact]
    public void Handle_ShowAllChoices_PartlyShown_ShowsTheRestToTheParticipantsOfTheOpening()
    {
        // Given: Noé joins once the first choice showed, too late to take part
        var state = QuizGames.Shown(QuizGames.Started(_rounds, _players), choiceCount: 1);
        state = QuizGames.Accepted(state, Games.Join("Noé", player: 3));

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowAllChoices(state), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        var round = QuizGames.RoundOf(transition.State);
        Assert.Equal((QuizPhase.Answering, 4), (round.Phase, round.ShownChoiceCount));
        Assert.Equal([Games.PlayerIdOf(1), Games.PlayerIdOf(2)], round.Participants);
    }

    [Fact]
    public void Handle_ShowAllChoices_EverybodyAnsweredAlready_LocksTheAnswersWithoutCountdown()
    {
        // Given
        var state = QuizGames.Shown(QuizGames.Started(_rounds, _players), choiceCount: 2);
        state = QuizGames.Accepted(state, QuizGames.Answer(state, 1, QuizChoiceLetter.A));
        state = QuizGames.Accepted(state, QuizGames.Answer(state, 2, QuizChoiceLetter.B));

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowAllChoices(state), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        Assert.Empty(transition.Effects);
        var round = QuizGames.RoundOf(transition.State);
        Assert.Equal((QuizPhase.Locked, null, 4), (round.Phase, round.AnswersCloseAt, round.ShownChoiceCount));
    }

    [Fact]
    public void Handle_ShowAllChoicesTwice_IsRejected()
    {
        // Given: sent again, or by a second console, once everything shows
        var state = QuizGames.Started(_rounds, _players);
        state = QuizGames.Accepted(state, QuizGames.ShowAllChoices(state));

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowAllChoices(state), Games.Context());

        // Then
        Assert.Equal(RejectionReason.PhaseMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_ShowAllChoices_OtherQuestion_IsRejected()
    {
        // Given
        var state = QuizGames.Started(_rounds, _players);

        // When
        var transition = QuizGames.Engine.Handle(state, QuizGames.ShowAllChoices(state, questionNumber: 2), Games.Context());

        // Then
        Assert.Equal(RejectionReason.QuestionMismatch, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_NextQuestion_PresentsItHiddenFromTheTvScreen()
    {
        // Given
        var state = QuizGames.Revealed(QuizGames.Shown(QuizGames.Started(_rounds, _players)));

        // When
        var next = QuizGames.Accepted(state, QuizGames.NextQuestion(state));

        // Then
        var display = DisplayOf(next);
        Assert.Equal((2, QuizQuestionPhase.Presentation, null, null, 0), (display.QuestionNumber, display.Phase, display.Text, display.ImageUrl, display.ShownChoiceCount));
        Assert.False(GameMasterOf(next).QuestionShown);
    }

    [Fact]
    public void Handle_SkipQuestion_PartlyShown_PresentsTheNextOneHidden()
    {
        // Given
        var state = QuizGames.Shown(QuizGames.Started(_rounds, _players), choiceCount: 3);

        // When
        var next = QuizGames.Accepted(state, QuizGames.SkipQuestion(state));

        // Then
        Assert.Equal((2, null, 0), (DisplayOf(next).QuestionNumber, DisplayOf(next).Text, DisplayOf(next).ShownChoiceCount));
    }

    private static QuizDisplayView DisplayOf(GameState state) =>
        Assert.IsType<QuizDisplayView>(QuizGames.Snapshots.ForDisplay(state).RoundView);

    private static QuizGameMasterView GameMasterOf(GameState state) =>
        Assert.IsType<QuizGameMasterView>(QuizGames.Snapshots.ForGameMaster(state).RoundView);

    private static QuizPlayerView PlayerOf(GameState state) =>
        Assert.IsType<QuizPlayerView>(QuizGames.Snapshots.ForPlayer(state, state.Players[0]).RoundView);
}
