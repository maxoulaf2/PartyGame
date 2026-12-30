using PartyGame.Engine.State;

namespace PartyGame.Engine.Scores;

/// <summary>
/// Where a team stands in the ranking of the game.
/// </summary>
/// <param name="Team">The team.</param>
/// <param name="Rank">Rank of the team, from 1, shared and counted as that of a <see cref="Standing"/>.</param>
/// <param name="IsTied">Whether another team shares <paramref name="Rank"/>.</param>
/// <param name="Score">The points of the team.</param>
public sealed record TeamRank(Team Team, int Rank, bool IsTied, int Score);
