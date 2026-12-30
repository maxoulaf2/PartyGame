namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// A player taking part in a pinpoint question, as the game master console lists them.
/// </summary>
/// <param name="PlayerId">The player.</param>
/// <param name="Nickname">Their nickname, to show as plain text.</param>
/// <param name="Spot">Their marker as it stands, or <see langword="null"/> while they put none.</param>
/// <param name="Confirmed">Whether they confirmed it.</param>
/// <param name="Points">What they earned, 0 included, once revealed; <see langword="null"/> before.</param>
public sealed record PinpointGameMasterMarker(PlayerId PlayerId, string Nickname, PinpointSpot? Spot, bool Confirmed, int? Points);
