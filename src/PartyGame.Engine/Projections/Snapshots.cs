using System.Collections.Immutable;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;
using PartyGame.Engine.Lobby;
using PartyGame.Engine.Modes;
using PartyGame.Engine.Packs;
using PartyGame.Engine.Players;
using PartyGame.Engine.Scores;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Projections;

/// <summary>
/// Projects the state of the game for each role. The state itself never reaches a client: what a projection leaves out
/// cannot leak, whoever opens the TV page or the developer tools of a phone. During a round, the game mode of the round
/// projects its own view for each role.
/// </summary>
/// <param name="modes">The game modes that play the rounds of the packs.</param>
public sealed class Snapshots(GameModes modes)
{
    /// <summary>
    /// What the TV screen shows: public information only.
    /// </summary>
    /// <param name="state">The current state.</param>
    public DisplaySnapshot ForDisplay(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return new DisplaySnapshot(
            state.GameId,
            state.Version,
            PhaseOf(state),
            state.JoinAddress,
            [.. state.Players.Select(p => new DisplayPlayer(p.Id, p.Nickname, p.IsConnected, p.TeamId))],
            PackTitleOf(state),
            RoundInfoOf(state),
            RoundInProgress(state) is var (mode, round) ? mode.ProjectForDisplay(round.State!, state) : null,
            SlideOf(state),
            state.Teams.IsEmpty ? RankingOf(state) : [],
            state.JoinCodeShown,
            PreviewOf(state) is var (previewMode, preview, step, shown, slide)
                ? new DisplayPreview(
                    preview.Round,
                    step,

                    // Without any player, and with the media files of the preview: the round is projected as during a game.
                    shown is null ? null : previewMode.ProjectForDisplay(shown.Round, state with { Players = [], Media = preview.Media }),
                    slide)
                : null,
            FinishedAtOf(state),
            PausedAtOf(state),
            SoundsOf(state),
            GameTitleOf(state),
            TeamsOf(state),
            TeamRankingOf(state),
            BestPlayersOf(state));
    }

    /// <summary>
    /// What the game master console shows.
    /// </summary>
    /// <param name="state">The current state.</param>
    public GameMasterSnapshot ForGameMaster(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return new GameMasterSnapshot(
            state.GameId,
            state.Version,
            PhaseOf(state),
            [.. state.Players.Select(p => new GameMasterPlayer(p.Id, p.Nickname, p.IsConnected, p.Score, state.ReconnectionCodes.GetValueOrDefault(p.Id), p.TeamId))],
            Launch.MinimumPlayerCount,
            state.JoinAddress,
            [.. state.JoinAddressCandidates.Select(c => new GameMasterJoinAddress(c.Address, c.InterfaceName))],
            state.Phase == GamePhase.Lobby ? CatalogOf(state.Catalog) : null,
            state.SelectedPackId,
            PackTitleOf(state),
            RoundInfoOf(state),
            RoundInProgress(state) is var (mode, round) ? mode.ProjectForGameMaster(round.State!, state) : null,
            SlideOf(state),
            RankingOf(state),
            NextRoundTitleOf(state),
            state.CurrentRound?.IsSkipped ?? false,
            SavedGameOf(state),
            state.JoinCodeShown,
            PreviewOf(state) is var (_, preview, step, shown, _)
                ? new GameMasterPreview(preview.PackId, preview.Round, step, shown?.HasExcerpt ?? false)
                : null,
            PausedAtOf(state),
            ScheduleOf(state),
            state.AmbientSound,
            GameTitleOf(state),
            TeamsOf(state),
            TeamRankingOf(state));
    }

