using System.ComponentModel;

namespace PartyGame.Contracts.Packs;

/// <summary>
/// The sounds of a pack the TV screen plays instead of the ones of the build: the music of the lobby, the jingles of
/// the key moments of the game and the sounds of the play. Each one is optional: a sound the pack leaves out is the one of the build.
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

    /// <summary>
    /// The ticking played in a loop while the countdown of a question runs, until its last three seconds.
    /// </summary>
    [AudioFile]
    [Description("Tic-tac joué en boucle pendant le compte à rebours d'une question, jusqu'à ses 3 dernières secondes : chemin d'un fichier .mp3 du pack, qui doit boucler sans à-coup.")]
    public MediaPath? Tick { get; init; }

    /// <summary>
    /// The countdown of the last three seconds of a question, which ends with it.
    /// </summary>
    [AudioFile]
    [Description("Décompte des 3 dernières secondes d'une question, qui doit durer 3 s : chemin d'un fichier .mp3 du pack.")]
    public MediaPath? FinalCountdown { get; init; }

    /// <summary>
    /// The sound of the answers locked when the countdown ends.
    /// </summary>
    [AudioFile]
    [Description("Son de la fin du compte à rebours, quand les réponses se verrouillent : chemin d'un fichier .mp3 du pack.")]
    public MediaPath? TimeUp { get; init; }

    /// <summary>
    /// The sound of the answers locked because every player answered.
    /// </summary>
    [AudioFile]
    [Description("Son du verrouillage des réponses quand tous les joueurs ont répondu : chemin d'un fichier .mp3 du pack.")]
    public MediaPath? AllAnswered { get; init; }

    /// <summary>
    /// The sound of a player who wins the buzzer.
    /// </summary>
    [AudioFile]
    [Description("Son d'un joueur qui remporte le buzzer : chemin d'un fichier .mp3 du pack.")]
    public MediaPath? Buzz { get; init; }

    /// <summary>
    /// The sound of a right answer, as the game master judges it.
    /// </summary>
    [AudioFile]
    [Description("Son d'une bonne réponse jugée par le game master : chemin d'un fichier .mp3 du pack.")]
    public MediaPath? Correct { get; init; }

    /// <summary>
    /// The sound of a wrong answer, as the game master judges it.
    /// </summary>
    [AudioFile]
    [Description("Son d'une mauvaise réponse jugée par le game master : chemin d'un fichier .mp3 du pack.")]
    public MediaPath? Wrong { get; init; }

    /// <summary>
    /// The sound of a player who joins the lobby.
    /// </summary>
    [AudioFile]
    [Description("Son de l'arrivée d'un joueur dans le lobby : chemin d'un fichier .mp3 du pack.")]
    public MediaPath? PlayerJoined { get; init; }
}
