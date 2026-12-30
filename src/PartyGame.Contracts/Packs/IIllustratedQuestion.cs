using System.Collections.Immutable;

namespace PartyGame.Contracts.Packs;

/// <summary>
/// A question of a pack illustrated on the TV screen by one image, or by several the game master shows one at a time. The
/// loading of the pack refuses a question that gives both.
/// </summary>
public interface IIllustratedQuestion
{
    /// <summary>
    /// The highest number of images of a question.
    /// </summary>
    const int MaxImages = 10;

    /// <summary>
    /// Its only image, or <see langword="null"/>.
    /// </summary>
    MediaPath? Image { get; }

    /// <summary>
    /// Its images, in the order the game master shows them, or empty.
    /// </summary>
    ImmutableArray<MediaPath> Images { get; }
}
