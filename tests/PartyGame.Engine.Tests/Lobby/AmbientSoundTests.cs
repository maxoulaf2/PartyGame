using PartyGame.Engine.Inputs;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Tests.Lobby;

public sealed class AmbientSoundTests
{
    [Fact]
    public void Handle_TurnOffDuringARound_TurnsTheSoundsOffAndKeepsTheRound()
    {
        // Given
        var state = Games.InPhase(GamePhase.Round, "Zoé");

        // When
        var transition = Games.Engine.Handle(state, new SetAmbientSound(false, Games.Now), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        Assert.Empty(transition.Effects);
        Assert.Equal(state with { AmbientSound = false }, transition.State);
        Assert.False(Games.Snapshots.ForDisplay(transition.State).Sounds.Enabled);
        Assert.False(Games.Snapshots.ForGameMaster(transition.State).AmbientSound);
    }

    [Fact]
    public void Handle_TurnOnTheSoundsAlreadyOn_IsAcceptedWithoutChange()
    {
        // Given: a double tap, or a second console, on a new game whose sounds are on
        var state = Games.LobbyWith("Zoé");

        // When
        var transition = Games.Engine.Handle(state, new SetAmbientSound(true, Games.Now), Games.Context());

        // Then
        Assert.Null(transition.Rejection);
        Assert.Same(state, transition.State);
    }

    [Fact]
    public void Handle_ReturnToLobby_KeepsTheSoundsOff()
    {
        // Given
        var state = Games.InPhase(GamePhase.BetweenRounds, "Zoé") with { AmbientSound = false };

        // When
        var transition = Games.Engine.Handle(state, Games.ReturnToLobby(state), Games.Context());

        // Then
        Assert.False(transition.State.AmbientSound);
    }

    [Fact]
    public void Handle_SelectPackWithLobbyMusic_ServesItsMusicToTheTvScreen()
    {
        // When
        var state = Games.SoundLobbyWith("Zoé");

        // Then: its music only has an identifier, before the game starts
        var music = Assert.Single(state.Media.Files);
        Assert.Equal(Games.LobbyMusic, music.Value);
        var sounds = Games.Snapshots.ForDisplay(state).Sounds;
        Assert.Equal($"/media/{music.Key.Value}", sounds.Lobby);
        Assert.Null(sounds.Reveal);
        Assert.True(sounds.Enabled);
    }

    [Fact]
    public void Handle_SelectPackWithoutSounds_PlaysTheSoundsOfTheBuild()
    {
        // Given
        var state = Games.SoundLobbyWith("Zoé");

        // When
        var transition = Games.Engine.Handle(state, Games.Select(Games.PackId), Games.Context());

        // Then
        Assert.Empty(transition.State.Media.Files);
        Assert.Equal(new(Enabled: true, null, null, null, null, null, null, null, null, null, null, null, null), Games.Snapshots.ForDisplay(transition.State).Sounds);
    }

    [Fact]
    public void Snapshots_GameOfAPackWithSounds_GiveTheTvScreenTheirUrls()
    {
        // When
        var state = Games.PlayedUpTo(GamePhase.Round, Games.SoundLobbyWith("Zoé"));

        // Then
        var sounds = Games.Snapshots.ForDisplay(state).Sounds;
        Assert.Equal(state.Media.UrlOf(Games.RevealJingle), sounds.Reveal);
        Assert.Equal(state.Media.UrlOf(Games.BuzzSound), sounds.Buzz);
        Assert.Null(sounds.RoundIntro);
        Assert.Null(sounds.Podium);
        Assert.Null(sounds.Tick);
    }

    [Fact]
    public void Handle_ReturnToLobby_ServesTheMusicOfTheLobbyAgain()
    {
        // Given
        var state = Games.PlayedUpTo(GamePhase.BetweenRounds, Games.SoundLobbyWith("Zoé"));

        // When
        var transition = Games.Engine.Handle(state, Games.ReturnToLobby(state), Games.Context());

        // Then
        Assert.Equal(Games.LobbyMusic, Assert.Single(transition.State.Media.Files).Value);
        Assert.NotNull(Games.Snapshots.ForDisplay(transition.State).Sounds.Lobby);
    }
}
