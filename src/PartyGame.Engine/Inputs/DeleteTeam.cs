using PartyGame.Contracts;

namespace PartyGame.Engine.Inputs;

/// <summary>
/// The game master deletes a team. Only a connection authenticated as game master gets it past the hub.
/// </summary>
/// <param name="TeamId">The team to delete.</param>
/// <param name="ReceivedAt">Server time at which the hub received the intent.</param>
public sealed record DeleteTeam(TeamId TeamId, DateTimeOffset ReceivedAt) : Intent(ReceivedAt);
