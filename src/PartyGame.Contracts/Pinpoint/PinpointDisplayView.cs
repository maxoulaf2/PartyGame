namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// What a pinpoint round shows on the TV screen: the image, then the clue, as the game master shows them. Never the target
/// nor any marker before the reveal: only how many players confirmed theirs.
/// </summary>
/// <param name="QuestionNumber">Number of the question in the round, from 1.</param>
/// <param name="QuestionCount">Number of questions of the round.</param>
/// <param name="Phase">Phase of the question.</param>
/// <param name="ImageUrl">The URL of the image, once the game master shows it; <see langword="null"/> before.</param>
/// <param name="Text">The clue, once the game master shows it; <see langword="null"/> before.</param>
/// <param name="AnswersCloseAt">
/// When the markers lock, in milliseconds since the Unix epoch on the clock of the server, while their countdown runs;
/// <see langword="null"/> otherwise.
/// </param>
/// <param name="AnsweredCount">How many participants confirmed their marker.</param>
/// <param name="ParticipantCount">
/// How many players take part in the question, those registered when the clue showed, connected or not: 0 until then.
/// </param>
/// <param name="Reveal">The target and every marker, once revealed; <see langword="null"/> before.</param>
public sealed record PinpointDisplayView(
    int QuestionNumber,
    int QuestionCount,
    PinpointQuestionPhase Phase,
    string? ImageUrl,
    string? Text,
    long? AnswersCloseAt,
    int AnsweredCount,
    int ParticipantCount,
    PinpointDisplayReveal? Reveal) : DisplayRoundView;
