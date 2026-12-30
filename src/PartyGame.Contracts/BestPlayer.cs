namespace PartyGame.Contracts;

/// <summary>
/// The player with the most points of their own once a game played in teams is finished, or one of them when tied.
/// </summary>
/// <param name="Nickname">Nickname of the player, to show as plain text.</param>
/// <param name="Score">Their own points, without what the multiplier of their team added.</param>
public sealed record BestPlayer(string Nickname, int Score);
