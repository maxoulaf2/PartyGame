using System.Collections.Immutable;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;
using PartyGame.Contracts.Pinpoint;
using PartyGame.Engine.Effects;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Modes.Pinpoint;

/// <summary>
/// Plays the pinpoint rounds of the packs: each player puts a marker on an image, and the closest to the target earns the
/// most.
/// </summary>
public sealed class PinpointMode : GameMode<PinpointRoundDescriptor, PinpointRound>
{
    /// <inheritdoc />
    public override bool CompensatesTeamSize => true;

    /// <summary>
    /// The timer that locks the markers at the end of the countdown, unless every participant confirmed theirs before.
    /// </summary>
    public static readonly TimerId AnswersTimer = new("pinpoint-answers");

    /// <summary>
    /// Finds nothing: the bounds of the descriptor and the check of its images already tell everything.
    /// </summary>
    /// <inheritdoc />
    public override ImmutableArray<PackProblem> Validate(PinpointRoundDescriptor descriptor, string path) => [];

    /// <summary>
    /// Presents the first question of the round.
    /// </summary>
    /// <inheritdoc />
    public override RoundTransition Start(PinpointRoundDescriptor descriptor, GameState game, GameContext context) =>
        new(new PinpointRound(descriptor, 0, PinpointPhase.Presentation), []);

    /// <summary>
    /// Plays the intents of the round, each aimed at the question it names.
    /// </summary>
    /// <inheritdoc />
    public override RoundTransition Handle(PinpointRound round, GameInput input, GameState game, GameContext context)
    {
        ArgumentNullException.ThrowIfNull(round);
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(context);

        return input switch
        {
            GameMasterRoundInput { RoundIntent: PinpointShowImage show } => ShowImage(round, show),
            GameMasterRoundInput { RoundIntent: PinpointShowClue show } => ShowClue(round, show, game, context),
            GameMasterRoundInput { RoundIntent: PinpointRevealTarget reveal } => RevealTarget(round, reveal, game),
            GameMasterRoundInput { RoundIntent: PinpointNextQuestion next } => NextQuestion(round, next),
            GameMasterRoundInput { RoundIntent: PinpointSkipQuestion skip } => SkipQuestion(round, skip),
            PlayerRoundInput { RoundIntent: PinpointPlaceMarker place } placed => PlaceMarker(round, placed.PlayerId, place, placed.ReceivedAt),
            TimerElapsed timer => CloseAnswers(round, timer),
            _ => RoundTransition.Rejected(round, RejectionReason.IntentUnsupported),
        };
    }

    /// <summary>
    /// Moves the deadline of the markers on by the time spent offline, and schedules a countdown in progress again.
    /// </summary>
    /// <inheritdoc />
    public override RoundTransition ResumeRound(PinpointRound round, GameState game, TimeSpan shift, GameContext context)
    {
        ArgumentNullException.ThrowIfNull(round);

        var resumed = round with { AnswersCloseAt = round.AnswersCloseAt + shift };
        return round.Phase == PinpointPhase.Answering
            ? new(resumed, [new ScheduleTimer(AnswersTimer, resumed.AnswersCloseAt!.Value)])
            : new(resumed, []);
    }

    /// <inheritdoc />
    public override PlayerRoundView ProjectForPlayer(PinpointRound round, GameState game, Player player)
    {
        ArgumentNullException.ThrowIfNull(round);
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(player);
        var marker = round.Markers.GetValueOrDefault(player.Id);
        return new PinpointPlayerView(
            round.QuestionNumber,
            round.Descriptor.Questions.Length,
            PhaseOf(round),
            round.Phase == PinpointPhase.Presentation ? null : game.Media.UrlOf(round.Question.Image),
            CloseTimeOf(round),

            // Whoever is registered before the clue shows takes part.
            round.Phase is PinpointPhase.Presentation or PinpointPhase.Observing || round.Participants.Contains(player.Id),
            SpotOf(marker),
            marker is { Confirmed: true },
            round.Phase == PinpointPhase.Revealed ? AreaOf(round.Question.Target) : null,
            PointsOf(round, player.Id));
    }

