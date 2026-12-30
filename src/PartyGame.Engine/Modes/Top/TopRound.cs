using System.Collections.Immutable;
using System.Text.Json.Serialization;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;

namespace PartyGame.Engine.Modes.Top;

/// <summary>
/// State of a top round: the question in progress, its buzzer, the answers found and the players blocked.
/// </summary>
/// <param name="Descriptor">The activity of the pack the round plays, for its questions.</param>
/// <param name="QuestionIndex">Position of the question in progress in <paramref name="Descriptor"/>, from 0.</param>
public sealed record TopRound(TopRoundDescriptor Descriptor, int QuestionIndex) : RoundState
{
    /// <summary>
    /// The question in progress.
    /// </summary>
    [JsonIgnore] // read from the descriptor, which is persisted
    public TopQuestion Question => Descriptor.Questions[QuestionIndex];

    /// <summary>
    /// The number of the question in progress, from 1, as the screens show it and the intents name it.
    /// </summary>
    [JsonIgnore] // read from the index, which is persisted
    public int QuestionNumber => QuestionIndex + 1;

    /// <summary>
    /// The position of the image of the question in progress the TV screen shows with it, from 0: the game master changes
    /// it. Meaningless when the question has none.
    /// </summary>
    public int ImageIndex { get; init; }

    /// <summary>
    /// Whether that image fills the TV screen, over the question: the game master asks for it, and it ends by itself once
    /// the TV screen has something new to show under it.
    /// </summary>
    public bool ImageFullScreen { get; init; }

    /// <summary>
    /// The buzzer of the question in progress: closed until the game master asks it, a fresh one for each question. Its own
    /// blocking stays unused: a wrong answer blocks for a while only (<see cref="BlockedUntil"/>).
    /// </summary>
    public Common.Buzzer Buzzer { get; init; } = new();

    /// <summary>
    /// The answers of the question in progress found so far, by rank from 1, with the player who found each.
    /// </summary>
    public ImmutableDictionary<int, PlayerId> FoundBy { get; init; } = ImmutableDictionary<int, PlayerId>.Empty;

    /// <summary>
    /// Whether the game master revealed the answers of the question in progress that nobody found.
    /// </summary>
    public bool RevealedRest { get; init; }

    /// <summary>
    /// Until when each player who gave a wrong answer to the question in progress may not buzz, in server time. A time past
    /// stays: it blocks nobody anymore.
    /// </summary>
    /// <remarks>
    /// Never moved on by a pause or a restart: a penalty of a few seconds needs no suspending.
    /// </remarks>
    public ImmutableDictionary<PlayerId, DateTimeOffset> BlockedUntil { get; init; } = ImmutableDictionary<PlayerId, DateTimeOffset>.Empty;

    /// <summary>
    /// The same for the teams, blocked as a whole by the wrong answer of one of their players. Absent from a round saved
    /// before it existed.
    /// </summary>
    public ImmutableDictionary<TeamId, DateTimeOffset> TeamsBlockedUntil { get; init; } = ImmutableDictionary<TeamId, DateTimeOffset>.Empty;

    /// <summary>
    /// Until when a player may not buzz, with the team they play in now, or <see langword="null"/> without any penalty.
    /// </summary>
    /// <param name="player">The player.</param>
    /// <param name="team">Their team, or <see langword="null"/> when they play alone.</param>
    public DateTimeOffset? PenaltyOf(PlayerId player, TeamId? team) =>
        team is { } current
            ? TeamsBlockedUntil.TryGetValue(current, out var teamUntil) ? teamUntil : null
            : BlockedUntil.TryGetValue(player, out var until) ? until : null;

    /// <summary>
    /// Whether the answer at <paramref name="rank"/>, from 1, is revealed: found, or shown by the game master.
    /// </summary>
    public bool IsRevealed(int rank) => RevealedRest || FoundBy.ContainsKey(rank);

    /// <summary>
    /// Phase of the question in progress.
    /// </summary>
    [JsonIgnore] // derived from the buzzer and the ranking, which are persisted
    public TopPhase Phase =>
        RevealedRest || FoundBy.Count == Question.Answers.Length ? TopPhase.Revealed
        : Buzzer.Opening == 0 ? TopPhase.Ready
        : Buzzer.Winner is not null ? TopPhase.Answering
        : Buzzer.ArbitrateAt is not null ? TopPhase.Arbitrating
        : TopPhase.Open;
}
