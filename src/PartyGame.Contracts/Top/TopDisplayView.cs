using System.Collections.Immutable;

namespace PartyGame.Contracts.Top;

/// <summary>
/// What a top round shows on the TV screen: the question once asked, its ranking with the answers revealed so far, and who
/// has the hand. Never a hidden answer, nor the time stamps of the buzzes, nor who is blocked.
/// </summary>
/// <param name="QuestionNumber">The question in progress, from 1.</param>
/// <param name="QuestionCount">How many questions the round has.</param>
/// <param name="Phase">Phase of the question in progress.</param>
/// <param name="Text">The text of the question, once asked, or <see langword="null"/> before.</param>
/// <param name="ImageUrl">The URL of the image of the question, once asked, or <see langword="null"/>.</param>
/// <param name="ImageFullScreen">
/// Whether the image fills the screen, over everything else, at the request of the game master.
/// </param>
/// <param name="Answers">The ranking, in order: the text of an answer once revealed only.</param>
/// <param name="Winner">The nickname of the player who has the hand, or <see langword="null"/>.</param>
/// <param name="Queue">
/// The nicknames of the players who buzzed in the same arbitration window as the one who has the hand, in their turn to
/// answer after them.
/// </param>
public sealed record TopDisplayView(
    int QuestionNumber,
    int QuestionCount,
    TopQuestionPhase Phase,
    string? Text,
    string? ImageUrl,
    bool ImageFullScreen,
    ImmutableArray<TopAnswerView> Answers,
    string? Winner,
    ImmutableArray<string> Queue) : DisplayRoundView;
