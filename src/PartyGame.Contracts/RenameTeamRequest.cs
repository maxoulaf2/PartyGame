namespace PartyGame.Contracts;

/// <summary>
/// The game master renames a team, at any moment.
/// </summary>
/// <param name="TeamId">The team to rename.</param>
/// <param name="Name">The new name as typed. The server normalizes it and applies the rules of the nicknames.</param>
public sealed record RenameTeamRequest(TeamId TeamId, string Name);
