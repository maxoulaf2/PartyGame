using System.Collections.Immutable;
using System.Globalization;
using PartyGame.Contracts;
using PartyGame.Contracts.Buzzer;
using PartyGame.Contracts.Packs;
using PartyGame.Contracts.Top;
using PartyGame.Engine.Effects;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.Modes.Common;
using PartyGame.Engine.Modes.OpenQuestion;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Modes.Top;

/// <summary>
/// Plays the top rounds of the packs: the game master asks each question, which opens the buzzer, the first player who
/// pressed gives an answer out loud, and the game master reveals the answer of the ranking it matches, or blocks the player
/// for a while, until every answer is found or the game master reveals the rest.
/// </summary>
public sealed class TopMode : GameMode<TopRoundDescriptor, TopRound>
{
    /// <summary>
    /// What the answer at <paramref name="rank"/> earns among <paramref name="count"/> answers: the points of the round, plus
    /// its bonus in proportion of the answers ranked below, rounded: the first answer has the whole bonus, the last none.
    /// </summary>
    /// <param name="round">The activity of the pack, for its points and bonus.</param>
    /// <param name="rank">The rank of the answer, from 1.</param>
    /// <param name="count">How many answers the question has, at least 2.</param>
    public static int PointsOf(TopRoundDescriptor round, int rank, int count)
    {
        ArgumentNullException.ThrowIfNull(round);
        return round.Points + (int)Math.Round((double)round.RankBonus * (count - rank) / (count - 1), MidpointRounding.AwayFromZero);
    }

    /// <summary>
    /// Checks that each answer is 1 to <see cref="TopRoundDescriptor.MaxAnswerLength"/> characters long, and that none
    /// repeats another of its question once normalized as the answers of an open question are.
    /// </summary>
    /// <inheritdoc />
    public override ImmutableArray<PackProblem> Validate(TopRoundDescriptor descriptor, string path)
    {
        ArgumentNullException.ThrowIfNull(descriptor);

        var problems = ImmutableArray.CreateBuilder<PackProblem>();
        for (var questionIndex = 0; questionIndex < descriptor.Questions.Length; questionIndex++)
        {
            var answers = descriptor.Questions[questionIndex].Answers;
            var normalized = new HashSet<string>(StringComparer.Ordinal);
            for (var answerIndex = 0; answerIndex < answers.Length; answerIndex++)
            {
                var answer = answers[answerIndex];
                var answerPath = string.Create(CultureInfo.InvariantCulture, $"{path}.questions[{questionIndex}].answers[{answerIndex}]");
                if (answer.Length is 0 or > TopRoundDescriptor.MaxAnswerLength)
                {
                    problems.Add(Problem(PackProblemCode.TopAnswerLengthOutOfRange, answerPath, "max", TopRoundDescriptor.MaxAnswerLength.ToString(CultureInfo.InvariantCulture)));
                }
                else if (!normalized.Add(OpenAnswers.Normalize(answer)))
                {
                    problems.Add(Problem(PackProblemCode.TopAnswerDuplicated, answerPath, "answer", answer));
                }
            }
        }

        return problems.ToImmutable();
    }

    /// <summary>
    /// Announces the first question of the round, its buzzer closed.
    /// </summary>
    /// <inheritdoc />
    public override RoundTransition Start(TopRoundDescriptor descriptor, GameState game, GameContext context) =>
        new(new TopRound(descriptor, 0), []);

