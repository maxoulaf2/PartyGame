using PartyGame.Contracts;

namespace PartyGame.Engine.Inputs;

/// <summary>
/// The game master renames a team. Only a connection authenticated as game master gets it past the hub.
/// </summary>
/// <param name="TeamId">The team to rename.</param>
/// <param name="Name">New name as typed by the game master, normalized by the engine.</param>
/// <param name="ReceivedAt">Server time at which the hub received the intent.</param>
public sealed record RenameTeam(TeamId TeamId, string Name, DateTimeOffset ReceivedAt) : Intent(ReceivedAt);
