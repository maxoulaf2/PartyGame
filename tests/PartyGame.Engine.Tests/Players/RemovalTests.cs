using PartyGame.Engine.Inputs;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Tests.Players;

public sealed class RemovalTests
{
    [Fact]
    public void Handle_RemovePlayerInLobby_ForgetsThemWithTheirTokenAndCode()
    {
        // Given
        var state = Games.LobbyWith("Zoé", "Max");

        // When
        var transition = Games.Engine.Handle(state, Remove(2), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        Assert.Empty(transition.Effects);
        Assert.Equal([new Player(Games.PlayerIdOf(1), "Zoé", IsConnected: true)], transition.State.Players);
        Assert.Equal(Games.PlayerIdOf(1), Assert.Single(transition.State.PlayerTokens).Value);
        Assert.Equal(Games.PlayerIdOf(1), Assert.Single(transition.State.ReconnectionCodes).Key);
    }

    [Fact]
    public void Handle_RemovedPlayerNickname_IsFreeAgain()
    {
        // Given
        var state = Games.Engine.Handle(Games.LobbyWith("Zoé"), Remove(1), Games.Context()).State;

        // When
        var transition = Games.Engine.Handle(state, Games.Join("Zoé", player: 2), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        Assert.Equal(Games.PlayerIdOf(2), Assert.Single(transition.State.Players).Id);
    }

    [Theory]
    [InlineData(GamePhase.RoundIntro)]
    [InlineData(GamePhase.Round)]
    [InlineData(GamePhase.BetweenRounds)]
    [InlineData(GamePhase.Finished)]
    public void Handle_RemovePlayerOutsideLobby_IsRejected(GamePhase phase)
    {
        // Given
        var state = Games.InPhase(phase, "Zoé", "Max");

        // When
        var transition = Games.Engine.Handle(state, Remove(2), Games.Context());

        // Then
        Assert.Equal(RejectionReason.GameAlreadyStarted, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_RemoveUnknownPlayer_IsRejected()
    {
        // Given
        var state = Games.LobbyWith("Zoé");

        // When
        var transition = Games.Engine.Handle(state, Remove(2), Games.Context());

        // Then
        Assert.Equal(RejectionReason.PlayerUnknown, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_RemovePlayerWhileGamePending_IsRejected()
    {
        // Given
        var state = Games.Pending(Games.InPhase(GamePhase.Round, "Zoé"));

        // When
        var transition = Games.Engine.Handle(state, Remove(1), Games.Context());

        // Then
        Assert.Equal(RejectionReason.GamePending, transition.Rejection);
        Assert.Same(state, transition.State);
    }

    private static RemovePlayer Remove(int player) => new(Games.PlayerIdOf(player), Games.Now);
}