    /// <inheritdoc />
    public override DisplayRoundView ProjectForDisplay(PinpointRound round, GameState game)
    {
        ArgumentNullException.ThrowIfNull(round);
        ArgumentNullException.ThrowIfNull(game);
        return new PinpointDisplayView(
            round.QuestionNumber,
            round.Descriptor.Questions.Length,
            PhaseOf(round),

            // Nothing the TV screen does not show yet is sent: anyone may read its snapshots.
            round.Phase == PinpointPhase.Presentation ? null : game.Media.UrlOf(round.Question.Image),
            round.Phase is PinpointPhase.Presentation or PinpointPhase.Observing ? null : round.Question.Text,
            CloseTimeOf(round),
            round.Markers.Values.Count(marker => marker.Confirmed),
            round.Participants.Length,
            round.Phase == PinpointPhase.Revealed ? RevealOf(round, game) : null);
    }

    /// <inheritdoc />
    public override GameMasterRoundView ProjectForGameMaster(PinpointRound round, GameState game)
    {
        ArgumentNullException.ThrowIfNull(round);
        ArgumentNullException.ThrowIfNull(game);
        return new PinpointGameMasterView(
            round.QuestionNumber,
            round.Descriptor.Questions.Length,
            PhaseOf(round),
            round.Question.Text,
            game.Media.UrlOf(round.Question.Image),
            AreaOf(round.Question.Target),
            CloseTimeOf(round),
            [
                .. game.Players
                    .Where(player => round.Participants.Contains(player.Id))
                    .Select(player => (player, marker: round.Markers.GetValueOrDefault(player.Id)))
                    .Select(entry => new PinpointGameMasterMarker(
                        entry.player.Id,
                        entry.player.Nickname,
                        SpotOf(entry.marker),
                        entry.marker is { Confirmed: true },
                        PointsOf(round, entry.player.Id))),
            ]);
    }

    /// <summary>
    /// The question in progress among those of the round.
    /// </summary>
    /// <inheritdoc />
    public override RoundStep? StepOf(PinpointRound round)
    {
        ArgumentNullException.ThrowIfNull(round);
        return new RoundStep(round.QuestionNumber, round.Descriptor.Questions.Length);
    }

