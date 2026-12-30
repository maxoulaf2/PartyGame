using System.Collections.Immutable;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PartyGame.Contracts.Packs;

/// <summary>
/// A pinpoint round: each player puts a marker on an image, on their phone, where they think the place told by the game
/// master is. The closest one earns the most.
/// </summary>
[Description("Manche de pointage : chaque joueur pose un repère sur une image, sur son téléphone, à l'endroit décrit par le game master. Le plus proche marque le plus de points.")]
public sealed record PinpointRoundDescriptor : RoundDescriptor
{
    /// <summary>
    /// The time to answer a question when the round does not set one, in seconds.
    /// </summary>
    public const int DefaultAnswerSeconds = 30;

    /// <summary>
    /// The shortest time to answer a question, in seconds.
    /// </summary>
    public const int MinAnswerSeconds = 5;

    /// <summary>
    /// The longest time to answer a question, in seconds.
    /// </summary>
    public const int MaxAnswerSeconds = 120;

    /// <summary>
    /// The points of the closest player when the round does not set them.
    /// </summary>
    public const int DefaultPoints = 1000;

    /// <summary>
    /// The highest points of the closest player.
    /// </summary>
    public const int MaxPoints = 10_000;

    /// <summary>
    /// The falloff when the round does not set it, in percent of the longest side of the image.
    /// </summary>
    public const int DefaultFalloff = 25;

    /// <summary>
    /// The time to answer each question of the round, in seconds, unless the question sets its own.
    /// </summary>
    [Range(MinAnswerSeconds, MaxAnswerSeconds)]
    [Description("Durée de réponse par défaut des questions, en secondes, de 5 à 120. 30 si absente.")]
    public int AnswerSeconds { get; init; } = DefaultAnswerSeconds;

    /// <summary>
    /// The points of the closest player.
    /// </summary>
    [Range(0, MaxPoints)]
    [Description("Points du joueur le plus proche de la cible, de 0 à 10 000. 1 000 si absent.")]
    public int Points { get; init; } = DefaultPoints;

    /// <summary>
    /// How much farther than the closest player a marker earns nothing anymore, in percent of the longest side of the
    /// image: the points decrease steadily until there.
    /// </summary>
    [Range(1, 100)]
    [Description("Portée : écart avec le joueur le plus proche à partir duquel on ne marque plus rien, en pourcentage du plus grand côté de l'image, de 1 à 100. Les points baissent régulièrement jusque-là. 25 si absente.")]
    public int Falloff { get; init; } = DefaultFalloff;

    /// <summary>
    /// The questions of the round, asked in this order.
    /// </summary>
    [Length(1, 50)]
    [Description("Questions de la manche, de 1 à 50, posées dans cet ordre.")]
    public required ImmutableArray<PinpointQuestion> Questions { get; init; }
}
