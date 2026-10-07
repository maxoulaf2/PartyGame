using System.ComponentModel;

namespace PartyGame.Contracts.Packs;

/// <summary>
/// The sounds of a pack the TV screen plays instead of the ones of the build: the music of the lobby, and the jingles of
/// the key moments of the game. Each one is optional: a sound the pack leaves out is the one of the build.
/// </summary>
[Description("Sons du pack, joués par l'écran TV à la place des sons embarqués. Chacun est facultatif : un son absent est remplacé par celui embarqué.")]
public sealed record PackSounds
{
    /// <summary>
    /// The music of the lobby, played in a loop until the game starts.
    /// </summary>
    [AudioFile]
    [Description("Musique d'attente du lobby, jouée en boucle : chemin d'un fichier .mp3 du pack.")]
    public MediaPath? Lobby { get; init; }

    /// <summary>
    /// The jingle of the introduction of each round.
    /// </summary>
    [AudioFile]
    [Description("Jingle de l'introduction de chaque manche : chemin d'un fichier .mp3 du pack.")]
    public MediaPath? RoundIntro { get; init; }

    /// <summary>
    /// The jingle of the reveal of each answer.
    /// </summary>
    [AudioFile]
    [Description("Jingle de la révélation de chaque réponse : chemin d'un fichier .mp3 du pack.")]
    public MediaPath? Reveal { get; init; }

    /// <summary>
    /// The jingle of the final podium.
    /// </summary>
    [AudioFile]
    [Description("Jingle du podium final : chemin d'un fichier .mp3 du pack.")]
    public MediaPath? Podium { get; init; }
}
