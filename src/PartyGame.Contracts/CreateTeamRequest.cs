namespace PartyGame.Contracts;

/// <summary>
/// The game master creates a team, in the lobby. The game is played in teams as soon as one exists.
/// </summary>
/// <param name="Name">The name as typed. The server normalizes it and applies the rules of the nicknames.</param>
public sealed record CreateTeamRequest(string Name);
