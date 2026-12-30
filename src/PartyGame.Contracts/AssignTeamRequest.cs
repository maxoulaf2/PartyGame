namespace PartyGame.Contracts;

/// <summary>
/// The game master places a player in a team, at any moment. Their points follow them.
/// </summary>
/// <param name="PlayerId">The player to place.</param>
/// <param name="TeamId">Their new team, or <see langword="null"/> for none, in the lobby only.</param>
public sealed record AssignTeamRequest(PlayerId PlayerId, TeamId? TeamId);
