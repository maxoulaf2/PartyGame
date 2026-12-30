using System.Collections.Immutable;
using PartyGame.Contracts;
using PartyGame.Engine.Effects;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.Modes;
using PartyGame.Engine.Players;
using PartyGame.Engine.Scores;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Rounds;

/// <summary>
/// Sequence of the rounds of the pack: each one is announced, started by the game master, fed with the inputs aimed at it
/// and ended by its game mode, then the game master asks for the next one, until the last one.
/// </summary>
internal static class RoundFlow
{
    /// <summary>
    /// Announces the first round to come of the programme, after its slides if it has some: its game mode does not play it
    /// until the game master starts it. The current round, if any, joins those past. The ranking the players leave is
    /// remembered, for the next one to show who gained or lost places: none before the first round.
    /// </summary>
    public static Transition Announce(GameState state, GameContext context)
    {
        var schedule = state.Schedule;
        if (state.CurrentRound is { } previous)
        {
            schedule = schedule with
            {
                Past = schedule.Past.Add(previous.Index),
                Skipped = previous.IsSkipped ? schedule.Skipped.Add(previous.Index) : schedule.Skipped,
            };
        }

        var ranks = state.CurrentRound is null ? [] : Ranking.Of(state.Players).ToDictionary(s => s.Player.Id, s => s.Rank);
        var teamRanks = state.CurrentRound is null ? [] : Ranking.OfTeams(state.Teams, state.Players).ToDictionary(t => t.Team.Id, t => t.Rank);
        var index = schedule.Upcoming[0];
        return new(
            state with
            {
                Phase = GamePhase.RoundIntro,
                Players = [.. state.Players.Select(p => p with { PreviousRank = ranks.TryGetValue(p.Id, out var rank) ? rank : null })],
                Teams = [.. state.Teams.Select(t => t with { PreviousRank = teamRanks.TryGetValue(t.Id, out var rank) ? rank : null })],
                CurrentRound = new PlayedRound(NewRoundId(context.Random), index, State: null)
                {
                    SlideIndex = state.Rounds[index].Slides.IsEmpty ? null : 0,
                },
                Schedule = schedule with { Upcoming = schedule.Upcoming.RemoveAt(0) },
            },
            []);
    }

    /// <summary>
    /// Starts the round announced that the game master names: a request sent twice, or by two consoles at once, starts it
    /// only once. Every activity has a game mode: the start of the game checked it.
    /// </summary>
    public static Transition Start(GameState state, StartRound start, GameModes modes, GameContext context)
    {
        if (state.Phase != GamePhase.RoundIntro)
        {
            return Transition.Rejected(state, RejectionReason.NoRoundAnnounced);
        }

        var round = state.CurrentRound!;
        if (round.Id != start.RoundId)
        {
            return Transition.Rejected(state, RejectionReason.RoundMismatch);
        }

        if (round.SlideIndex is not null)
        {
            return Transition.Rejected(state, RejectionReason.SlidesInProgress);
        }

        var descriptor = state.Rounds[round.Index];
        var started = modes.For(descriptor).Start(descriptor, Participating(state), context);
        if (started.Rejection is { } rejection)
        {
            throw new InvalidOperationException($"Game mode for {descriptor.GetType().Name} rejected the start of a round: {rejection}.");
        }

        var playing = round with { State = started.State };
        return Apply(state with { Phase = GamePhase.Round, CurrentRound = playing }, playing, started, modes, context);
    }

    /// <summary>
    /// Moves on from the slide shown before the round announced that the game master names: to the next one, or to the
    /// announcement of the round after the last one or when the game master skips the rest. A request sent twice, or by two
    /// consoles at once, moves on only once.
    /// </summary>
    public static Transition NextSlide(GameState state, NextSlide next)
    {
        if (state is not { Phase: GamePhase.RoundIntro, CurrentRound: { SlideIndex: { } index } round })
        {
            return Transition.Rejected(state, RejectionReason.NoSlideShown);
        }

        if (round.Id != next.RoundId)
        {
            return Transition.Rejected(state, RejectionReason.RoundMismatch);
        }

        if (index + 1 != next.SlideNumber)
        {
            return Transition.Rejected(state, RejectionReason.SlideMismatch);
        }

        var following = index + 1;
        int? shown = next.SkipRest || following == state.Rounds[round.Index].Slides.Length ? null : following;
        return new Transition(state with { CurrentRound = round with { SlideIndex = shown } }, []);
    }

