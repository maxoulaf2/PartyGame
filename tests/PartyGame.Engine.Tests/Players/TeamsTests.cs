using PartyGame.Engine.Inputs;
using PartyGame.Engine.Players;
using PartyGame.Engine.State;
using PartyGame.Engine.Tests.Rounds;

namespace PartyGame.Engine.Tests.Players;

public sealed class TeamsTests
{
    [Fact]
    public void Handle_CreateTeam_AddsItNormalizedWithTheFirstFreeColor()
    {
        // Given: the first of two teams deleted
        var state = Created(Games.LobbyWith("Zoé"), "Rennes", "Lutins");
        state = Games.Accepted(state, new DeleteTeam(state.Teams[0].Id, Games.Now));

        // When
        state = Games.Accepted(state, new CreateTeam("  Les   Ours ", Games.Now), seed: 9);

        // Then
        Assert.Equal([("Lutins", 1), ("Les Ours", 0)], state.Teams.Select(t => (t.Name, t.Color)));
    }

    [Theory]
    [InlineData("", RejectionReason.TeamNameInvalid)]
    [InlineData("Seventeen chars!!", RejectionReason.TeamNameInvalid)]
    [InlineData(" RENNES ", RejectionReason.TeamNameTaken)]
    public void Handle_CreateTeamWithAnInvalidOrTakenName_IsRejected(string name, RejectionReason expected)
    {
        var state = Created(Games.NewLobby(), "Rennes");

        AssertRejected(expected, state, new CreateTeam(name, Games.Now));
    }

    [Fact]
    public void Handle_CreateTeamBeyondTheMaximum_IsRejected()
    {
        var state = Created(Games.NewLobby(), [.. Enumerable.Range(1, Teams.MaxCount).Select(i => $"Team {i}")]);

        Assert.Equal(Teams.MaxCount, state.Teams.Select(t => t.Color).Distinct().Count());
        AssertRejected(RejectionReason.TooManyTeams, state, new CreateTeam("Une de trop", Games.Now));
    }

    [Fact]
    public void Handle_CreateOrDeleteTeamOnceStarted_IsRejected()
    {
        var state = Games.PlayedUpTo(GamePhase.Round, TwoTeams());

        AssertRejected(RejectionReason.GameAlreadyStarted, state, new CreateTeam("Tardifs", Games.Now));
        AssertRejected(RejectionReason.GameAlreadyStarted, state, new DeleteTeam(Games.TeamIdOf(1), Games.Now));
        AssertRejected(RejectionReason.GameAlreadyStarted, state, new DistributePlayers(Games.Now));
    }

    [Fact]
    public void Handle_RenameTeamDuringARound_RenamesIt()
    {
        var state = Games.PlayedUpTo(GamePhase.Round, TwoTeams());

        var renamed = Games.Accepted(state, new RenameTeam(Games.TeamIdOf(1), "équipe a", Games.Now));

        Assert.Equal("équipe a", renamed.Teams[0].Name);
        AssertRejected(RejectionReason.TeamNameTaken, state, new RenameTeam(Games.TeamIdOf(1), Games.TeamNameOf(2), Games.Now));
        AssertRejected(RejectionReason.TeamUnknown, state, new RenameTeam(Games.TeamIdOf(9), "Ours", Games.Now));
        AssertRejected(RejectionReason.TeamNameInvalid, state, new RenameTeam(Games.TeamIdOf(1), " ", Games.Now));
    }

    [Fact]
    public void Handle_DeleteTeam_LeavesItsPlayersWithoutATeam()
    {
        var state = Games.Accepted(TwoTeams(), new DeleteTeam(Games.TeamIdOf(1), Games.Now));

        Assert.Equal([null, Games.TeamIdOf(2)], state.Players.Select(p => p.TeamId));
        AssertRejected(RejectionReason.TeamUnknown, state, new DeleteTeam(Games.TeamIdOf(1), Games.Now));
    }

    [Fact]
    public void Handle_ChooseTeamInTheLobby_MayChangeButASecondSendIsObsolete()
    {
        // Given
        var state = TwoTeams();
        var choice = new ChooseTeam(Games.PlayerIdOf(1), Games.TeamIdOf(1), Games.TeamIdOf(2), Games.Now);

        // When
        state = Games.Accepted(state, choice);

        // Then
        Assert.Equal(Games.TeamIdOf(2), state.Players[0].TeamId);
        AssertRejected(RejectionReason.TeamObsolete, state, choice);
        AssertRejected(RejectionReason.TeamUnknown, state, choice with { CurrentTeamId = Games.TeamIdOf(2), TeamId = Games.TeamIdOf(9) });
        AssertRejected(RejectionReason.PlayerUnknown, state, choice with { PlayerId = Games.PlayerIdOf(9) });
    }

    [Fact]
    public void Handle_ChooseTeamOfALateArrival_IsAcceptedOnceOnly()
    {
        // Given
        var state = Games.Accepted(Games.PlayedUpTo(GamePhase.Round, TwoTeams()), Games.Join("Léa", player: 3));

        // When
        var chosen = Games.Accepted(state, new ChooseTeam(Games.PlayerIdOf(3), null, Games.TeamIdOf(1), Games.Now));

        // Then
        Assert.Equal(Games.TeamIdOf(1), chosen.Players[2].TeamId);
        AssertRejected(RejectionReason.TeamFixed, chosen, new ChooseTeam(Games.PlayerIdOf(3), Games.TeamIdOf(1), Games.TeamIdOf(2), Games.Now));
    }

