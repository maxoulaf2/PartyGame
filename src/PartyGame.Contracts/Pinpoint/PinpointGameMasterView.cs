using System.Collections.Immutable;

namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// What a pinpoint round shows on the game master console: the question in progress, its target, and the markers of the
/// players as they move them.
/// </summary>
/// <param name="QuestionNumber">Number of the question in the round, from 1.</param>
/// <param name="QuestionCount">Number of questions of the round.</param>
/// <param name="Phase">Phase of the question.</param>
/// <param name="Text">The clue, shown to the game master before the TV screen.</param>
/// <param name="ImageUrl">The URL of the image, shown to the game master before the TV screen.</param>
/// <param name="Target">The place to find.</param>
/// <param name="AnswersCloseAt">
/// When the markers lock, in milliseconds since the Unix epoch on the clock of the server, while their countdown runs;
/// <see langword="null"/> otherwise.
/// </param>
/// <param name="Markers">
/// The players taking part, in order of arrival in the game, each with their marker: empty until the clue shows.
/// </param>
public sealed record PinpointGameMasterView(
    int QuestionNumber,
    int QuestionCount,
    PinpointQuestionPhase Phase,
    string Text,
    string ImageUrl,
    PinpointArea Target,
    long? AnswersCloseAt,
    ImmutableArray<PinpointGameMasterMarker> Markers) : GameMasterRoundView;
