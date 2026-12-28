using System.Collections.Immutable;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;

namespace PartyGame.Content;

/// <summary>
/// The <c>global.json</c> file of the pack directory, loaded and checked with the packs.
/// </summary>
/// <param name="Descriptor">The settings, when the file exists and is valid; <see langword="null"/> otherwise.</param>
/// <param name="Problems">Every problem found in the file: none when it is valid or absent.</param>
public sealed record LoadedGlobal(GlobalDescriptor? Descriptor, ImmutableArray<PackProblem> Problems)
{
    /// <summary>
    /// No <c>global.json</c>: the title and the sounds of the build.
    /// </summary>
    public static LoadedGlobal None { get; } = new(Descriptor: null, []);

    /// <summary>
    /// The unexpected error that interrupted the loading, reported as <see cref="PackProblemCode.PackLoadFailed"/>: a bug
    /// to log, never shown to the game master.
    /// </summary>
    public Exception? Failure { get; init; }

    /// <summary>
    /// The media files a valid file references, relative to the pack directory, each path once. Empty otherwise.
    /// </summary>
    public ImmutableArray<MediaPath> Media { get; init; } = [];
}