    /// <summary>
    /// Announces the round that follows the one the game master names, which must be the one that just finished: a request
    /// sent twice, or by two consoles at once, announces it only once. When the game master withdrew every round to come
    /// since, the game is finished instead.
    /// </summary>
    public static Transition Next(GameState state, NextRound next, GameContext context)
    {
        if (state.Phase != GamePhase.BetweenRounds)
        {
            return Transition.Rejected(state, RejectionReason.NotBetweenRounds);
        }

        var finished = state.CurrentRound!;
        if (finished.Id != next.AfterRound)
        {
            return Transition.Rejected(state, RejectionReason.RoundMismatch);
        }

        return state.Schedule.Upcoming.IsEmpty
            ? new Transition(state with { Phase = GamePhase.Finished, FinishedAt = context.Now }, [])
            : Announce(state, context);
    }

    /// <summary>
    /// Ends the round in progress, or announced, that the game master names, without its game mode, since it may be what
    /// keeps failing, even to start.
    /// The points already added to the scores stay, those its question in progress would award are never awarded, and its
    /// timers are cancelled. The game then goes between two rounds, or is finished after the last one, as when the mode
    /// ends the round itself. A request sent twice, or by two consoles at once, skips the round only once.
    /// </summary>
    public static Transition Skip(GameState state, SkipRound skip, GameContext context)
    {
        if (state.Phase is not (GamePhase.Round or GamePhase.RoundIntro))
        {
            return Transition.Rejected(state, RejectionReason.NotInRound);
        }

        var round = state.CurrentRound!;
        if (round.Id != skip.RoundId)
        {
            return Transition.Rejected(state, RejectionReason.RoundMismatch);
        }

        return new Transition(
            Ended(state, context) with { CurrentRound = round with { IsSkipped = true } },
            [new CancelRoundTimers(round.Id)]);
    }

    /// <summary>
    /// Hands an intent of a player to the round it names, once: an intent numbered up to the last one accepted from the
    /// player was already handled, and never reaches the game mode again. Only an accepted intent counts as handled: a
    /// rejected one leaves the state as it is, and is judged again if sent again.
    /// </summary>
    public static Transition HandlePlayerIntent(GameState state, PlayerRoundInput input, GameModes modes, GameContext context)
    {
        var player = state.Players.FirstOrDefault(p => p.Id == input.PlayerId);
        if (player is null)
        {
            return Transition.Rejected(state, RejectionReason.PlayerUnknown);
        }

        if (!state.TakesPart(player))
        {
            return Transition.Rejected(state, RejectionReason.TeamMissing);
        }

        if (input.ClientSeq <= player.LastClientSeq)
        {
            return Transition.Rejected(state, RejectionReason.IntentAlreadyHandled);
        }

        var handled = HandleIntent(state, input, input.RoundIntent.RoundId, modes, context);
        if (handled.Rejection is not null)
        {
            return handled;
        }

        // Even when the mode changes nothing, so that the intent sent again is not handled again. The player as the mode
        // left them, with the points it may have awarded for the intent.
        var acting = handled.State.Players.First(p => p.Id == player.Id);
        var players = handled.State.Players.Replace(acting, acting with { LastClientSeq = input.ClientSeq });
        return new Transition(handled.State with { Players = players }, handled.Effects);
    }

    public static Transition HandleGameMasterIntent(GameState state, GameMasterRoundInput input, GameModes modes, GameContext context) =>
        HandleIntent(state, input, input.RoundIntent.RoundId, modes, context);

    /// <summary>
    /// Hands a timer to the round that scheduled it, as long as that round is in progress. A timer of a round that is over
    /// never reaches a game mode, which would take it for one of its own.
    /// </summary>
    public static Transition HandleTimer(GameState state, TimerElapsed timer, GameModes modes, GameContext context)
    {
        if (state.Phase != GamePhase.Round || timer.RoundId is null || timer.RoundId != state.CurrentRound!.Id)
        {
            return Transition.Rejected(state, RejectionReason.UnexpectedTimer);
        }

        return Handle(state, timer, modes, context);
    }

    /// <summary>
    /// Hands the time spent offline to the round in progress of a game just resumed, for it to move its deadlines on and
    /// schedule its timers again. Out of a round, nothing waits for any time: there is nothing to resume. Nor in a game
    /// saved paused: its round waits for the game master to resume it, which moves its deadlines on by the whole pause.
    /// </summary>
    public static Transition Resume(GameState state, GameResumed resumed, GameModes modes, GameContext context) =>
        state.Phase != GamePhase.Round || state.PausedAt is not null
            ? Transition.Unchanged(state)
            : ResumeRound(state, context.Now - resumed.SavedAt, modes, context);

