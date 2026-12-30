namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// The game master shows the image of the question presented, on the TV screen and on the phones.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">
/// The number of the question, from 1: the intent is obsolete once that question is past its presentation, so that a request sent
/// twice, or by two consoles, changes nothing.
/// </param>
public sealed record PinpointShowImage(RoundId RoundId, int QuestionNumber) : GameMasterRoundIntent(RoundId);
