using System.Collections.Immutable;
using System.Text.Json.Serialization;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;

namespace PartyGame.Engine.Modes.Quiz;

/// <summary>
/// State of a quiz round: the question in progress, its phase, the order its choices are shown in, and its answers.
/// </summary>
/// <param name="Descriptor">The activity of the pack the round plays, for its questions.</param>
/// <param name="QuestionIndex">Position of the question in progress in <paramref name="Descriptor"/>, from 0.</param>
/// <param name="Phase">Phase of the question in progress.</param>
/// <param name="ChoiceOrder">
/// The position in the descriptor of each choice of the question in progress, in the order shown: the first one is
/// choice A. Drawn when the question is presented, so that every screen shows the same order.
/// </param>
public sealed record QuizRound(QuizRoundDescriptor Descriptor, int QuestionIndex, QuizPhase Phase, ImmutableArray<int> ChoiceOrder)
    : RoundState
{
    /// <summary>
    /// The question in progress.
    /// </summary>
    [JsonIgnore] // read from the descriptor, which is persisted
    public QuizQuestion Question => Descriptor.Questions[QuestionIndex];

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
    /// Whether the TV screen shows the text of the question in progress, and its image: the game master shows it once they
    /// have read it out.
    /// </summary>
    public bool QuestionShown { get; init; }

    /// <summary>
    /// How many choices of the question in progress the TV screen shows, the first ones in the order shown: the game
    /// master shows them one by one after the question, and the players may choose them as they show.
    /// </summary>
    public int ShownChoiceCount { get; init; }

    /// <summary>
    /// When the answers of the question in progress close, set when their countdown starts, with the last choice shown, or
    /// <see langword="null"/> before, and when everybody answered before it. Kept once they are locked, even early once
    /// everybody answered, for the speed bonus.
    /// </summary>
    public DateTimeOffset? AnswersCloseAt { get; init; }

    /// <summary>
    /// The players taking part in the question in progress: those registered when its answers opened, with its first
    /// choice shown, connected or not, in order of arrival. Empty before. A player who joins later plays from the next
    /// question.
    /// </summary>
    public ImmutableArray<PlayerId> Participants { get; init; } = [];

    /// <summary>
    /// The answer of each participant who answered the question in progress: their first one only.
    /// </summary>
    public ImmutableDictionary<PlayerId, QuizAnswer> Answers { get; init; } = ImmutableDictionary<PlayerId, QuizAnswer>.Empty;

    /// <summary>
    /// The points each participant earned with the question in progress, 0 included, set when its answer is revealed and
    /// added to the scores at that moment. Empty before: no score moves before the reveal.
    /// </summary>
    public ImmutableDictionary<PlayerId, int> Points { get; init; } = ImmutableDictionary<PlayerId, int>.Empty;

    /// <summary>
    /// The positions in <see cref="Descriptor"/> of the questions the game master skipped before their reveal, in order,
    /// kept for the history of the round: they score nothing.
    /// </summary>
    public ImmutableArray<int> SkippedQuestions { get; init; } = [];
}