    /// <summary>
    /// One step per question.
    /// </summary>
    /// <inheritdoc />
    public override int CountPreviewSteps(PinpointRoundDescriptor descriptor)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        return descriptor.Questions.Length;
    }

    /// <summary>
    /// The question revealed: its image, its clue and its target, without any marker.
    /// </summary>
    /// <inheritdoc />
    public override RoundPreview Preview(PinpointRoundDescriptor descriptor, int stepIndex, DateTimeOffset? excerptStartsAt) =>
        new(new PinpointRound(descriptor, stepIndex, PinpointPhase.Revealed), HasExcerpt: false);

    /// <summary>
    /// The number of the question the image belongs to: the one in progress when it does, or else the first one.
    /// </summary>
    /// <inheritdoc />
    public override int? LocateMedia(PinpointRound round, MediaPath media)
    {
        ArgumentNullException.ThrowIfNull(round);
        if (round.Question.Image == media)
        {
            return round.QuestionNumber;
        }

        var index = round.Descriptor.Questions.Select(question => question.Image).ToList().IndexOf(media);
        return index < 0 ? null : index + 1;
    }

    /// <summary>
    /// Shows the image of the question presented, for the players to look at it before the clue.
    /// </summary>
    private static RoundTransition ShowImage(PinpointRound round, PinpointShowImage show) =>
        RejectionOf(round, show.QuestionNumber, PinpointPhase.Presentation) is { } reason
            ? RoundTransition.Rejected(round, reason)
            : new(round with { Phase = PinpointPhase.Observing }, []);

    /// <summary>
    /// Shows the clue: the players registered now take part, and the countdown starts.
    /// </summary>
    private static RoundTransition ShowClue(PinpointRound round, PinpointShowClue show, GameState game, GameContext context)
    {
        if (RejectionOf(round, show.QuestionNumber, PinpointPhase.Observing) is { } reason)
        {
            return RoundTransition.Rejected(round, reason);
        }

        // Fixed now, so that the last confirmation expected is known: a player who joins later plays the next question.
        var closeAt = context.Now + TimeSpan.FromSeconds(round.Question.AnswerSeconds ?? round.Descriptor.AnswerSeconds);
        var shown = round with
        {
            Phase = PinpointPhase.Answering,
            Participants = [.. game.Players.Select(player => player.Id)],
            AnswersCloseAt = closeAt,
        };
        return new(shown, [new ScheduleTimer(AnswersTimer, closeAt)]);
    }

    /// <summary>
    /// Keeps the last marker of a participant, received before the countdown ends, until they confirm it. Locks the markers
    /// once every participant confirmed theirs: nobody is left to wait for.
    /// </summary>
    private static RoundTransition PlaceMarker(PinpointRound round, PlayerId playerId, PinpointPlaceMarker place, DateTimeOffset receivedAt)
    {
        var rejection = RejectionOf(round, place.QuestionNumber, PinpointPhase.Answering)

            // Received once closed, although the loop has not handled the timer yet: the time of reception decides.
            ?? (receivedAt >= round.AnswersCloseAt ? RejectionReason.AnswerTooLate
                : !round.Participants.Contains(playerId) ? RejectionReason.NotParticipating
                : round.Markers.GetValueOrDefault(playerId) is { Confirmed: true } ? RejectionReason.AlreadyAnswered

                // Written so that « not a number » is rejected too.
                : !(place.X is >= 0 and <= 100 && place.Y is >= 0 and <= 100) ? RejectionReason.MarkerOutsideImage
                : (RejectionReason?)null);
        if (rejection is { } reason)
        {
            return RoundTransition.Rejected(round, reason);
        }

        var placed = round with { Markers = round.Markers.SetItem(playerId, new PinpointMarker(place.X, place.Y, place.Confirmed)) };
        return placed.Markers.Values.Count(marker => marker.Confirmed) == placed.Participants.Length
            ? new(placed with { Phase = PinpointPhase.Locked }, [new CancelTimer(AnswersTimer)])
            : new(placed, []);
    }

    /// <summary>
    /// Locks the markers at the end of the countdown, those not confirmed included. The timer of markers already locked, or
    /// of another question, is obsolete.
    /// </summary>
    private static RoundTransition CloseAnswers(PinpointRound round, TimerElapsed timer) =>
        timer.TimerId != AnswersTimer || round.Phase != PinpointPhase.Answering || timer.DueAt != round.AnswersCloseAt
            ? RoundTransition.Rejected(round, RejectionReason.UnexpectedTimer)
            : new(round with { Phase = PinpointPhase.Locked }, []);

    /// <summary>
    /// Reveals the target and the markers. The points of the question are awarded now, never before, so that no score tells
    /// who is close ahead of time.
    /// </summary>
    private static RoundTransition RevealTarget(PinpointRound round, PinpointRevealTarget reveal, GameState game)
    {
        if (RejectionOf(round, reveal.QuestionNumber, PinpointPhase.Locked) is { } reason)
        {
            return RoundTransition.Rejected(round, reason);
        }

        var results = PinpointScoring.Rank(
            round.Descriptor, round.Question.Target, game.Media.ImageRatios[round.Question.Image], round.Participants, round.Markers);
        return new(round with { Phase = PinpointPhase.Revealed, Results = results }, [])
        {
            Points = results.ToImmutableDictionary(result => result.PlayerId, result => result.Points),
        };
    }

    /// <summary>
    /// Moves on from the revealed question.
    /// </summary>
    private static RoundTransition NextQuestion(PinpointRound round, PinpointNextQuestion next) =>
        RejectionOf(round, next.QuestionNumber, PinpointPhase.Revealed) is { } reason
            ? RoundTransition.Rejected(round, reason)
            : MoveOn(round, []);

    /// <summary>
    /// Gives up the question in progress before its reveal: its markers are ignored, and its countdown stops if it runs.
    /// </summary>
    private static RoundTransition SkipQuestion(PinpointRound round, PinpointSkipQuestion skip)
    {
        RejectionReason? rejection =
            skip.QuestionNumber != round.QuestionNumber ? RejectionReason.QuestionMismatch
            : round.Phase == PinpointPhase.Revealed ? RejectionReason.PhaseMismatch
            : null;
        return rejection is { } reason
            ? RoundTransition.Rejected(round, reason)
            : MoveOn(round, round.Phase == PinpointPhase.Answering ? [new CancelTimer(AnswersTimer)] : []);
    }

    /// <summary>
    /// Presents the question that follows the one in progress, or ends the round after its last one, the round then staying
    /// on it.
    /// </summary>
    private static RoundTransition MoveOn(PinpointRound round, ImmutableArray<Effect> effects) =>
        round.QuestionNumber == round.Descriptor.Questions.Length
            ? new(round, effects) { IsFinished = true }
            : new(new PinpointRound(round.Descriptor, round.QuestionIndex + 1, PinpointPhase.Presentation), effects);

    /// <summary>
    /// Why an intent aimed at a question in a phase is obsolete, or <see langword="null"/> when it is not.
    /// </summary>
    private static RejectionReason? RejectionOf(PinpointRound round, int questionNumber, PinpointPhase phase) =>
        questionNumber != round.QuestionNumber ? RejectionReason.QuestionMismatch
        : round.Phase != phase ? RejectionReason.PhaseMismatch
        : null;

    private static PinpointDisplayReveal RevealOf(PinpointRound round, GameState game)
    {
        // Players are never removed: every participant is still registered, under their current nickname.
        string NicknameOf(PlayerId id) => game.Players.First(player => player.Id == id).Nickname;

        return new PinpointDisplayReveal(
            AreaOf(round.Question.Target),
            [.. round.Results.Select(result => new PinpointRevealedMarker(result.Rank, NicknameOf(result.PlayerId), SpotOf(round.Markers[result.PlayerId])!, result.Points))],
            [.. round.Participants.Where(player => !round.Markers.ContainsKey(player)).Select(NicknameOf)]);
    }

    /// <summary>
    /// What a participant earned with the question in progress, once revealed: nothing to one who did not take part.
    /// </summary>
    private static int? PointsOf(PinpointRound round, PlayerId playerId) =>
        round.Phase == PinpointPhase.Revealed && round.Participants.Contains(playerId)
            ? round.Results.FirstOrDefault(result => result.PlayerId == playerId)?.Points ?? 0
            : null;

    private static PinpointSpot? SpotOf(PinpointMarker? marker) => marker is null ? null : new(marker.X, marker.Y);

    private static PinpointArea AreaOf(PinpointTarget target) => new(target.X, target.Y, target.Radius);

    /// <summary>
    /// When the markers lock, while their countdown runs: the screens count down to it.
    /// </summary>
    private static long? CloseTimeOf(PinpointRound round) =>
        round.Phase == PinpointPhase.Answering ? round.AnswersCloseAt?.ToUnixTimeMilliseconds() : null;

    private static PinpointQuestionPhase PhaseOf(PinpointRound round) => round.Phase switch
    {
        PinpointPhase.Presentation => PinpointQuestionPhase.Presentation,
        PinpointPhase.Observing => PinpointQuestionPhase.Observing,
        PinpointPhase.Answering => PinpointQuestionPhase.Answering,
        PinpointPhase.Locked => PinpointQuestionPhase.Locked,
        PinpointPhase.Revealed => PinpointQuestionPhase.Revealed,
        _ => throw new InvalidOperationException($"Phase {round.Phase} has no projection."),
    };
}
