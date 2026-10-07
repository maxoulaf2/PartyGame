namespace PartyGame.Engine.Inputs;

/// <summary>
/// The game master turns the music of the lobby and the jingles of the TV screen on or off. Only a connection
/// authenticated as game master gets it past the hub.
/// </summary>
/// <param name="Enabled">Whether the TV screen plays them.</param>
/// <param name="ReceivedAt">Server time at which the hub received the intent.</param>
public sealed record SetAmbientSound(bool Enabled, DateTimeOffset ReceivedAt) : Intent(ReceivedAt);
