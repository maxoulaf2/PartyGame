using System.Collections.Immutable;
using PartyGame.Engine.State;
using PartyGame.Engine.Text;

namespace PartyGame.Engine.Scores;

/// <summary>
/// Ranks the players or the teams of a game by their score. The engine alone ranks them: the clients show the ranks they receive.
/// </summary>
public static class Ranking
{
    /// <summary>
    /// Every player by rank, then in alphabetical order of nickname within a rank. Players with the same score share
    /// their rank, and the next rank counts them (1, 1, 3), whether they are connected or joined during the game.
    /// </summary>
    /// <param name="players">The registered players, in any order.</param>
    public static ImmutableArray<Standing> Of(ImmutableArray<Player> players) =>
        Rank(players, p => p.Score, p => p.Nickname, (player, rank, tied, _) => new Standing(player, rank, tied));

    /// <summary>
    /// Every team by rank, with the rules of the players. The score of a team is that of its current players, with what the
    /// multipliers added to them.
    /// </summary>
    /// <param name="teams">The teams, in any order.</param>
    /// <param name="players">The registered players, in any order.</param>
    public static ImmutableArray<TeamRank> OfTeams(ImmutableArray<Team> teams, ImmutableArray<Player> players) =>
        Rank(
            teams,
            team => players.Where(p => p.TeamId == team.Id).Sum(p => p.Score + p.TeamBonus),
            team => team.Name,
            (team, rank, tied, score) => new TeamRank(team, rank, tied, score));

    private static ImmutableArray<TRanked> Rank<T, TRanked>(
        ImmutableArray<T> items, Func<T, int> scoreOf, Func<T, string> nameOf, Func<T, int, bool, int, TRanked> create)
    {
        // Alphabetical as players read it, accents and case aside, then by code point so that the order never depends on
        // the culture of the host nor on the order of arrival.
        var ordered = items
            .Select(item => (Item: item, Score: scoreOf(item)))
            .OrderByDescending(entry => entry.Score)
            .ThenBy(entry => TextComparison.Key(nameOf(entry.Item)), StringComparer.Ordinal)
            .ThenBy(entry => nameOf(entry.Item), StringComparer.Ordinal)
            .ToImmutableArray();

        var builder = ImmutableArray.CreateBuilder<TRanked>(ordered.Length);
        var rank = 0;
        for (var i = 0; i < ordered.Length; i++)
        {
            var score = ordered[i].Score;
            var tiedWithPrevious = i > 0 && ordered[i - 1].Score == score;
            rank = tiedWithPrevious ? rank : i + 1;
            var tied = tiedWithPrevious || (i < ordered.Length - 1 && ordered[i + 1].Score == score);
            builder.Add(create(ordered[i].Item, rank, tied, score));
        }

        return builder.MoveToImmutable();
    }
}
