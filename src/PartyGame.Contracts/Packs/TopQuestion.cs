using System.Collections.Immutable;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PartyGame.Contracts.Packs;

/// <summary>
/// A question of a top round, with its answers ranked.
/// </summary>
[Description("Question d'une manche de tops, avec ses réponses classées.")]
public sealed record TopQuestion : IIllustratedQuestion
{
    /// <summary>
    /// The text of the question, or the theme of the top, shown on the TV screen as the buzzer opens.
    /// </summary>
    [StringLength(200, MinimumLength = 1)]
    [Description("Texte de la question ou thème du top, affiché sur l'écran TV à l'ouverture du buzzer.")]
    public required string Text { get; init; }

    /// <summary>
    /// The answers, from the first to the last of the ranking. The top mode checks each is 1 to
    /// <see cref="TopRoundDescriptor.MaxAnswerLength"/> characters long, and that none repeats another.
    /// </summary>
    [Length(2, 10)]
    [Description("Réponses, de la n° 1 à la dernière du classement : de 2 à 10, chacune de 1 à 60 caractères et sans doublon (casse, accents et article initial ignorés).")]
    public required ImmutableArray<string> Answers { get; init; }

    /// <summary>
    /// An optional image, shown on the TV screen with the question.
    /// </summary>
    [Description("Image facultative, affichée sur l'écran TV avec la question : chemin d'un fichier .jpg, .jpeg, .png, .webp ou .gif du pack.")]
    public MediaPath? Image { get; init; }

    /// <summary>
    /// Several images instead of <see cref="Image"/>, shown on the TV screen one at a time: the first one with the
    /// question, then the one the game master chooses.
    /// </summary>
    [Length(0, IIllustratedQuestion.MaxImages)]
    [Description("Plusieurs images à la place de « image », 10 au plus, affichées une à la fois sur l'écran TV : la première avec la question, puis celle que choisit le game master. Chemins de fichiers .jpg, .jpeg, .png, .webp ou .gif du pack.")]
    public ImmutableArray<MediaPath> Images { get; init; } = [];
}
