namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// The game master gives up the question before its reveal: nobody earns anything with it.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">
/// The number of the question, from 1: the intent is obsolete once that question is revealed or over, so that a request sent
/// twice, or by two consoles, changes nothing.
/// </param>
public sealed record PinpointSkipQuestion(RoundId RoundId, int QuestionNumber) : GameMasterRoundIntent(RoundId);
