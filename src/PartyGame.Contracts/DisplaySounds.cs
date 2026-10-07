namespace PartyGame.Contracts;

/// <summary>
/// The sounds the TV screen plays besides the excerpts of a blind test: the music of the lobby and the jingles of the key
/// moments, which it detects in the snapshots. A sound without URL is the one of the build.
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
public sealed record DisplaySounds(bool Enabled, string? Lobby, string? RoundIntro, string? Reveal, string? Podium);
