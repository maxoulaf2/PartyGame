using System.Collections.Immutable;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PartyGame.Contracts.Packs;

/// <summary>
/// A question of a quiz round, with its choices.
/// </summary>
[Description("Question d'une manche de quiz, avec ses propositions.")]
public sealed record QuizQuestion : IIllustratedQuestion
{
    /// <summary>
    /// The text of the question, shown on the TV screen.
    /// </summary>
    [StringLength(200, MinimumLength = 1)]
    [Description("Texte de la question, affiché sur l'écran TV.")]
    public required string Text { get; init; }

    /// <summary>
    /// An optional image, shown on the TV screen only.
    /// </summary>
    [Description("Image facultative, affichée sur l'écran TV seulement : chemin d'un fichier .jpg, .jpeg, .png, .webp ou .gif du pack.")]
    public MediaPath? Image { get; init; }

    /// <summary>
    /// Several images instead of <see cref="Image"/>, shown on the TV screen one at a time: the first one with the
    /// question, then the one the game master chooses.
    /// </summary>
    [Length(0, IIllustratedQuestion.MaxImages)]
    [Description("Plusieurs images à la place de « image », 10 au plus, affichées une à la fois sur l'écran TV : la première avec la question, puis celle que choisit le game master. Chemins de fichiers .jpg, .jpeg, .png, .webp ou .gif du pack.")]
    public ImmutableArray<MediaPath> Images { get; init; } = [];

    /// <summary>
    /// The time to answer this question, in seconds, or <see langword="null"/> to use the one of the round.
    /// </summary>
    [Range(QuizRoundDescriptor.MinAnswerSeconds, QuizRoundDescriptor.MaxAnswerSeconds)]
    [Description("Durée de réponse de cette question, en secondes, de 5 à 120. Remplace celle de la manche. Si absente, celle de la manche s'applique.")]
    public int? AnswerSeconds { get; init; }

    /// <summary>
    /// The choices, in the order of the descriptor unless the round shuffles them. Exactly one is correct.
    /// </summary>
    [Length(2, 4)]
    [Description("Propositions, de 2 à 4, dont une seule est la bonne réponse. Elles sont présentées dans cet ordre, sauf si la manche les mélange.")]
    public required ImmutableArray<QuizChoice> Choices { get; init; }
}
