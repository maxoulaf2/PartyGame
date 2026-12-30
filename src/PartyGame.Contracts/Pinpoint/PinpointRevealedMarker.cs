namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// The marker of a player, as the TV screen shows it once revealed.
/// </summary>
/// <param name="Rank">The rank of the player among the markers, from 1, the closest: players as close share it.</param>
/// <param name="Nickname">Their nickname, to show as plain text.</param>
/// <param name="Spot">Where they put it.</param>
/// <param name="Points">What it earned them, 0 included.</param>
public sealed record PinpointRevealedMarker(int Rank, string Nickname, PinpointSpot Spot, int Points);