    [Fact]
    public void Handle_ChooseTeamOnceFinishedOrWithoutTeams_IsRejected()
    {
        var finished = Games.Accepted(Games.PlayedUpTo(GamePhase.Finished, TwoTeams()), Games.Join("Léa", player: 3));

        AssertRejected(RejectionReason.TeamFixed, finished, new ChooseTeam(Games.PlayerIdOf(3), null, Games.TeamIdOf(1), Games.Now));
        AssertRejected(RejectionReason.TeamFixed, Games.LobbyWith("Zoé"), new ChooseTeam(Games.PlayerIdOf(1), null, Games.TeamIdOf(1), Games.Now));
    }

    [Fact]
    public void Handle_AssignTeam_MovesAPlayerAtAnyMomentButLeavesNobodyOutOnceStarted()
    {
        var lobby = TwoTeams();
        var playing = Games.PlayedUpTo(GamePhase.Round, lobby);

        Assert.Null(Games.Accepted(lobby, new AssignTeam(Games.PlayerIdOf(1), null, Games.Now)).Players[0].TeamId);
        Assert.Equal(Games.TeamIdOf(2), Games.Accepted(playing, new AssignTeam(Games.PlayerIdOf(1), Games.TeamIdOf(2), Games.Now)).Players[0].TeamId);
        AssertRejected(RejectionReason.GameAlreadyStarted, playing, new AssignTeam(Games.PlayerIdOf(1), null, Games.Now));
        AssertRejected(RejectionReason.TeamUnknown, playing, new AssignTeam(Games.PlayerIdOf(1), Games.TeamIdOf(9), Games.Now));
        AssertRejected(RejectionReason.PlayerUnknown, playing, new AssignTeam(Games.PlayerIdOf(9), Games.TeamIdOf(1), Games.Now));
    }

    [Fact]
    public void Handle_DistributePlayers_FillsTheSmallestTeamsWithoutMovingAnybodyElse()
    {
        var state = Games.InTeams(Games.LobbyWith("Zoé", "Max", "Léa", "Tom", "Eva"), 2, 2, 0, 0, 0);

        state = Games.Accepted(state, new DistributePlayers(Games.Now));

        Assert.Equal([2, 2, 1, 1, 1], state.Players.Select(p => p.TeamId == Games.TeamIdOf(1) ? 1 : 2));
        AssertRejected(RejectionReason.TeamUnknown, Games.LobbyWith("Zoé"), new DistributePlayers(Games.Now));
    }

    [Fact]
    public void Handle_StartWithTeamsNotReady_IsRejected()
    {
        var lobby = Games.LobbyWith("Zoé", "Max");

        AssertRejected(RejectionReason.NotEnoughTeams, Games.InTeams(lobby, 1, 1), Games.Start());
        AssertRejected(RejectionReason.PlayersWithoutTeam, Games.InTeams(lobby, 2, 0), Games.Start());
        AssertRejected(RejectionReason.TeamEmpty, Games.InTeams(lobby, 2, 2), Games.Start());
        Assert.Equal(GamePhase.RoundIntro, Games.Accepted(Games.InTeams(lobby, 1, 2), Games.Start()).Phase);
    }

    [Fact]
    public void Handle_IntentOfALateArrivalWithoutATeam_IsRejectedAndTheRoundsIgnoreThem()
    {
        // Given
        var state = Games.Accepted(Games.PlayedUpTo(GamePhase.Round, TwoTeams()), Games.Join("Léa", player: 3));

        // When, Then: neither an intent nor points for them, until they choose their team
        AssertRejected(RejectionReason.TeamMissing, state, Games.PlayerActs(state, 3, FakePlayerIntent.Scores));
        var awarded = Games.Accepted(state, Games.GameMasterActs(state, FakeGameMasterIntent.Award));
        Assert.Equal([10, 10, 0], awarded.Players.Select(p => p.Score));
        var waiting = Games.Snapshots.ForPlayer(state, state.Players[2]);
        Assert.Null(waiting.RoundView);
        Assert.True(waiting.CanChooseTeam);
        Assert.Equal([Games.TeamNameOf(1), Games.TeamNameOf(2)], waiting.Teams.Select(t => t.Name));

        state = Games.Accepted(state, new ChooseTeam(Games.PlayerIdOf(3), null, Games.TeamIdOf(1), Games.Now));
        state = Games.Accepted(state, Games.PlayerActs(state, 3, FakePlayerIntent.Scores));
        Assert.Equal(10, state.Players[2].Score);
    }

    [Fact]
    public void Handle_ReturnToLobby_KeepsTheTeamsAndResetsTheirPoints()
    {
        var state = Games.PlayedUpTo(GamePhase.Round, Games.InTeams(Games.LobbyWith("Zoé", "Max", "Léa"), 1, 2, 2));
        state = Games.Accepted(state, Games.GameMasterActs(state, FakeGameMasterIntent.Award));

        state = Games.Accepted(state, Games.ReturnToLobby(state));

        Assert.Equal(2, state.Teams.Length);
        Assert.All(state.Players, p => Assert.Equal((0, 0, true), (p.Score, p.TeamBonus, p.TeamId is not null)));
    }

    private static GameState TwoTeams() => Games.InTeams(Games.LobbyWith("Zoé", "Max"), 1, 2);

    private static GameState Created(GameState state, params string[] names)
    {
        for (var i = 0; i < names.Length; i++)
        {
            state = Games.Accepted(state, new CreateTeam(names[i], Games.Now), seed: 100 + i);
        }

        return state;
    }

    private static void AssertRejected(RejectionReason expected, GameState state, GameInput input)
    {
        var transition = Games.Engine.Handle(state, input, Games.Context());
        Assert.Equal(expected, transition.Rejection);
        Assert.Same(state, transition.State);
    }
}
