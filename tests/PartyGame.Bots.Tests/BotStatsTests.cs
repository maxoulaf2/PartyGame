namespace PartyGame.Bots.Tests;

public sealed class BotStatsTests
{
    [Fact]
    public void UnfairArbitrations_WinnerPressedAfterAFastBot_IsCounted()
    {
        var stats = new BotStats();
        stats.Buzzed("first", 100, fast: true);
        stats.Buzzed("first", 120, fast: true);
        stats.WonBuzz("first", 120);

        Assert.Equal(1, stats.Arbitrations);
        Assert.Equal(1, stats.UnfairArbitrations);
    }

    [Fact]
    public void UnfairArbitrations_EarliestPressOrTieWins_IsNotCounted()
    {
        var stats = new BotStats();
        stats.Buzzed("earliest", 100, fast: true);
        stats.Buzzed("earliest", 120, fast: true);
        stats.WonBuzz("earliest", 100);
        stats.Buzzed("tie", 200, fast: true);
        stats.Buzzed("tie", 200, fast: true);
        stats.WonBuzz("tie", 200);

        Assert.Equal(2, stats.Arbitrations);
        Assert.Equal(0, stats.UnfairArbitrations);
    }

    [Fact]
    public void Arbitrations_NoFastBotPressed_IsNotCounted()
    {
        // A slow or flaky press may legitimately arrive after the window, earlier as it may be.
        var stats = new BotStats();
        stats.Buzzed("slow", 100, fast: false);
        stats.Buzzed("slow", 300, fast: false);
        stats.WonBuzz("slow", 300);

        Assert.Equal(0, stats.Arbitrations);
        Assert.Equal(0, stats.UnfairArbitrations);
    }
}
