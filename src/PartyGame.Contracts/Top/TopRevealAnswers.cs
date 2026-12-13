namespace PartyGame.Contracts.Top;

/// <summary>
/// The game master reveals the answers of the question asked that nobody found, without points. The buzzer closes.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">The question to reveal, from 1: once revealed, the intent sent again is obsolete.</param>
public sealed record TopRevealAnswers(RoundId RoundId, int QuestionNumber) : GameMasterRoundIntent(RoundId);
