namespace PartyGame.Contracts;

/// <summary>
/// Where the team of a player stands in the ranking of the game, as their phone shows it between two rounds and once the
/// game is finished: never the scores of the other teams.
/// </summary>
/// <param name="Rank">Rank of the team, from 1. Teams with the same score share it.</param>
/// <param name="IsTied">Whether another team shares <paramref name="Rank"/>.</param>
/// <param name="RankedCount">Number of teams, this one included.</param>
/// <param name="Score">The points of the team.</param>
public sealed record TeamStanding(int Rank, bool IsTied, int RankedCount, int Score);
