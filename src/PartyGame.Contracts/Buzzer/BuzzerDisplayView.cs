using System.Collections.Immutable;

namespace PartyGame.Contracts.Buzzer;

/// <summary>
/// What a round of buzzer questions shows on the TV screen: the question once asked, then who has the hand, and the answer at the reveal. Never the
/// expected answer before the reveal, nor the time stamps of the buzzes.
/// </summary>
/// <param name="QuestionNumber">The question in progress, from 1.</param>
/// <param name="QuestionCount">How many questions the round has.</param>
/// <param name="Phase">Phase of the question in progress.</param>
/// <param name="Text">The text of the question, once asked, or <see langword="null"/> before.</param>
/// <param name="ImageUrl">The URL of the image of the question, once asked, or <see langword="null"/>.</param>
/// <param name="ImageFullScreen">
/// Whether the image fills the screen, over everything else, at the request of the game master.
/// </param>
/// <param name="Winner">The nickname of the player who has the hand, or <see langword="null"/>.</param>
/// <param name="Queue">
/// The nicknames of the players who buzzed in the same arbitration window as the one who has the hand, in their turn to
/// answer after them.
/// </param>
/// <param name="Answer">The expected answer, once revealed, or <see langword="null"/> before.</param>
/// <param name="FoundBy">
/// The nickname of the player whose answer was judged correct, once revealed, or <see langword="null"/>.
/// </param>
public sealed record BuzzerDisplayView(
    int QuestionNumber,
    int QuestionCount,
    BuzzerQuestionPhase Phase,
    string? Text,
    string? ImageUrl,
    bool ImageFullScreen,
    string? Winner,
    ImmutableArray<string> Queue,
    string? Answer,
    string? FoundBy) : DisplayRoundView;
