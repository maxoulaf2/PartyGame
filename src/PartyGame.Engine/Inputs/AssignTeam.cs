using PartyGame.Contracts;

namespace PartyGame.Engine.Inputs;

/// <summary>
/// The game master places a player in a team. Only a connection authenticated as game master gets it past the hub.
/// </summary>
/// <param name="PlayerId">The player to place.</param>
/// <param name="TeamId">Their new team, or <see langword="null"/> for none.</param>
/// <param name="ReceivedAt">Server time at which the hub received the intent.</param>
public sealed record AssignTeam(PlayerId PlayerId, TeamId? TeamId, DateTimeOffset ReceivedAt) : Intent(ReceivedAt);
