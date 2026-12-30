namespace PartyGame.Engine.Inputs;

/// <summary>
/// The game master creates a team. Only a connection authenticated as game master gets it past the hub.
/// </summary>
/// <param name="Name">Name as typed by the game master, normalized by the engine.</param>
/// <param name="ReceivedAt">Server time at which the hub received the intent.</param>
public sealed record CreateTeam(string Name, DateTimeOffset ReceivedAt) : Intent(ReceivedAt);
