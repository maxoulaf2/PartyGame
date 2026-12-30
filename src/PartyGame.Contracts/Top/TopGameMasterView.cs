using System.Collections.Immutable;

namespace PartyGame.Contracts.Top;

/// <summary>
/// What a top round shows on the game master console: the whole question and its ranking from the start, then who has the
/// hand.
/// </summary>
/// <param name="QuestionNumber">The question in progress, from 1.</param>
/// <param name="QuestionCount">How many questions the round has.</param>
/// <param name="Phase">Phase of the question in progress.</param>
/// <param name="Opening">The current opening of the buzzer, which a judgment names.</param>
/// <param name="Text">The text of the question.</param>
/// <param name="Answers">The ranking, in order, every answer with its text.</param>
/// <param name="Winner">The nickname of the player who has the hand, or <see langword="null"/>.</param>
/// <param name="Queue">
/// The nicknames of the players who buzzed in the same arbitration window as the one who has the hand, in their turn to
/// answer after them.
/// </param>
/// <param name="Illustration">
/// The images of the question, or <see langword="null"/> when it has none, or once the TV screen no longer shows them.
/// </param>
public sealed record TopGameMasterView(
    int QuestionNumber,
    int QuestionCount,
    TopQuestionPhase Phase,
    int Opening,
    string Text,
    ImmutableArray<TopAnswerView> Answers,
    string? Winner,
    ImmutableArray<string> Queue,
    QuestionIllustration? Illustration) : GameMasterRoundView;
