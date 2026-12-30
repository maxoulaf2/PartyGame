using System.Collections.Immutable;
using System.Text.Json.Serialization;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;

namespace PartyGame.Engine.Packs;

/// <summary>
/// The <c>global.json</c> file of the pack directory, as the server last loaded and checked it with the packs.
/// </summary>
/// <param name="Descriptor">The settings of a valid file, or <see langword="null"/> when it is absent or has problems.</param>
/// <param name="Problems">Every problem found in the file: none when it is valid or absent.</param>
public sealed record GlobalSettings(GlobalDescriptor? Descriptor, ImmutableArray<PackProblem> Problems)
{
    /// <summary>
    /// No <c>global.json</c>: the title and the sounds of the build.
    /// </summary>
    public static GlobalSettings None { get; } = new(Descriptor: null, []);

    /// <summary>
    /// The media files of a valid file, relative to the pack directory, each path once. Empty otherwise.
    /// </summary>
    public ImmutableArray<MediaPath> Media { get; init; } = [];

    /// <summary>
    /// The slides shown before the lobby: none when the file is absent, has problems, or defines none.
    /// </summary>
    [JsonIgnore] // read from the descriptor, which is persisted
    public ImmutableArray<Slide> Intro => Descriptor?.Intro ?? [];
}
