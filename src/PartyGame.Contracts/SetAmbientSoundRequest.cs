namespace PartyGame.Contracts;

/// <summary>
/// The game master turns the sounds of the TV screen on or off: the music of the lobby and the jingles. The excerpts of a
/// blind test play either way.
/// </summary>
/// <param name="Enabled">
/// Whether the TV screen plays them. A value rather than a toggle: a request sent twice (double tap, second console, request
/// sent again after a reconnection) leaves the TV screen as the game master asked.
/// </param>
public sealed record SetAmbientSoundRequest(bool Enabled);
