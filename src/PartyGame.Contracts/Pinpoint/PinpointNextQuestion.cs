namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// The game master moves on from the question revealed: to the next one, or to the end of the round.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">
/// The number of the question, from 1: the intent is obsolete once that question is over, so that a request sent
/// twice, or by two consoles, changes nothing.
/// </param>
public sealed record PinpointNextQuestion(RoundId RoundId, int QuestionNumber) : GameMasterRoundIntent(RoundId);
