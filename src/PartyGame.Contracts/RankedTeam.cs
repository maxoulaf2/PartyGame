using System.Collections.Immutable;

namespace PartyGame.Contracts;

/// <summary>
/// A team in the ranking of a game played in teams, as the TV screen and the game master console show it between two
/// rounds and once the game is finished. The server ranks the teams: a client neither sorts nor ranks anything.
/// </summary>
/// <param name="Id">Identifier of the team.</param>
/// <param name="Name">Name of the team, to show as plain text.</param>
/// <param name="Color">The colour of the team, as in <see cref="TeamInfo.Color"/>.</param>
/// <param name="Members">The nicknames of its players, in order of arrival.</param>
/// <param name="Multiplier">The multiplier of its points, as in <see cref="TeamInfo.Multiplier"/>.</param>
/// <param name="Rank">
/// Rank of the team, from 1: one more than the number of teams with more points, so that teams with the same score share it
/// and the next rank counts them (1, 1, 3).
/// </param>
/// <param name="IsTied">Whether another team shares <paramref name="Rank"/>.</param>
/// <param name="Score">The points of its current players, with what the multiplier added to them.</param>
/// <param name="PreviousRank">
/// Rank of the team in the ranking before this one, or <see langword="null"/> in the ranking after the first round.
/// </param>
public sealed record RankedTeam(
    TeamId Id,
    string Name,
    int Color,
    ImmutableArray<string> Members,
    double Multiplier,
    int Rank,
    bool IsTied,
    int Score,
    int? PreviousRank);
