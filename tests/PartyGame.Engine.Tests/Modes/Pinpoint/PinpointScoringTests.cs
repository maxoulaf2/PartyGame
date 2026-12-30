using System.Collections.Immutable;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;
using PartyGame.Engine.Modes.Pinpoint;

namespace PartyGame.Engine.Tests.Modes.Pinpoint;

public sealed class PinpointScoringTests
{
    [Theory]
    [InlineData(1, 60, 50, 0, 10)]
    [InlineData(1, 53, 54, 0, 5)]
    [InlineData(2, 60, 50, 0, 10)]
    [InlineData(2, 50, 60, 0, 5)]
    [InlineData(0.5, 60, 50, 0, 5)]
    [InlineData(0.5, 50, 60, 0, 10)]
    [InlineData(1, 60, 50, 4, 6)]
    [InlineData(1, 60, 50, 10, 0)]
    [InlineData(1, 51, 50, 10, 0)]
    public void DistanceOf_AnyProportions_IsInPercentOfTheLongestSide(double ratio, double x, double y, double radius, double expected)
    {
        var target = new PinpointTarget { X = 50, Y = 50, Radius = radius };

        Assert.Equal(expected, PinpointScoring.DistanceOf(new PinpointMarker(x, y, true), target, ratio), precision: 9);
    }

    [Fact]
    public void Rank_GrowingDistances_DecreasesFromTheClosestDownToNothing()
    {
        // The example the scale was decided on: 4, 9, 19 and 35 % from the target, with a falloff of 25 %.
        Assert.Equal([(1, 1000), (2, 800), (3, 400), (4, 0)], Ranked(0, 4, 9, 19, 35));
    }

    [Fact]
    public void Rank_SeveralPlayersAsClose_ShareTheRankAndThePoints()
    {
        Assert.Equal([(1, 1000), (1, 1000), (3, 900)], Ranked(5, 1, 5, 7.5));
    }

    [Fact]
    public void Rank_SinglePlayerFarAway_EarnsEveryPoint()
    {
        Assert.Equal([(1, 1000)], Ranked(0, 90));
    }

    [Fact]
    public void Rank_NoMarker_IsEmpty()
    {
        Assert.Empty(Ranked(0));
    }

    // Markers at the given distances from the left edge of a square image, where the target is.
    private static IEnumerable<(int, int)> Ranked(double radius, params double[] distances)
    {
        ImmutableArray<PlayerId> players = [.. distances.Select((_, index) => Games.PlayerIdOf(index + 1))];
        var markers = players.Zip(distances).ToImmutableDictionary(p => p.First, p => new PinpointMarker(p.Second, 50, true));
        var target = new PinpointTarget { X = 0, Y = 50, Radius = radius };
        return PinpointScoring.Rank(PinpointGames.Round(PinpointGames.MapQuestion), target, 1, players, markers).Select(result => (result.Rank, result.Points));
    }
}
