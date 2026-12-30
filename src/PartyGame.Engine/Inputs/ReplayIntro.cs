namespace PartyGame.Engine.Inputs;

/// <summary>
/// The game master plays the introduction again from the lobby, from its first slide. Only a connection authenticated as
/// game master gets it past the hub.
/// </summary>
/// <param name="ReceivedAt">Server time at which the hub received the intent.</param>
public sealed record ReplayIntro(DateTimeOffset ReceivedAt) : Intent(ReceivedAt);