    /// <summary>
    /// Plays the intents of the round, each aimed at the question it names, and the end of the arbitration window.
    /// </summary>
    /// <inheritdoc />
    public override RoundTransition Handle(TopRound round, GameInput input, GameState game, GameContext context)
    {
        ArgumentNullException.ThrowIfNull(round);
        ArgumentNullException.ThrowIfNull(context);

        return input switch
        {
            GameMasterRoundInput { RoundIntent: TopAskQuestion ask } => AskQuestion(round, ask, context),
            GameMasterRoundInput { RoundIntent: TopJudge judge } => Judge(round, judge, game, context),
            GameMasterRoundInput { RoundIntent: TopRevealAnswers reveal } => RevealAnswers(round, reveal),
            GameMasterRoundInput { RoundIntent: TopNextQuestion next } => NextQuestion(round, next),
            GameMasterRoundInput { RoundIntent: TopSkipQuestion skip } => SkipQuestion(round, skip),
            GameMasterRoundInput { RoundIntent: TopShowImage show } => ShowImage(round, show),
            PlayerRoundInput { RoundIntent: TopBuzz buzz } buzzed => Buzz(round, buzzed.PlayerId, buzz, buzzed.ReceivedAt, game, context),
            TimerElapsed timer => Apply(round, round.Buzzer.Arbitrate(timer)),
            _ => RoundTransition.Rejected(round, RejectionReason.IntentUnsupported),
        };
    }

    /// <summary>
    /// Moves the times of the buzzer on by the time spent offline, as the buzzer questions do. The penalties keep their end:
    /// a few seconds need no suspending.
    /// </summary>
    /// <inheritdoc />
    public override RoundTransition ResumeRound(TopRound round, GameState game, TimeSpan shift, GameContext context)
    {
        ArgumentNullException.ThrowIfNull(round);
        return Apply(round, round.Buzzer.Resume(shift));
    }

    /// <inheritdoc />
    public override PlayerRoundView ProjectForPlayer(TopRound round, GameState game, Player player)
    {
        ArgumentNullException.ThrowIfNull(round);
        ArgumentNullException.ThrowIfNull(player);

        var buzzer = round.Buzzer;
        var state =
            round.Phase is TopPhase.Ready or TopPhase.Revealed ? BuzzerButtonState.Closed
            : buzzer.Winner == player.Id ? BuzzerButtonState.Won
            : buzzer.Queue.Contains(player.Id) ? BuzzerButtonState.Queued
            : buzzer.Winner is not null ? BuzzerButtonState.Lost

            // Whether this player buzzed, never whether the others did: the arbitration is not over.
            : buzzer.Presses.Any(press => press.PlayerId == player.Id) ? BuzzerButtonState.Buzzed
            : BuzzerButtonState.Open;
        return new TopPlayerView(
            round.QuestionNumber,
            round.Descriptor.Questions.Length,
            buzzer.Opening,
            state,
            WinnerOf(round, game),
            buzzer.QueueRankOf(player.Id),
            round.PenaltyOf(player.Id, player.TeamId)?.ToUnixTimeMilliseconds());
    }

    /// <inheritdoc />
    public override DisplayRoundView ProjectForDisplay(TopRound round, GameState game)
    {
        ArgumentNullException.ThrowIfNull(round);
        ArgumentNullException.ThrowIfNull(game);

        // Nothing the TV screen does not show yet is sent: anyone may read its snapshots.
        var asked = round.Phase != TopPhase.Ready;
        return new TopDisplayView(
            round.QuestionNumber,
            round.Descriptor.Questions.Length,
            PhaseOf(round),
            asked ? round.Question.Text : null,
            asked ? Illustrations.UrlOf(round.Question, round.ImageIndex, game.Media) : null,
            round.ImageFullScreen,
            AnswersOf(round, game, secret: false),
            WinnerOf(round, game),
            QueueOf(round, game));
    }

    /// <inheritdoc />
    public override GameMasterRoundView ProjectForGameMaster(TopRound round, GameState game)
    {
        ArgumentNullException.ThrowIfNull(round);
        return new TopGameMasterView(
            round.QuestionNumber,
            round.Descriptor.Questions.Length,
            PhaseOf(round),
            round.Buzzer.Opening,
            round.Question.Text,
            AnswersOf(round, game, secret: true),
            WinnerOf(round, game),
            QueueOf(round, game),
            Illustrations.Project(round.Question, round.ImageIndex, ImageShown(round), round.ImageFullScreen, game.Media));
    }

