namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// What a pinpoint round shows on the phone of one player: the image to put their marker on, the only image a phone ever
/// shows. Never the clue, read on the TV screen, nor the target before the reveal, nor the markers of the others.
/// </summary>
/// <param name="QuestionNumber">Number of the question in the round, from 1.</param>
/// <param name="QuestionCount">Number of questions of the round.</param>
/// <param name="Phase">Phase of the question.</param>
/// <param name="ImageUrl">The URL of the image, once the game master shows it; <see langword="null"/> before.</param>
/// <param name="AnswersCloseAt">
/// When the markers lock, in milliseconds since the Unix epoch on the clock of the server, while their countdown runs;
/// <see langword="null"/> otherwise.
/// </param>
/// <param name="Participating">
/// Whether the player takes part in the question: always before the clue shows, then only if they were registered when it
/// showed. A player who joined meanwhile plays from the next question.
/// </param>
/// <param name="Marker">The last marker the server received from this player, or <see langword="null"/>.</param>
/// <param name="Confirmed">Whether the player confirmed their marker, which they can no longer move.</param>
/// <param name="Target">The place to find, once revealed; <see langword="null"/> before.</param>
/// <param name="Points">
/// The points the player earned with the question, 0 included, once revealed, if they took part in it;
/// <see langword="null"/> otherwise. Their total is <see cref="PlayerSnapshot.Score"/>.
/// </param>
public sealed record PinpointPlayerView(
    int QuestionNumber,
    int QuestionCount,
    PinpointQuestionPhase Phase,
    string? ImageUrl,
    long? AnswersCloseAt,
    bool Participating,
    PinpointSpot? Marker,
    bool Confirmed,
    PinpointArea? Target,
    int? Points) : PlayerRoundView;
