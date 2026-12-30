using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PartyGame.Contracts.Packs;

/// <summary>
/// A question of a <see cref="PinpointRoundDescriptor"/>: an image, and the place of it the players look for.
/// </summary>
[Description("Question de pointage : une image et l'endroit que les joueurs doivent y trouver.")]
public sealed record PinpointQuestion
{
    /// <summary>
    /// The clue that tells what to look for, shown on the TV screen only.
    /// </summary>
    [StringLength(200, MinimumLength = 1)]
    [Description("Indication : ce qu'il faut trouver sur l'image, de 1 à 200 caractères. Affichée sur la TV seulement.")]
    public required string Text { get; init; }

    /// <summary>
    /// The image, shown on the TV screen and on the phones.
    /// </summary>
    [MeasuredImage]
    [Description("Image du pack, affichée sur la TV et sur les téléphones : .jpg, .jpeg, .png, .webp ou .gif, de préférence de moins de 1 Mo.")]
    public required MediaPath Image { get; init; }

    /// <summary>
    /// The place to find.
    /// </summary>
    [Description("Endroit à trouver sur l'image.")]
    public required PinpointTarget Target { get; init; }

    /// <summary>
    /// The time to answer this question, in seconds, or <see langword="null"/> for the one of the round.
    /// </summary>
    [Range(PinpointRoundDescriptor.MinAnswerSeconds, PinpointRoundDescriptor.MaxAnswerSeconds)]
    [Description("Durée de réponse de cette question, en secondes, de 5 à 120. Remplace celle de la manche.")]
    public int? AnswerSeconds { get; init; }
}
