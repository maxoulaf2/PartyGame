namespace PartyGame.Content;

/// <summary>
/// The kind of file a media path of a descriptor references, which sets the extensions it accepts.
/// </summary>
internal enum MediaKind
{
    /// <summary>An image, animated or not: a property without any media attribute.</summary>
    Image,

    /// <summary>An image whose proportions the game needs: a property marked with <see cref="Contracts.Packs.MeasuredImageAttribute"/>.</summary>
    MeasuredImage,

    /// <summary>An MP3 file: a property marked with <see cref="Contracts.Packs.AudioFileAttribute"/>.</summary>
    Audio,

    /// <summary>A video: a property marked with <see cref="Contracts.Packs.VideoFileAttribute"/>.</summary>
    Video,
}
