namespace PartyGame.Contracts;

/// <summary>
/// The sounds the TV screen plays besides the excerpts of a blind test: the music of the lobby, the jingles of the key
/// moments and the sounds of the play, which it detects in the snapshots. A sound without URL is the one of the build.
/// </summary>
/// <param name="Enabled">Whether the game master lets the TV screen play them.</param>
/// <param name="Lobby">
/// The URL of the music of the lobby the pack chosen defines, under <c>/media/</c>, or <see langword="null"/> for the one
/// of the build.
/// </param>
/// <param name="RoundIntro">
/// The URL of the jingle of the introduction of a round the pack of the game defines, or <see langword="null"/>.
/// </param>
/// <param name="Reveal">The URL of the jingle of the reveal of an answer the pack of the game defines, or <see langword="null"/>.</param>
/// <param name="Podium">The URL of the jingle of the final podium the pack of the game defines, or <see langword="null"/>.</param>
/// <param name="Tick">The URL of the ticking of a countdown the pack of the game defines, or <see langword="null"/>.</param>
/// <param name="FinalCountdown">The URL of the countdown of the last three seconds the pack of the game defines, or <see langword="null"/>.</param>
/// <param name="TimeUp">The URL of the sound of the countdown ended the pack of the game defines, or <see langword="null"/>.</param>
/// <param name="AllAnswered">The URL of the sound of every player answered the pack of the game defines, or <see langword="null"/>.</param>
/// <param name="Buzz">The URL of the sound of a buzzer won the pack of the game defines, or <see langword="null"/>.</param>
/// <param name="Correct">The URL of the sound of a right answer the pack of the game defines, or <see langword="null"/>.</param>
/// <param name="Wrong">The URL of the sound of a wrong answer the pack of the game defines, or <see langword="null"/>.</param>
/// <param name="PlayerJoined">The URL of the sound of a player who joins the lobby the pack of the game defines, or <see langword="null"/>.</param>
public sealed record DisplaySounds(
    bool Enabled,
    string? Lobby,
    string? RoundIntro,
    string? Reveal,
    string? Podium,
    string? Tick,
    string? FinalCountdown,
    string? TimeUp,
    string? AllAnswered,
    string? Buzz,
    string? Correct,
    string? Wrong,
    string? PlayerJoined);