    /// <summary>
    /// Hands the time the round in progress stood still to its game mode, for it to move its deadlines on by
    /// <paramref name="shift"/> and schedule its timers again: after a restart, or a pause.
    /// </summary>
    public static Transition ResumeRound(GameState state, TimeSpan shift, GameModes modes, GameContext context)
    {
        var round = state.CurrentRound!;
        var descriptor = state.Rounds[round.Index];
        var handled = modes.For(descriptor).ResumeRound(round.State!, Participating(state), shift, context);
        if (handled.Rejection is { } rejection)
        {
            throw new InvalidOperationException($"Game mode for {descriptor.GetType().Name} rejected the resumption of a round: {rejection}.");
        }

        return Apply(state, round, handled, modes, context);
    }

    private static Transition HandleIntent(GameState state, GameInput input, RoundId roundId, GameModes modes, GameContext context)
    {
        if (state.Phase != GamePhase.Round)
        {
            return Transition.Rejected(state, RejectionReason.NotInRound);
        }

        if (roundId != state.CurrentRound!.Id)
        {
            return Transition.Rejected(state, RejectionReason.RoundMismatch);
        }

        return Handle(state, input, modes, context);
    }

    private static Transition Handle(GameState state, GameInput input, GameModes modes, GameContext context)
    {
        var round = state.CurrentRound!;
        var handled = modes.For(state.Rounds[round.Index]).Handle(round.State!, input, Participating(state), context);
        return Apply(state, round, handled, modes, context);
    }

    /// <summary>
    /// Folds what the game mode did into the game: its new round state, its effects with the timers marked, the points it
    /// awards, and the end of the round, after which the game goes between two rounds, or is finished after the last one.
    /// </summary>
    private static Transition Apply(GameState state, PlayedRound round, RoundTransition handled, GameModes modes, GameContext context)
    {
        if (handled.Rejection is { } rejection)
        {
            return Transition.Rejected(state, rejection);
        }

        ImmutableArray<Effect> effects =
            [.. handled.Effects.Select(effect => effect is ScheduleTimer timer ? timer with { RoundId = round.Id } : effect)];

        if (!handled.IsFinished && ReferenceEquals(handled.State, round.State) && handled.Points.IsEmpty)
        {
            return Transition.Unchanged(state) with { Effects = effects };
        }

        var played = state with
        {
            Players = Award(state, handled.Points, modes.For(state.Rounds[round.Index]).CompensatesTeamSize),
            CurrentRound = round with { State = handled.State },
        };
        return new Transition(handled.IsFinished ? Ended(played, context) : played, effects);
    }

    /// <summary>
    /// The game once its current round is over: between two rounds, or finished when no round is to come, from now on.
    /// </summary>
    private static GameState Ended(GameState state, GameContext context) =>
        state.Schedule.Upcoming.IsEmpty
            ? state with { Phase = GamePhase.Finished, FinishedAt = context.Now }
            : state with { Phase = GamePhase.BetweenRounds };

    /// <summary>
    /// Adds the points a round awards to the scores of the players. Players are never removed, so every player a round
    /// awards points to is still registered. In a mode that compensates the size of the teams, what the multiplier adds
    /// goes to the team alone, with the sizes of the moment: a late arrival never changes the points already won.
    /// </summary>
    private static ImmutableArray<Player> Award(GameState state, ImmutableDictionary<PlayerId, int> points, bool compensates)
    {
        return points.IsEmpty ? state.Players : [.. state.Players.Select(Awarded)];

        Player Awarded(Player player)
        {
            if (!points.TryGetValue(player.Id, out var earned))
            {
                return player;
            }

            var bonus = compensates && player.TeamId is { } team ? Teams.PointsFor(state, team, earned) - earned : 0;
            return player with { Score = player.Score + earned, TeamBonus = player.TeamBonus + bonus };
        }
    }

    /// <summary>
    /// The game as a mode sees it when it plays a round: without the late arrivals who have not chosen their team yet, whom
    /// nobody waits for.
    /// </summary>
    private static GameState Participating(GameState state) =>
        state.Players.All(state.TakesPart) ? state : state with { Players = [.. state.Players.Where(state.TakesPart)] };

    /// <summary>
    /// A round identifier drawn from the random generator of the context, so that a replayed game gets the same ones.
    /// </summary>
    internal static RoundId NewRoundId(Random random)
    {
        Span<byte> bytes = stackalloc byte[16];
        random.NextBytes(bytes);
        return new RoundId(new Guid(bytes));
    }
}
