using PartyGame.Contracts.BlindTest;
using PartyGame.Contracts.Buzzer;
using PartyGame.Contracts.Top;
using PartyGame.Engine.State;
using PartyGame.Engine.Tests.Modes.BlindTest;
using PartyGame.Engine.Tests.Modes.QuizBuzzer;
using PartyGame.Engine.Tests.Modes.Top;

namespace PartyGame.Engine.Tests.Modes;

/// <summary>
/// The buzzer modes in teams: a team has a single try. Zoé and Max play together against Léa.
/// </summary>
public sealed class TeamBuzzersTests
{
    private static readonly string[] _players = ["Zoé", "Max", "Léa"];

    [Fact]
    public void Buzzer_WrongAnswer_BlocksTheTeamAndTakesItOutOfTheQueue()
    {
        // Given: the three of them buzzed, in this order
        var state = Games.InTeams(BuzzerGames.Started(BuzzerGames.Round(BuzzerGames.PaintingQuestion), _players), 1, 1, 2);
        state = BuzzerGames.Answering(state, (1, 100), (2, 110), (3, 120));

        // When
        state = BuzzerGames.Accepted(state, BuzzerGames.Judge(state, correct: false));

        // Then
        var buzzer = BuzzerGames.RoundOf(state).Buzzer;
        Assert.Equal(Games.PlayerIdOf(3), buzzer.Winner);
        Assert.Empty(buzzer.Queue);
        Assert.Equal([BuzzerButtonState.Blocked, BuzzerButtonState.Blocked, BuzzerButtonState.Won], BuzzerStates(state));

        // Moved to the other team, Max follows it: neither blocked, nor protected once it is.
        var moved = Games.InTeams(state, 1, 2, 2);
        Assert.Equal([BuzzerButtonState.Blocked, BuzzerButtonState.Lost, BuzzerButtonState.Won], BuzzerStates(moved));

        // Nobody is left once both teams are blocked, and the next question frees them.
        state = BuzzerGames.Accepted(state, BuzzerGames.Judge(state, correct: false));
        Assert.True(BuzzerGames.RoundOf(state).Buzzer.IsClosed);
        Assert.All(BuzzerStates(state), s => Assert.Equal(BuzzerButtonState.Blocked, s));
    }

    [Fact]
    public void Buzzer_TeammateOfABlockedPlayer_CannotBuzz()
    {
        var state = Games.InTeams(BuzzerGames.Started(BuzzerGames.Round(BuzzerGames.PaintingQuestion), _players), 1, 1, 2);
        state = BuzzerGames.Answering(state, (1, 100));
        state = BuzzerGames.Accepted(state, BuzzerGames.Judge(state, correct: false));

        Assert.Equal(RejectionReason.PlayerBlocked, BuzzerGames.Engine.Handle(state, BuzzerGames.Buzz(state, 2), Games.Context()).Rejection);
        BuzzerGames.Accepted(state, BuzzerGames.Buzz(state, 3));
    }

    [Fact]
    public void Buzzer_CorrectAnswer_EarnsNoCompensation()
    {
        var state = Games.InTeams(BuzzerGames.Started(BuzzerGames.Round(BuzzerGames.PaintingQuestion), _players), 1, 1, 2);
        state = BuzzerGames.Answering(state, (3, 100));

        state = BuzzerGames.Accepted(state, BuzzerGames.Judge(state, correct: true));

        Assert.Equal((1000, 0), (state.Players[2].Score, state.Players[2].TeamBonus));
    }

    [Fact]
    public void BlindTest_TitleFound_LeavesTheArtistToTheOtherTeam()
    {
        // Given
        var state = Games.InTeams(BlindTestGames.Started(BlindTestGames.Round(BlindTestGames.Ode), _players), 1, 1, 2);
        state = BlindTestGames.Answering(state, (1, 100), (2, 110));

        // When
        state = BlindTestGames.Accepted(state, BlindTestGames.Judge(state, title: true));

        // Then: Max leaves the queue, and the buzzer reopens for Léa alone
        Assert.Equal(
            [BuzzerButtonState.Blocked, BuzzerButtonState.Blocked, BuzzerButtonState.Open],
            state.Players.Select(p => Assert.IsType<BlindTestPlayerView>(BlindTestGames.Snapshots.ForPlayer(state, p).RoundView).Buzzer));
    }

    [Fact]
    public void Top_WrongAnswer_PenalizesTheWholeTeam()
    {
        // Given
        var state = Games.InTeams(TopGames.Started(TopGames.Round(TopGames.FilmQuestion), _players), 1, 1, 2);
        state = TopGames.Answering(state, (1, 100), (2, 110), (3, 120));

        // When
        state = TopGames.Accepted(state, TopGames.Judge(state, rank: null));

        // Then
        Assert.Equal(Games.PlayerIdOf(3), TopGames.RoundOf(state).Buzzer.Winner);
        Assert.Equal(
            [true, true, false],
            state.Players.Select(p => Assert.IsType<TopPlayerView>(TopGames.Snapshots.ForPlayer(state, p).RoundView).BlockedUntil is not null));

        // Léa finds one: the buzzer reopens, but Max still waits.
        state = TopGames.Accepted(state, TopGames.Judge(state, rank: 1));
        Assert.Equal(RejectionReason.PlayerBlocked, TopGames.Engine.Handle(state, TopGames.Buzz(state, 2), Games.Context()).Rejection);
    }

    private static IEnumerable<BuzzerButtonState> BuzzerStates(GameState state) =>
        state.Players.Select(p => Assert.IsType<BuzzerPlayerView>(BuzzerGames.Snapshots.ForPlayer(state, p).RoundView).Buzzer);
}
