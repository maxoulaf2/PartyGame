using System.Collections.Immutable;

namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// What the TV screen shows of a pinpoint question revealed.
/// </summary>
/// <param name="Target">The place to find.</param>
/// <param name="Markers">The marker of each participant who put one, the closest first.</param>
/// <param name="WithoutMarker">The nicknames of the participants who put none, to show as plain text.</param>
public sealed record PinpointDisplayReveal(
    PinpointArea Target,
    ImmutableArray<PinpointRevealedMarker> Markers,
    ImmutableArray<string> WithoutMarker);
