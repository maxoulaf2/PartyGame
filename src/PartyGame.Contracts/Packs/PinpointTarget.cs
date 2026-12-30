using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PartyGame.Contracts.Packs;

/// <summary>
/// The place to find on the image of a <see cref="PinpointQuestion"/>.
/// </summary>
[Description("Endroit à trouver sur l'image. La page tools/pointage.html le relève d'un clic.")]
public sealed record PinpointTarget
{
    /// <summary>
    /// The highest radius, in percent of the longest side of the image.
    /// </summary>
    public const double MaxRadius = 50;

    /// <summary>
    /// Its horizontal position, in percent of the width of the image, from its left edge.
    /// </summary>
    [Range(0d, 100d)]
    [Description("Position horizontale, en pourcentage de la largeur de l'image, de 0 (bord gauche) à 100 (bord droit), décimales permises.")]
    public required double X { get; init; }

    /// <summary>
    /// Its vertical position, in percent of the height of the image, from its top edge.
    /// </summary>
    [Range(0d, 100d)]
    [Description("Position verticale, en pourcentage de la hauteur de l'image, de 0 (bord haut) à 100 (bord bas), décimales permises.")]
    public required double Y { get; init; }

    /// <summary>
    /// The radius of the circle around it where a marker counts as right on it, in percent of the longest side of the image.
    /// </summary>
    [Range(0d, MaxRadius)]
    [Description("Rayon de tolérance, en pourcentage du plus grand côté de l'image, de 0 à 50 : un repère dans ce cercle compte comme posé sur la cible. 0 si absent.")]
    public double Radius { get; init; }
}