    /// <summary>
    /// What the phone of <paramref name="player"/> shows: public information and what is meant for this player only.
    /// </summary>
    /// <param name="state">The current state.</param>
    /// <param name="player">A player registered in <paramref name="state"/>.</param>
    public PlayerSnapshot ForPlayer(GameState state, Player player)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(player);
        var canChooseTeam = Teams.CanChoose(state, player);
        return new PlayerSnapshot(
            state.GameId,
            state.Version,
            PhaseOf(state),
            player.Id,
            player.Nickname,
            player.Score,
            state.Players.Length,
            RoundInfoOf(state),
            state.TakesPart(player) && RoundInProgress(state) is var (mode, round) ? mode.ProjectForPlayer(round.State!, state, player) : null,
            state.Teams.IsEmpty ? StandingOf(state, player) : null,
            FinishedAtOf(state),
            PausedAtOf(state),
            GameTitleOf(state),
            player.TeamId,
            state.Teams.FirstOrDefault(team => team.Id == player.TeamId)?.Name,
            canChooseTeam,
            canChooseTeam ? TeamsOf(state) : [],
            TeamStandingOf(state, player));
    }

    /// <summary>
    /// The name shown instead of PartyGame, as <c>global.json</c> sets it, or <see langword="null"/> to keep it. Public: the
    /// welcome of every connection tells it too, before a phone registers.
    /// </summary>
    /// <param name="state">The current state.</param>
    public static string? GameTitleOf(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        return state.Catalog.Global.Descriptor?.Title;
    }

    /// <summary>
    /// The sounds of the pack in play, or of the pack chosen in the lobby, else those of <c>global.json</c>, by the URL of
    /// their media file: those without one are the sounds of the build. Never their path.
    /// </summary>
    private static DisplaySounds SoundsOf(GameState state)
    {
        var pack = (state.Pack ?? (state.SelectedPackId is { } packId ? state.Catalog.Find(packId)?.Descriptor : null))?.Sounds;
        var global = state.Catalog.Global.Descriptor?.Sounds;
        return new DisplaySounds(
            state.AmbientSound,
            Url(pack?.Lobby, global?.Lobby),
            Url(pack?.Reveal, global?.Reveal),
            Url(pack?.Podium, global?.Podium),
            Url(pack?.FinalCountdown, global?.FinalCountdown),
            Url(pack?.TimeUp, global?.TimeUp),
            Url(pack?.AllAnswered, global?.AllAnswered),
            Url(pack?.Buzz, global?.Buzz),
            Url(pack?.Correct, global?.Correct),
            Url(pack?.Wrong, global?.Wrong),
            Url(pack?.PlayerJoined, global?.PlayerJoined));

        // The sound of the pack wins, even without an identifier yet: in the lobby, only the music of the lobby of the pack
        // has one, and the build plays the others rather than those of global.json.
        string? Url(MediaPath? ofPack, MediaPath? ofGlobal) => (ofPack, ofGlobal) switch
        {
            ({ } media, _) => state.Media.Files.ContainsValue(media) ? state.Media.UrlOf(media) : null,
            (null, { } media) => state.GlobalMedia.Files.ContainsValue(media) ? state.GlobalMedia.UrlOf(media) : null,
            _ => null,
        };
    }

    private static long? PausedAtOf(GameState state) => state.PausedAt?.ToUnixTimeMilliseconds();

    private static long? FinishedAtOf(GameState state) =>
        state.Phase == GamePhase.Finished ? state.FinishedAt?.ToUnixTimeMilliseconds() : null;

    private static Phase PhaseOf(GameState state) => state.Phase switch
    {
        GamePhase.Lobby => Phase.Lobby,
        GamePhase.RoundIntro => state.CurrentRound?.SlideIndex is null ? Phase.RoundIntro : Phase.Slide,
        GamePhase.Round => Phase.Round,
        GamePhase.BetweenRounds => Phase.BetweenRounds,
        GamePhase.Finished => Phase.Finished,
        GamePhase.ResumePending => Phase.ResumePending,
        _ => throw new InvalidOperationException($"Phase {state.Phase} has no projection."),
    };

    /// <summary>
    /// The title of the pack the game plays, or of the pack chosen in the lobby. None while a saved game waits for the game
    /// master, who may yet resume it with another pack.
    /// </summary>
    private static string? PackTitleOf(GameState state) =>
        state.Phase == GamePhase.ResumePending
            ? null
            : state.Pack?.Title ?? (state.SelectedPackId is { } id ? state.Catalog.Find(id)?.Title : null);

    /// <summary>
    /// What the game master needs to decide about the game found saved: where it stopped and with how many players, never
    /// its questions nor who the players are.
    /// </summary>
    private GameMasterSavedGame? SavedGameOf(GameState state) =>
        state is { Phase: GamePhase.ResumePending, PendingGame: { } pending }
            ? new GameMasterSavedGame(
                pending.Game.GameId,
                pending.SavedAt.ToUnixTimeMilliseconds(),
                PhaseOf(pending.Game),
                PackTitleOf(pending.Game),
                RoundInfoOf(pending.Game),
                RoundInProgress(pending.Game) is var (mode, round) ? mode.StepOf(round.State!) : null,
                pending.Game.Players.Length,
                [.. pending.MissingMedia.Select(media => media.Value)])
            : null;

    /// <summary>
    /// What the game master needs to choose a pack: the rounds of each one, never its questions nor its answers, and why
    /// the invalid ones cannot be chosen.
    /// </summary>
    private static GameMasterPackCatalog CatalogOf(PackCatalog catalog) =>
        new(
            catalog.Directory,
            [
                .. catalog.Packs.Select(pack => new GameMasterPack(
                    pack.Id,
                    pack.Title,
                    pack.RoundCount,
                    pack.IsValid,
                    pack.IsValid ? [.. pack.Descriptor.Rounds.Select(r => new GameMasterPackRound(r.Title, GameModes.TypeOf(r)))] : [],
                    pack.Problems)),
            ],
            catalog.Global.Problems,
            !catalog.Global.Intro.IsEmpty);

    /// <summary>
    /// What every role knows of the round announced or in progress, or of the round that just finished between two rounds
    /// and once the game is finished; <see langword="null"/> before the first round.
    /// </summary>
    /// <param name="state">The current state.</param>
    public static RoundInfo? RoundInfoOf(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.CurrentRound is not { } round)
        {
            return null;
        }

        // Its position in the game, not in the pack: the rounds withdrawn do not count.
        var descriptor = state.Rounds[round.Index];
        return new RoundInfo(
            round.Id,
            state.Schedule.Past.Length + 1,
            state.Schedule.Count,
            descriptor.Title,
            GameModes.TypeOf(descriptor),
            descriptor.Description);
    }

    /// <summary>
    /// Every round of the pack, where it stands in the programme, once the game is started.
    /// </summary>
    private static ImmutableArray<GameMasterScheduledRound> ScheduleOf(GameState state)
    {
        if (state.CurrentRound is not { } current)
        {
            return [];
        }

        var schedule = state.Schedule;
        GameMasterScheduledRound Of(int index, ScheduledRoundStatus status) =>
            new(index, state.Rounds[index].Title, GameModes.TypeOf(state.Rounds[index]), status);
        return
        [
            .. schedule.Past.Select(i => Of(i, schedule.Skipped.Contains(i) ? ScheduledRoundStatus.Skipped : ScheduledRoundStatus.Played)),
            Of(current.Index, ScheduledRoundStatus.Current),
            .. schedule.Upcoming.Select(i => Of(i, ScheduledRoundStatus.Upcoming)),
            .. schedule.Withdrawn.Select(i => Of(i, ScheduledRoundStatus.Withdrawn)),
        ];
    }

    /// <summary>
    /// The ranking between two rounds and once the game is finished, when every point of the round that just finished is
    /// awarded: during a round, the screens show the round alone.
    /// </summary>
    private static ImmutableArray<RankedPlayer> RankingOf(GameState state) =>
        [.. StandingsOf(state).Select(s => new RankedPlayer(s.Player.Id, s.Player.Nickname, s.Player.IsConnected, s.Rank, s.IsTied, s.Player.Score, s.Player.PreviousRank))];

    /// <summary>
    /// The rank of <paramref name="player"/> alone: the phone of a player learns nothing else of the others. A player
    /// who joined once the game was finished has none.
    /// </summary>
    private static PlayerStanding? StandingOf(GameState state, Player player)
    {
        var standings = StandingsOf(state);
        return standings.FirstOrDefault(s => s.Player.Id == player.Id) is { } standing
            ? new PlayerStanding(standing.Rank, standing.IsTied, standings.Length)
            : null;
    }

    /// <summary>
    /// The players by rank, between two rounds and once the game is finished; none otherwise. Those who joined once the
    /// game was finished played no round: they are not ranked, so that the final ranking stays that of the game.
    /// </summary>
    private static ImmutableArray<Standing> StandingsOf(GameState state) =>
        state.Phase is GamePhase.BetweenRounds or GamePhase.Finished
            ? Ranking.Of([.. state.Players.Where(p => !p.JoinedAfterEnd && state.TakesPart(p))])
            : [];

    private static ImmutableArray<TeamInfo> TeamsOf(GameState state) =>
        [.. state.Teams.Select(team => new TeamInfo(team.Id, team.Name, team.Color, MembersOf(state, team), Teams.MultiplierOf(state, team.Id)))];

    private static ImmutableArray<string> MembersOf(GameState state, Team team) =>
        [.. state.Players.Where(p => p.TeamId == team.Id).Select(p => p.Nickname)];

    /// <summary>
    /// The teams by rank, when the players would be; none when everybody plays alone.
    /// </summary>
    private static ImmutableArray<TeamRank> TeamRanksOf(GameState state) =>
        state.Phase is GamePhase.BetweenRounds or GamePhase.Finished ? Ranking.OfTeams(state.Teams, state.Players) : [];

    private static ImmutableArray<RankedTeam> TeamRankingOf(GameState state) =>
        [
            .. TeamRanksOf(state).Select(t => new RankedTeam(
                t.Team.Id,
                t.Team.Name,
                t.Team.Color,
                MembersOf(state, t.Team),
                Teams.MultiplierOf(state, t.Team.Id),
                t.Rank,
                t.IsTied,
                t.Score,
                t.Team.PreviousRank)),
        ];

    private static TeamStanding? TeamStandingOf(GameState state, Player player)
    {
        var ranks = TeamRanksOf(state);
        return ranks.FirstOrDefault(t => t.Team.Id == player.TeamId) is { } team
            ? new TeamStanding(team.Rank, team.IsTied, ranks.Length, team.Score)
            : null;
    }

    /// <summary>
    /// The players with the most points of their own once a game played in teams is finished, whose ranking shows no player.
    /// </summary>
    private static ImmutableArray<BestPlayer> BestPlayersOf(GameState state) =>
        state.Phase == GamePhase.Finished && !state.Teams.IsEmpty
            ? [.. StandingsOf(state).Where(s => s is { Rank: 1, Player.Score: > 0 }).Select(s => new BestPlayer(s.Player.Nickname, s.Player.Score))]
            : [];

    private static string? NextRoundTitleOf(GameState state) =>
        state is { Phase: GamePhase.BetweenRounds, Schedule.Upcoming: [var next, ..] } ? state.Rounds[next].Title : null;

    /// <summary>
    /// The step of the pack previewed: a slide of its round, which come first, or a step built by the game mode of the round.
    /// Never part of the projection of a player.
    /// </summary>
    private (IGameMode Mode, PackPreview Preview, RoundStep Step, RoundPreview? Shown, SlideView? Slide)? PreviewOf(GameState state)
    {
        if (state.Preview is not { } preview)
        {
            return null;
        }

        var descriptor = preview.Pack.Rounds[preview.RoundIndex];
        var mode = modes.For(descriptor);
        var slides = descriptor.Slides;
        var step = new RoundStep(preview.StepIndex + 1, slides.Length + mode.CountPreviewSteps(descriptor));
        return preview.StepIndex < slides.Length
            ? (mode, preview, step, null, SlideViewOf(slides, preview.StepIndex, preview.Media))
            : (mode, preview, step, mode.Preview(descriptor, preview.StepIndex - slides.Length, preview.ExcerptStartsAt), null);
    }

    /// <summary>
    /// The slide shown before the round announced, or before the lobby, if any: public, so the TV screen and the console see
    /// the same. The phones never do.
    /// </summary>
    private static SlideView? SlideOf(GameState state) => state switch
    {
        { Phase: GamePhase.RoundIntro, CurrentRound: { SlideIndex: { } index } round } =>
            SlideViewOf(state.Rounds[round.Index].Slides, index, state.Media),
        { Phase: GamePhase.Lobby, IntroSlideIndex: { } index } =>
            SlideViewOf(state.Catalog.Global.Intro, index, state.GlobalMedia),
        _ => null,
    };

    private static SlideView SlideViewOf(ImmutableArray<Slide> slides, int index, PackMedia media)
    {
        var slide = slides[index];
        return new SlideView(
            index + 1,
            slides.Length,
            slide.Image is { } image ? media.UrlOf(image) : null,
            slide.Video is { } video ? media.UrlOf(video) : null,
            slide.Text);
    }

    /// <summary>
    /// The round in progress and its game mode, which alone knows what each role may see of it. Between two rounds, the
    /// last round played has no view anymore.
    /// </summary>
    private (IGameMode Mode, PlayedRound Round)? RoundInProgress(GameState state) =>
        state is { Phase: GamePhase.Round, CurrentRound: { } round } ? (modes.For(state.Rounds[round.Index]), round) : null;
}
