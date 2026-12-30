namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// The game master shows the clue on the TV screen: the players may put their marker, and the countdown starts.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">
/// The number of the question, from 1: the intent is obsolete once that question is no longer observed, so that a request sent
/// twice, or by two consoles, changes nothing.
/// </param>
public sealed record PinpointShowClue(RoundId RoundId, int QuestionNumber) : GameMasterRoundIntent(RoundId);
