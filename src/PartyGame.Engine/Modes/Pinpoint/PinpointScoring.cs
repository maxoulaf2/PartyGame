using System.Collections.Immutable;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;

namespace PartyGame.Engine.Modes.Pinpoint;

/// <summary>
/// The distances and points of a pinpoint question.
/// </summary>
public static class PinpointScoring
{
    /// <summary>
    /// The distance from a marker to the target, less its radius, in percent of the longest side of the image: 0 within it.
    /// </summary>
    /// <param name="marker">The marker.</param>
    /// <param name="target">The target.</param>
    /// <param name="ratio">
    /// The width of the image divided by its height: a percent of one is not as long as a percent of the other.
    /// </param>
    public static double DistanceOf(PinpointMarker marker, PinpointTarget target, double ratio)
    {
        var x = (marker.X - target.X) * Math.Min(1, ratio);
        var y = (marker.Y - target.Y) / Math.Max(1, ratio);
        return Math.Max(0, Math.Sqrt((x * x) + (y * y)) - target.Radius);
    }

    /// <summary>
    /// Ranks the markers, the closest first, in the order of <paramref name="participants"/> when as close. The closest
    /// earns the points of the round, however far; the others lose some in proportion to how much farther they are, down to
    /// none at the falloff of the round.
    /// </summary>
    public static ImmutableArray<PinpointResult> Rank(
        PinpointRoundDescriptor round, PinpointTarget target, double ratio, ImmutableArray<PlayerId> participants, ImmutableDictionary<PlayerId, PinpointMarker> markers)
    {
        (PlayerId Player, double Distance)[] distances =
        [
            .. participants
                .Where(markers.ContainsKey)
                .Select(player => (Player: player, Distance: DistanceOf(markers[player], target, ratio)))
                .OrderBy(entry => entry.Distance),
        ];
        return
        [
            .. distances.Select(entry => new PinpointResult(
                entry.Player,
                1 + distances.Count(other => other.Distance < entry.Distance),
                PointsFor(round, entry.Distance - distances[0].Distance))),
        ];
    }

    private static int PointsFor(PinpointRoundDescriptor round, double gap) =>
        (int)Math.Round(round.Points * Math.Max(0, 1 - (gap / round.Falloff)), MidpointRounding.AwayFromZero);
}
