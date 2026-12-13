namespace PartyGame.Contracts.Top;

/// <summary>
/// The game master skips the question in progress before it is revealed: the points already won stay, the hidden answers
/// stay hidden, and the next question is announced, or the round ends after its last one.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">The question to skip, from 1: once skipped, the intent sent again is obsolete.</param>
public sealed record TopSkipQuestion(RoundId RoundId, int QuestionNumber) : GameMasterRoundIntent(RoundId);
