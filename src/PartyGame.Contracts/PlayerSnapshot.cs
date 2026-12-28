namespace PartyGame.Contracts;

/// <summary>
/// What the phone of one player shows: only what is public or meant for this player, never what other players did
/// before the reveal.
/// </summary>
/// <param name="GameId">The game the snapshot belongs to. A client that receives another one starts over.</param>
/// <param name="Version">Increases by one with each change of the game, so that a client ignores older snapshots.</param>
/// <param name="Phase">Current phase of the game.</param>
/// <param name="PlayerId">The player the snapshot is meant for.</param>
/// <param name="Nickname">Nickname of this player.</param>
/// <param name="Score">
/// The points of this player since the start of the game, computed by the server alone: 0 until their first points.
/// </param>
/// <param name="PlayerCount">Number of registered players.</param>
/// <param name="Round">
/// The round in progress, or the round that just finished between two rounds and once the game is finished, or
/// <see langword="null"/> before the first round.
/// </param>
/// <param name="RoundView">
/// What the game mode of the round in progress shows on the phone of this player, or <see langword="null"/> outside a
/// round. A player who joins during a round gets it too: the game mode decides whether they take part.
/// </param>
/// <param name="Standing">
/// Where this player stands in the ranking, between two rounds and once the game is finished; <see langword="null"/>
/// otherwise, and for a player who joined once the game was finished, who played no round.
/// </param>
/// <param name="FinishedAt">
/// When the game finished, in milliseconds since the Unix epoch on the clock of the server, once it is; <see langword="null"/>
/// otherwise, and for a game saved before it existed. The phone tells the rank of the player once the TV screen reveals it: the screens reveal the podium step by step from then on, all at
/// the same time, and a screen opened later knows where the reveal stands.
/// </param>
/// <param name="PausedAt">
/// When the game master paused the game, in milliseconds since the Unix epoch on the clock of the server, or
/// <see langword="null"/> while it is not paused. The countdowns of the screens stand still at that time, and the phones
/// show the pause instead of anything interactive.
/// </param>
/// <param name="GameTitle">The name shown instead of PartyGame, as <c>global.json</c> sets it, or <see langword="null"/> to keep it.</param>
public sealed record PlayerSnapshot(
    GameId GameId,
    long Version,
    Phase Phase,
    PlayerId PlayerId,
    string Nickname,
    int Score,
    int PlayerCount,
    RoundInfo? Round,
    PlayerRoundView? RoundView,
    PlayerStanding? Standing,
    long? FinishedAt,
    long? PausedAt,
    string? GameTitle);
