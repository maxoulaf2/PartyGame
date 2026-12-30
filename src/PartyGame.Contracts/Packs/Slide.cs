using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PartyGame.Contracts.Packs;

/// <summary>
/// A slide shown full screen on the TV screen before a round is announced, such as a visual joke, or before the lobby, as
/// an introduction: an image or a video, a text, or both. The game master moves from one slide to the next.
/// </summary>
/// <remarks>
/// The loading of the pack refuses a slide with nothing to show, and one with both an image and a video.
/// </remarks>
[Description("Slide affichée en plein écran sur la TV avant l'annonce d'une manche, comme une blague visuelle, ou avant le lobby, en introduction : une image ou une vidéo, un texte, ou les deux. Au moins l'un des trois, et jamais une image et une vidéo ensemble.")]
public sealed record Slide
{
    /// <summary>
    /// The longest text of a slide.
    /// </summary>
    public const int MaxTextLength = 200;

    /// <summary>
    /// An image, animated or not, shown full screen.
    /// </summary>
    [Description("Image facultative, animée ou non, affichée en plein écran : chemin d'un fichier .jpg, .jpeg, .png, .webp ou .gif du pack.")]
    public MediaPath? Image { get; init; }

    /// <summary>
    /// A video shown full screen, played once with its sound, then held on its last image.
    /// </summary>
    [VideoFile]
    [Description("Vidéo facultative, affichée en plein écran, jouée une fois avec son son puis figée sur sa dernière image : chemin d'un fichier .mp4 (H.264 et AAC conseillés, 1080p au plus) ou .webm du pack.")]
    public MediaPath? Video { get; init; }

    /// <summary>
    /// A text, shown large alone, or as a caption over the image or the video.
    /// </summary>
    [StringLength(MaxTextLength, MinimumLength = 1)]
    [Description("Texte facultatif, de 1 à 200 caractères, retours à la ligne permis : affiché en grand seul, ou en bandeau sur l'image ou la vidéo.")]
    public string? Text { get; init; }
}
