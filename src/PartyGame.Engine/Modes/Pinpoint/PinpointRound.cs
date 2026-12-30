using System.Collections.Immutable;
using System.Text.Json.Serialization;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;

namespace PartyGame.Engine.Modes.Pinpoint;

/// <summary>
/// State of a pinpoint round: the question in progress, its phase and the markers of the players.
/// </summary>
/// <param name="Descriptor">The activity of the pack the round plays, for its questions.</param>
/// <param name="QuestionIndex">Position of the question in progress in <paramref name="Descriptor"/>, from 0.</param>
/// <param name="Phase">Phase of the question in progress.</param>
public sealed record PinpointRound(PinpointRoundDescriptor Descriptor, int QuestionIndex, PinpointPhase Phase) : RoundState
{
    /// <summary>
    /// The question in progress.
    /// </summary>
    [JsonIgnore] // read from the descriptor, which is persisted
    public PinpointQuestion Question => Descriptor.Questions[QuestionIndex];

    /// <summary>
    /// The number of the question in progress, from 1, as the screens show it and the intents name it.
    /// </summary>
    [JsonIgnore] // read from the index, which is persisted
    public int QuestionNumber => QuestionIndex + 1;

    /// <summary>
    /// When the markers lock, set when the clue shows, or <see langword="null"/> before.
    /// </summary>
    public DateTimeOffset? AnswersCloseAt { get; init; }

    /// <summary>
    /// The players taking part in the question in progress: those registered when its clue showed, connected or not, in
    /// order of arrival. Empty before. A player who joins later plays from the next question.
    /// </summary>
    public ImmutableArray<PlayerId> Participants { get; init; } = [];

    /// <summary>
    /// The last marker received from each participant who put one, confirmed or not.
    /// </summary>
    public ImmutableDictionary<PlayerId, PinpointMarker> Markers { get; init; } = ImmutableDictionary<PlayerId, PinpointMarker>.Empty;

    /// <summary>
    /// The participants who put a marker, the closest first, set when the question is revealed. Empty before.
    /// </summary>
    public ImmutableArray<PinpointResult> Results { get; init; } = [];
}
