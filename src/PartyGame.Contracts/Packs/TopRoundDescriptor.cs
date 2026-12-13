using System.Collections.Immutable;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PartyGame.Contracts.Packs;

/// <summary>
/// A round of tops: each question has a ranked list of hidden answers, the players buzz to give one out loud, and the game
/// master reveals it when it is in the list, or blocks the player for a while when it is not.
/// </summary>
[Description("Manche de tops : chaque question a une liste classée de réponses cachées. Les joueurs buzzent pour en proposer une à voix haute : le game master la dévoile si elle est dans la liste, sinon le joueur est bloqué quelques secondes.")]
public sealed record TopRoundDescriptor : RoundDescriptor
{
    /// <summary>
    /// The points of any answer found when the round does not set them.
    /// </summary>
    public const int DefaultPoints = 200;

    /// <summary>
    /// The bonus of the first answer when the round does not set it.
    /// </summary>
    public const int DefaultRankBonus = 300;

    /// <summary>
    /// The seconds a player is blocked after a wrong answer when the round does not set them.
    /// </summary>
    public const int DefaultPenaltySeconds = 10;

    /// <summary>
    /// The highest points, or bonus, of an answer.
    /// </summary>
    public const int MaxPoints = 10_000;

    /// <summary>
    /// The longest an answer may be, in characters: the top mode checks each one.
    /// </summary>
    public const int MaxAnswerLength = 60;

    /// <summary>
    /// The points of any answer found, whatever its rank.
    /// </summary>
    [Range(0, MaxPoints)]
    [Description("Points de toute réponse trouvée, quel que soit son rang, de 0 à 10 000. 200 si absent.")]
    public int Points { get; init; } = DefaultPoints;

    /// <summary>
    /// The bonus of the first answer, added to <see cref="Points"/>: it decreases linearly with the rank, down to 0 for the
    /// last answer.
    /// </summary>
    [Range(0, MaxPoints)]
    [Description("Bonus de la réponse n° 1, ajouté aux points : il décroît avec le rang, jusqu'à 0 pour la dernière réponse. De 0 à 10 000, 300 si absent.")]
    public int RankBonus { get; init; } = DefaultRankBonus;

    /// <summary>
    /// The seconds a player may not buzz after a wrong answer.
    /// </summary>
    [Range(0, 60)]
    [Description("Secondes pendant lesquelles un joueur ne peut plus buzzer après une mauvaise réponse, de 0 à 60. 10 si absent.")]
    public int PenaltySeconds { get; init; } = DefaultPenaltySeconds;

    /// <summary>
    /// The questions of the round, asked in this order.
    /// </summary>
    [Length(1, 50)]
    [Description("Questions de la manche, de 1 à 50, posées dans cet ordre.")]
    public required ImmutableArray<TopQuestion> Questions { get; init; }
}
