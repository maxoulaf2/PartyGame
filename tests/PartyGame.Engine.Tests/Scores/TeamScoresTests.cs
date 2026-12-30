using System.Text.Json;
using PartyGame.Contracts;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.Modes;
using PartyGame.Engine.Modes.BlindTest;
using PartyGame.Engine.Modes.OpenQuestion;
using PartyGame.Engine.Modes.Pinpoint;
using PartyGame.Engine.Modes.Quiz;
using PartyGame.Engine.Modes.QuizBuzzer;
using PartyGame.Engine.Modes.Top;
using PartyGame.Engine.Scores;
using PartyGame.Engine.State;
using PartyGame.Engine.Tests.Rounds;

namespace PartyGame.Engine.Tests.Scores;

/// <summary>
/// The points of the teams, with <see cref="FakeMode"/>, which compensates their sizes and awards 10 points.
/// </summary>
public sealed class TeamScoresTests
{
    [Fact]
    public void CompensatesTeamSize_EachMode_OnlyWhereEverybodyAnswers()
    {
        IGameMode[] modes = [new QuizMode(), new OpenQuestionMode(), new PinpointMode(), new BuzzerMode(), new BlindTestMode(), new TopMode()];

        Assert.Equal([true, true, true, false, false, false], modes.Select(mode => mode.CompensatesTeamSize));
    }

    [Fact]
    public void Handle_PointsAwarded_CountMoreForTheSmallerTeamButNotForItsPlayers()
    {
        // Given: 3 players against 2
        var state = Awarded(Started(1, 1, 1, 2, 2));

        // Then: 10 x 3 / 2
        Assert.All(state.Players, p => Assert.Equal(10, p.Score));
        Assert.Equal([0, 0, 0, 5, 5], state.Players.Select(p => p.TeamBonus));
        Assert.Equal([(1, true, 30), (1, true, 30)], Ranking.OfTeams(state.Teams, state.Players).Select(t => (t.Rank, t.IsTied, t.Score)));
    }

    [Fact]
    public void Handle_TeamGrowsLater_KeepsThePointsAlreadyWon()
    {
        // Given
        var state = Awarded(Started(1, 1, 2));
        Assert.Equal(20, ScoreOf(state, 2));

        // When: a late arrival evens the sizes
        state = Games.Accepted(state, Games.Join("Tard", player: 4));
        state = Games.Accepted(state, new ChooseTeam(Games.PlayerIdOf(4), null, Games.TeamIdOf(2), Games.Now));

        // Then
        Assert.Equal(20, ScoreOf(state, 2));
        Assert.Equal(40, ScoreOf(Awarded(state), 2));
    }

    [Fact]
    public void Handle_PlayerMoved_TakesTheirPointsAndBonusAlong()
    {
        var state = Awarded(Started(1, 1, 2));

        state = Games.Accepted(state, new AssignTeam(Games.PlayerIdOf(3), Games.TeamIdOf(1), Games.Now));

        Assert.Equal((40, 0), (ScoreOf(state, 1), ScoreOf(state, 2)));
    }

    [Fact]
    public void Handle_ScoreAdjusted_ChangesTheTeamByAsMuch()
    {
        var state = Awarded(Started(1, 1, 2));

        state = Games.Accepted(state, new AdjustScore(Games.PlayerIdOf(3), 10, 110, Games.Now));

        Assert.Equal(120, ScoreOf(state, 2));
    }

    [Fact]
    public void Project_FinishedGameInTeams_RanksTheTeamsAndNamesTheBestPlayers()
    {
        // Given
        var state = Games.WithScores(Games.PlayedUpTo(GamePhase.Finished, Lobby(1, 1, 2)), 100, 300, 300);

        // When
        var display = Games.Snapshots.ForDisplay(state);
        var zoe = Games.Snapshots.ForPlayer(state, state.Players[0]);

        // Then
        Assert.Empty(display.Ranking);
        Assert.Equal([(Games.TeamNameOf(1), 1, 400, 1.0), (Games.TeamNameOf(2), 2, 300, 2.0)], display.TeamRanking.Select(t => (t.Name, t.Rank, t.Score, t.Multiplier)));
        Assert.Equal(["P1", "P2"], display.TeamRanking[0].Members);
        Assert.Equal([new BestPlayer("P2", 300), new BestPlayer("P3", 300)], display.BestPlayers);
        Assert.Null(zoe.Standing);
        Assert.Equal(new TeamStanding(1, IsTied: false, RankedCount: 2, Score: 400), zoe.TeamStanding);
        Assert.Equal((Games.TeamNameOf(1), false, 0), (zoe.TeamName, zoe.CanChooseTeam, zoe.Teams.Length));
    }

    [Fact]
    public void Project_SecondRanking_TellsWhereTheTeamsStoodBefore()
    {
        // Given: the first team ahead, then behind
        var state = Games.WithScores(Games.PlayedUpTo(GamePhase.BetweenRounds, Lobby(1, 2)), 100, 50);
        state = Games.WithScores(Games.NextRoundStarted(state), 100, 500);
        state = Games.Accepted(state, Games.GameMasterActs(state, FakeGameMasterIntent.Finish));

        // Then
        Assert.Equal([(1, (int?)2), (2, 1)], Games.Snapshots.ForDisplay(state).TeamRanking.Select(t => (t.Rank, t.PreviousRank)));
    }

    [Fact]
    public void Serialize_GameInTeams_ComesBackTheSame()
    {
        var options = GameStateJson.CreateOptions(Games.Modes, FakeJson.Options);
        var state = Awarded(Started(1, 1, 2));

        var back = JsonSerializer.Deserialize<GameState>(JsonSerializer.Serialize(state, options), options)!;

        Assert.Equal(state.Teams, back.Teams.AsEnumerable());
        Assert.Equal(state.Players, back.Players.AsEnumerable());
    }

    private static GameState Lobby(params int[] teams) =>
        Games.InTeams(Games.LobbyWith([.. teams.Select((_, i) => $"P{i + 1}")]), teams);

    private static GameState Started(params int[] teams) => Games.PlayedUpTo(GamePhase.Round, Lobby(teams));

    private static GameState Awarded(GameState state) => Games.Accepted(state, Games.GameMasterActs(state, FakeGameMasterIntent.Award));

    private static int ScoreOf(GameState state, int team) =>
        Ranking.OfTeams(state.Teams, state.Players).Single(t => t.Team.Id == Games.TeamIdOf(team)).Score;
}
