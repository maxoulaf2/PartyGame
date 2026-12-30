namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// A player puts or moves their marker on the image of the question in progress, or confirms it. The last marker received
/// counts, confirmed or not; once confirmed, it no longer moves.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">
/// The number of the question, from 1: a marker delayed by the network never counts for the next question.
/// </param>
/// <param name="X">Its horizontal position, in percent of the width of the image: rejected out of 0 to 100.</param>
/// <param name="Y">Its vertical position, in percent of the height of the image: rejected out of 0 to 100.</param>
/// <param name="Confirmed">Whether the player confirms this marker, for good.</param>
public sealed record PinpointPlaceMarker(RoundId RoundId, int QuestionNumber, double X, double Y, bool Confirmed) : PlayerRoundIntent(RoundId);
