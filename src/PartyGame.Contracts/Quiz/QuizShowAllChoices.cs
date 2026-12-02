namespace PartyGame.Contracts.Quiz;

/// <summary>
/// The game master shows at once on the TV screen everything of the question presented it still hides: its text and
/// image if they are hidden, then every choice left. It does what showing the last choice does: the answers open if
/// they had not, and their countdown starts, unless every participant answered already.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">
/// The number of the question presented, from 1: the intent is obsolete once that question is no longer presented, so
/// that a request sent twice, or by two consoles, changes nothing.
/// </param>
public sealed record QuizShowAllChoices(RoundId RoundId, int QuestionNumber) : GameMasterRoundIntent(RoundId);
