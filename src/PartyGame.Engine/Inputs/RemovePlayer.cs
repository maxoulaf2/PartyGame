using PartyGame.Contracts;

namespace PartyGame.Engine.Inputs;

/// <summary>
/// The game master removes a player from the lobby. Only a connection authenticated as game master gets it past the hub.
/// </summary>
/// <param name="PlayerId">The player to remove.</param>
/// <param name="ReceivedAt">Server time at which the hub received the intent.</param>
public sealed record RemovePlayer(PlayerId PlayerId, DateTimeOffset ReceivedAt) : Intent(ReceivedAt);
