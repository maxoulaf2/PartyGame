using PartyGame.Contracts;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Players;

/// <summary>
/// The teams of the game: created by the game master in the lobby, joined by the players. A game without any is played
/// alone, and one with teams never changes back once started.
/// </summary>
public static class Teams
{
    /// <summary>Teams a game may have, so that the TV screen shows them all.</summary>
    public const int MaxCount = 6;

    /// <summary>Teams a game played in teams needs to start.</summary>
    public const int MinCount = 2;

    internal static Transition Create(GameState state, CreateTeam create, GameContext context)
    {
        if (state.Phase != GamePhase.Lobby)
        {
            return Transition.Rejected(state, RejectionReason.GameAlreadyStarted);
        }

        if (state.Teams.Length >= MaxCount)
        {
            return Transition.Rejected(state, RejectionReason.TooManyTeams);
        }

        if (Check(state, create.Name, renamed: null, out var name) is { } rejection)
        {
            return Transition.Rejected(state, rejection);
        }

        // The first colour no team has: deleting a team never changes the colour of the others.
        var color = Enumerable.Range(0, MaxCount).First(c => state.Teams.All(team => team.Color != c));
        Span<byte> bytes = stackalloc byte[16];
        context.Random.NextBytes(bytes);
        return new Transition(state with { Teams = state.Teams.Add(new Team(new TeamId(new Guid(bytes)), name, color)) }, []);
    }

    internal static Transition Rename(GameState state, RenameTeam rename)
    {
        var team = state.Teams.FirstOrDefault(t => t.Id == rename.TeamId);
        if (team is null)
        {
            return Transition.Rejected(state, RejectionReason.TeamUnknown);
        }

        if (Check(state, rename.Name, renamed: team, out var name) is { } rejection)
        {
            return Transition.Rejected(state, rejection);
        }

        return string.Equals(team.Name, name, StringComparison.Ordinal)
            ? Transition.Unchanged(state)
            : new Transition(state with { Teams = state.Teams.Replace(team, team with { Name = name }) }, []);
    }

    internal static Transition Delete(GameState state, DeleteTeam delete)
    {
        if (state.Phase != GamePhase.Lobby)
        {
            return Transition.Rejected(state, RejectionReason.GameAlreadyStarted);
        }

        var team = state.Teams.FirstOrDefault(t => t.Id == delete.TeamId);
        return team is null
            ? Transition.Rejected(state, RejectionReason.TeamUnknown)
            : new Transition(
                state with
                {
                    Teams = state.Teams.Remove(team),
                    Players = [.. state.Players.Select(p => p.TeamId == team.Id ? p with { TeamId = null } : p)],
                },
                []);
    }

    /// <summary>
    /// Places a player at the request of the game master, at any moment. Once the game is started, a player may no longer
    /// be left without a team: the rounds in progress count on them.
    /// </summary>
    internal static Transition Assign(GameState state, AssignTeam assign)
    {
        if (assign.TeamId is null && state.Phase != GamePhase.Lobby)
        {
            return Transition.Rejected(state, RejectionReason.GameAlreadyStarted);
        }

        return Place(state, assign.PlayerId, assign.TeamId);
    }

    /// <summary>
    /// Places the player in the team they chose: freely in the lobby, then only while they have none.
    /// </summary>
    internal static Transition Choose(GameState state, ChooseTeam choose)
    {
        var player = state.Players.FirstOrDefault(p => p.Id == choose.PlayerId);
        if (player is null)
        {
            return Transition.Rejected(state, RejectionReason.PlayerUnknown);
        }

        if (!CanChoose(state, player))
        {
            return Transition.Rejected(state, RejectionReason.TeamFixed);
        }

        return player.TeamId != choose.CurrentTeamId
            ? Transition.Rejected(state, RejectionReason.TeamObsolete)
            : Place(state, player.Id, choose.TeamId);
    }

    /// <summary>
    /// Places each player without a team, in order of arrival, in the smallest team then, the first created among equals.
    /// </summary>
    internal static Transition Distribute(GameState state)
    {
        if (state.Phase != GamePhase.Lobby)
        {
            return Transition.Rejected(state, RejectionReason.GameAlreadyStarted);
        }

        if (state.Teams.IsEmpty)
        {
            return Transition.Rejected(state, RejectionReason.TeamUnknown);
        }

        var distributed = state;
        foreach (var player in state.Players.Where(p => p.TeamId is null))
        {
            var smallest = distributed.Teams.MinBy(team => SizeOf(distributed, team.Id))!;
            distributed = Place(distributed, player.Id, smallest.Id).State;
        }

        return ReferenceEquals(distributed, state) ? Transition.Unchanged(state) : new Transition(distributed, []);
    }

    /// <summary>
    /// Why the teams keep the game from starting, or <see langword="null"/> when they do not.
    /// </summary>
    internal static RejectionReason? CheckStart(GameState state) =>
        state.Teams.IsEmpty ? null
        : state.Teams.Length < MinCount ? RejectionReason.NotEnoughTeams
        : state.Players.Any(p => p.TeamId is null) ? RejectionReason.PlayersWithoutTeam
        : state.Teams.Any(team => SizeOf(state, team.Id) == 0) ? RejectionReason.TeamEmpty
        : null;

    internal static bool CanChoose(GameState state, Player player) =>
        !state.Teams.IsEmpty && (state.Phase == GamePhase.Lobby || (state.IsInProgress && player.TeamId is null));

    /// <summary>
    /// What <paramref name="points"/> earned by a player are worth for their team: more for a team smaller than the largest
    /// one, in proportion of their sizes, so that teams answering equally well score alike. Every registered player counts,
    /// connected or not: a phone asleep changes nothing.
    /// </summary>
    internal static int PointsFor(GameState state, TeamId team, int points)
    {
        var (largest, size) = Sizes(state, team);
        return (int)Math.Round((decimal)points * largest / size, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// The multiplier of <see cref="PointsFor"/> as the screens show it, to two decimals.
    /// </summary>
    internal static double MultiplierOf(GameState state, TeamId team)
    {
        var (largest, size) = Sizes(state, team);
        return Math.Round((double)largest / size, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// The sizes of the largest team and of a team, which counts as the largest while it is empty: it earns nothing.
    /// </summary>
    private static (int Largest, int Size) Sizes(GameState state, TeamId team)
    {
        var largest = state.Teams.Max(t => SizeOf(state, t.Id));
        return SizeOf(state, team) is var size and > 0 ? (largest, size) : (1, 1);
    }

    private static int SizeOf(GameState state, TeamId team) => state.Players.Count(p => p.TeamId == team);

    private static Transition Place(GameState state, PlayerId playerId, TeamId? teamId)
    {
        var player = state.Players.FirstOrDefault(p => p.Id == playerId);
        if (player is null)
        {
            return Transition.Rejected(state, RejectionReason.PlayerUnknown);
        }

        if (teamId is not null && state.Teams.All(team => team.Id != teamId))
        {
            return Transition.Rejected(state, RejectionReason.TeamUnknown);
        }

        return player.TeamId == teamId
            ? Transition.Unchanged(state)
            : new Transition(state with { Players = state.Players.Replace(player, player with { TeamId = teamId }) }, []);
    }

    private static RejectionReason? Check(GameState state, string typed, Team? renamed, out string name)
    {
        var valid = NicknameRules.TryNormalize(typed, out var normalized);
        name = normalized ?? string.Empty;
        return !valid ? RejectionReason.TeamNameInvalid
            : state.Teams.Any(team => team != renamed && NicknameRules.AreSame(team.Name, normalized!)) ? RejectionReason.TeamNameTaken
            : null;
    }
}