    /// <summary>
    /// The question in progress among those of the round.
    /// </summary>
    /// <inheritdoc />
    public override RoundStep? StepOf(TopRound round)
    {
        ArgumentNullException.ThrowIfNull(round);
        return new RoundStep(round.QuestionNumber, round.Descriptor.Questions.Length);
    }

    /// <summary>
    /// One step per image of each question, or a single one without image.
    /// </summary>
    /// <inheritdoc />
    public override int CountPreviewSteps(TopRoundDescriptor descriptor)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        return Illustrations.PreviewSteps(descriptor.Questions, hiddenOnceRevealed: false).Length;
    }

    /// <summary>
    /// The question with its whole ranking revealed, found by nobody.
    /// </summary>
    /// <inheritdoc />
    public override RoundPreview Preview(TopRoundDescriptor descriptor, int stepIndex, DateTimeOffset? excerptStartsAt)
    {
        ArgumentNullException.ThrowIfNull(descriptor);
        var step = Illustrations.PreviewSteps(descriptor.Questions, hiddenOnceRevealed: false)[stepIndex];
        return new(new TopRound(descriptor, step.QuestionIndex) { ImageIndex = step.ImageIndex, RevealedRest = true }, HasExcerpt: false);
    }

    /// <summary>
    /// The number of the question the image illustrates.
    /// </summary>
    /// <inheritdoc />
    public override int? LocateMedia(TopRound round, MediaPath media)
    {
        ArgumentNullException.ThrowIfNull(round);
        return Illustrations.Locate(round.Descriptor.Questions, round.QuestionIndex, media);
    }

    /// <summary>
    /// Asks the question announced: it shows on the TV screen, and its buzzer opens to every player.
    /// </summary>
    private static RoundTransition AskQuestion(TopRound round, TopAskQuestion ask, GameContext context)
    {
        RejectionReason? rejection =
            ask.QuestionNumber != round.QuestionNumber ? RejectionReason.QuestionMismatch
            : round.Phase != TopPhase.Ready ? RejectionReason.PhaseMismatch
            : null;
        return rejection is { } reason
            ? RoundTransition.Rejected(round, reason)
            : new(round with { Buzzer = round.Buzzer.Open(context.Now) }, []);
    }

    /// <summary>
    /// Judges the answer of the player who has the hand. One of the ranking is revealed and wins its points, awarded now; a
    /// wrong one blocks the player, with their team, for the penalty of the round. The next player of the queue then has the hand; once it
    /// is empty, the buzzer opens anew to everybody else. It closes once every answer is found.
    /// </summary>
    private static RoundTransition Judge(TopRound round, TopJudge judge, GameState game, GameContext context)
    {
        RejectionReason? rejection =
            judge.QuestionNumber != round.QuestionNumber ? RejectionReason.QuestionMismatch
            : round.Phase != TopPhase.Answering ? RejectionReason.PhaseMismatch

            // Judged already, the buzzer reopened and somebody else has the hand: this judgment is not about them.
            : judge.Opening != round.Buzzer.Opening ? RejectionReason.BuzzerOpeningMismatch
            : judge.Rank is { } unknown && (unknown < 1 || unknown > round.Question.Answers.Length) ? RejectionReason.ChoiceUnknown
            : judge.Rank is { } found && round.IsRevealed(found) ? RejectionReason.ElementAlreadyFound
            : null;
        if (rejection is { } reason)
        {
            return RoundTransition.Rejected(round, reason);
        }

        var winner = round.Buzzer.Winner!.Value;
        if (judge.Rank is not { } rank)
        {
            // The teammates of the player leave the queue: the penalty is theirs as well.
            var until = context.Now.AddSeconds(round.Descriptor.PenaltySeconds);
            var team = game.TeamOf(winner);
            var waiting = round.Buzzer with { Queue = [.. round.Buzzer.Queue.Where(player => team is null || game.TeamOf(player) != team)] };
            return new(
                round with
                {
                    Buzzer = waiting.PassHand(game.IsConnected) ?? round.Buzzer.Reopen(context.Now),
                    BlockedUntil = team is null ? round.BlockedUntil.SetItem(winner, until) : round.BlockedUntil,
                    TeamsBlockedUntil = team is { } blocked ? round.TeamsBlockedUntil.SetItem(blocked, until) : round.TeamsBlockedUntil,
                },
                []);
        }

        // The room sees the answer show in the ranking: the image no longer hides it.
        var judged = round with { FoundBy = round.FoundBy.Add(rank, winner), ImageFullScreen = false };
        var points = PointsOf(round.Descriptor, rank, round.Question.Answers.Length);
        var buzzer = judged.Phase == TopPhase.Revealed ? round.Buzzer.Close() : round.Buzzer.PassHand(game.IsConnected) ?? round.Buzzer.Reopen(context.Now);
        return new(judged with { Buzzer = buzzer }, [])
        {
            Points = ImmutableDictionary<PlayerId, int>.Empty.Add(winner, points),
        };
    }

    /// <summary>
    /// Shows another image of the question on the TV screen, which already shows one, or changes whether it fills the
    /// screen: nothing else changes.
    /// </summary>
    private static RoundTransition ShowImage(TopRound round, TopShowImage show)
    {
        var rejection = show.QuestionNumber != round.QuestionNumber
            ? RejectionReason.QuestionMismatch
            : Illustrations.RejectionOf(round.Question, round.ImageIndex, ImageShown(round), round.ImageFullScreen, show.ImageNumber, show.FullScreen);
        return rejection is { } reason
            ? RoundTransition.Rejected(round, reason)
            : new(round with { ImageIndex = show.ImageNumber - 1, ImageFullScreen = show.FullScreen }, []);
    }

    /// <summary>
    /// Whether the TV screen shows the image of the question in progress.
    /// </summary>
    private static bool ImageShown(TopRound round) => round.Phase != TopPhase.Ready;

    /// <summary>
    /// Reveals the answers nobody found, without points, whoever has the hand: the buzzer closes, and an arbitration window
    /// in progress is abandoned.
    /// </summary>
    private static RoundTransition RevealAnswers(TopRound round, TopRevealAnswers reveal)
    {
        RejectionReason? rejection =
            reveal.QuestionNumber != round.QuestionNumber ? RejectionReason.QuestionMismatch
            : round.Phase is TopPhase.Ready or TopPhase.Revealed ? RejectionReason.PhaseMismatch
            : null;
        if (rejection is { } reason)
        {
            return RoundTransition.Rejected(round, reason);
        }

        return new(round with { Buzzer = round.Buzzer.Close(), RevealedRest = true, ImageFullScreen = false }, CancelArbitration(round));
    }

    /// <summary>
    /// Moves on from the revealed question: announces the next one, its buzzer closed, or ends the round after the last one,
    /// the round then staying on it.
    /// </summary>
    private static RoundTransition NextQuestion(TopRound round, TopNextQuestion next)
    {
        RejectionReason? rejection =
            next.QuestionNumber != round.QuestionNumber ? RejectionReason.QuestionMismatch
            : round.Phase != TopPhase.Revealed ? RejectionReason.PhaseMismatch
            : null;
        return rejection is { } reason ? RoundTransition.Rejected(round, reason) : MoveOn(round, []);
    }

    /// <summary>
    /// Moves on from a question before its reveal: the points won stay, and an arbitration window in progress is abandoned.
    /// </summary>
    private static RoundTransition SkipQuestion(TopRound round, TopSkipQuestion skip)
    {
        RejectionReason? rejection =
            skip.QuestionNumber != round.QuestionNumber ? RejectionReason.QuestionMismatch
            : round.Phase == TopPhase.Revealed ? RejectionReason.PhaseMismatch
            : null;
        return rejection is { } reason ? RoundTransition.Rejected(round, reason) : MoveOn(round, CancelArbitration(round));
    }

    private static RoundTransition MoveOn(TopRound round, ImmutableArray<Effect> effects) =>
        round.QuestionIndex == round.Descriptor.Questions.Length - 1
            ? new(round, effects) { IsFinished = true }
            : new(new TopRound(round.Descriptor, round.QuestionIndex + 1), effects);

    private static ImmutableArray<Effect> CancelArbitration(TopRound round) =>
        round.Phase == TopPhase.Arbitrating ? [new CancelTimer(Common.Buzzer.ArbitrationTimer)] : [];

    /// <summary>
    /// Hands a buzz on the question in progress to its buzzer, which judges it, unless the player is still blocked.
    /// </summary>
    private static RoundTransition Buzz(TopRound round, PlayerId player, TopBuzz buzz, DateTimeOffset receivedAt, GameState game, GameContext context) =>
        buzz.QuestionNumber != round.QuestionNumber ? RoundTransition.Rejected(round, RejectionReason.QuestionMismatch)
        : receivedAt < round.PenaltyOf(player, game.TeamOf(player)) ? RoundTransition.Rejected(round, RejectionReason.PlayerBlocked)
        : Apply(round, round.Buzzer.Buzz(player, buzz.Opening, buzz.PressedAt, receivedAt, context));

    /// <summary>
    /// The round with the buzzer a transition produced, or the very same round when the buzzer rejected the input.
    /// </summary>
    private static RoundTransition Apply(TopRound round, BuzzerTransition transition) =>
        transition.Rejection is { } reason
            ? RoundTransition.Rejected(round, reason)
            : new(round with { Buzzer = transition.Buzzer }, transition.Effects);

    /// <summary>
    /// The ranking as a view shows it: the TV screen has the text of the revealed answers only, the console every one.
    /// </summary>
    private static ImmutableArray<TopAnswerView> AnswersOf(TopRound round, GameState game, bool secret)
    {
        var answers = round.Question.Answers;
        return [.. answers.Select((answer, index) =>
        {
            var rank = index + 1;
            var revealed = round.IsRevealed(rank);
            return new TopAnswerView(
                rank,
                revealed || secret ? answer : null,
                PointsOf(round.Descriptor, rank, answers.Length),
                revealed,
                round.FoundBy.TryGetValue(rank, out var player) ? NicknameOf(game, player) : null);
        })];
    }

    /// <summary>
    /// The nickname of the player who has the hand, public once designated.
    /// </summary>
    private static string? WinnerOf(TopRound round, GameState game) =>
        round.Buzzer.Winner is { } winner ? NicknameOf(game, winner) : null;

    /// <summary>
    /// The nicknames of the players who answer in turn after the one who has the hand.
    /// </summary>
    private static ImmutableArray<string> QueueOf(TopRound round, GameState game) =>
        [.. round.Buzzer.Queue.Select(player => NicknameOf(game, player))];

    /// <summary>
    /// Players are never removed: whoever buzzed is still registered, under their current nickname.
    /// </summary>
    private static string NicknameOf(GameState game, PlayerId id) => game.Players.First(player => player.Id == id).Nickname;

    private static TopQuestionPhase PhaseOf(TopRound round) => round.Phase switch
    {
        TopPhase.Ready => TopQuestionPhase.Ready,

        // The arbitration window stays invisible: nobody learns that somebody buzzed before the winner is designated.
        TopPhase.Open or TopPhase.Arbitrating => TopQuestionPhase.Open,
        TopPhase.Answering => TopQuestionPhase.Answering,
        TopPhase.Revealed => TopQuestionPhase.Revealed,
        _ => throw new InvalidOperationException($"Phase {round.Phase} has no projection."),
    };

    private static PackProblem Problem(PackProblemCode code, string path, string name, string value) =>
        new(code, PackDescriptor.FileName, path, ImmutableDictionary<string, string>.Empty.Add(name, value));
}
