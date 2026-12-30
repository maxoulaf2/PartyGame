namespace PartyGame.Engine.Inputs;

/// <summary>
/// The game master spreads the players without a team over the smallest ones.
/// Only a connection authenticated as game master gets it past the hub.
/// </summary>
/// <param name="ReceivedAt">Server time at which the hub received the intent.</param>
public sealed record DistributePlayers(DateTimeOffset ReceivedAt) : Intent(ReceivedAt);
