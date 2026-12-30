namespace PartyGame.Contracts;

/// <summary>
/// Why the hub refused to start the game. The console shows the state of the snapshot either way.
/// </summary>
public enum StartGameRefusal
{
    /// <summary>Fewer players are registered than <see cref="GameMasterSnapshot.MinimumPlayerCount"/>.</summary>
    NotEnoughPlayers,

    /// <summary>No pack is chosen: the game would have nothing to play.</summary>
    PackNotSelected,

    /// <summary>The game is already started, for instance by a double tap or by a second game master.</summary>
    AlreadyStarted,

    /// <summary>The TV screen still shows the introduction.</summary>
    IntroInProgress,

    /// <summary>The game is played in teams, but there is only one.</summary>
    NotEnoughTeams,

    /// <summary>The game is played in teams, and some players have none.</summary>
    PlayersWithoutTeam,

    /// <summary>A team has no player.</summary>
    TeamEmpty,

    /// <summary>The server could not handle the start; the game master may try again.</summary>
    StartFailed,
}
