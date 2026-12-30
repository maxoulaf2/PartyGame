namespace PartyGame.Contracts;

/// <summary>
/// The game master deletes a team, in the lobby. Its players stay registered, without a team.
/// </summary>
/// <param name="TeamId">The team to delete.</param>
public sealed record DeleteTeamRequest(TeamId TeamId);
