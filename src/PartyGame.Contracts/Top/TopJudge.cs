namespace PartyGame.Contracts.Top;

/// <summary>
/// The game master judges the answer the player who has the hand gave out loud: the answer of the ranking it matches is
/// revealed and wins its points, or, matching none, the player may not buzz for the penalty of the round. Either way, the
/// buzzer opens anew while answers stay hidden.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">The question judged, from 1.</param>
/// <param name="Opening">
/// The opening of the buzzer the player won, as the console tells it: a judgment sent twice, or by two consoles, is
/// obsolete once the buzzer opens anew, and never judges the next winner.
/// </param>
/// <param name="Rank">
/// The rank of the hidden answer the player gave, from 1, or <see langword="null"/> when it is not in the ranking, or is
/// revealed already.
/// </param>
public sealed record TopJudge(RoundId RoundId, int QuestionNumber, int Opening, int? Rank) : GameMasterRoundIntent(RoundId);
