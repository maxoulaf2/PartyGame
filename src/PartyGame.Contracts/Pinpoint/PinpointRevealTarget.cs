namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// The game master reveals the target and the markers locked: the points of the question are awarded.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">
/// The number of the question, from 1: the intent is obsolete once that question is revealed, so that a request sent
/// twice, or by two consoles, changes nothing.
/// </param>
public sealed record PinpointRevealTarget(RoundId RoundId, int QuestionNumber) : GameMasterRoundIntent(RoundId);
