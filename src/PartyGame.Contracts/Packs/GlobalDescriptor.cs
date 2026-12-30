using System.Collections.Immutable;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PartyGame.Contracts.Packs;

/// <summary>
/// The optional <c>global.json</c> file at the root of the pack directory, read with <see cref="PackJsonOptions"/>: the
/// settings of the evening, whatever the pack played. Its media paths are relative to the pack directory. It is written by
/// hand and never sent to the clients.
/// </summary>
[Description("Réglages globaux de PartyGame : le fichier facultatif global.json à la racine du dossier des packs, commun à tous les packs.")]
public sealed record GlobalDescriptor
{
    /// <summary>
    /// The only version of the format the server reads.
    /// </summary>
    public const int CurrentFormatVersion = 1;

    /// <summary>
    /// The name of the file, at the root of the pack directory.
    /// </summary>
    public const string FileName = "global.json";

    /// <summary>
    /// The most slides of the introduction.
    /// </summary>
    public const int MaxIntroSlides = 20;

    /// <summary>
    /// The location of the JSON Schema, for the editor only: the server ignores it.
    /// </summary>
    [JsonPropertyName("$schema")]
    [Description("Chemin du schéma JSON, pour l'autocomplétion dans l'éditeur. Ignoré par le serveur.")]
    public string? Schema { get; init; }

    /// <summary>
    /// The version of the format the file is written in.
    /// </summary>
    [Range(CurrentFormatVersion, CurrentFormatVersion)]
    [Description("Version du format du fichier. Seule la version 1 est prise en charge.")]
    public required int FormatVersion { get; init; }

    /// <summary>
    /// The name shown instead of PartyGame on the TV screen, the phones and the console, or <see langword="null"/> to keep it.
    /// </summary>
    [StringLength(40, MinimumLength = 1)]
    [Description("Titre affiché à la place de « PartyGame » sur l'écran TV, les téléphones et la console du game master.")]
    public string? Title { get; init; }

    /// <summary>
    /// The sounds that replace those of the build, unless the pack played defines its own, or <see langword="null"/> to keep
    /// them all. Their paths are relative to the pack directory.
    /// </summary>
    [Description("Sons facultatifs, à la place des sons embarqués, sauf si le pack joué définit les siens : chemins relatifs au dossier des packs.")]
    public PackSounds? Sounds { get; init; }

    /// <summary>
    /// The slides shown full screen on the TV screen from the start of the server, before the lobby, in this order: an
    /// introduction to the game, none by default. Their paths are relative to the pack directory.
    /// </summary>
    [Length(0, MaxIntroSlides)]
    [Description("Slides d'introduction facultatives, de 0 à 20, affichées en plein écran sur la TV dès le démarrage du serveur, avant le lobby, dans cet ordre : le game master passe de l'une à l'autre. Chemins relatifs au dossier des packs. Aucune si absent.")]
    public ImmutableArray<Slide> Intro { get; init; } = [];
}
