using PartyGame.Contracts;

namespace PartyGame.Engine.Modes.Pinpoint;

/// <summary>
/// What a participant who put a marker got with it, once the question is revealed.
/// </summary>
/// <param name="PlayerId">The participant.</param>
/// <param name="Rank">Their rank, from 1, the closest: players as close share it.</param>
/// <param name="Points">The points they earned, 0 included.</param>
public sealed record PinpointResult(PlayerId PlayerId, int Rank, int Points);
