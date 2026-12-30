namespace PartyGame.Contracts;

/// <summary>
/// A player chooses their team: freely in the lobby, and once only during the game, when they have none yet. The player is
/// the one the connection identified.
/// </summary>
/// <param name="CurrentTeamId">
/// The team the phone shows as theirs, or <see langword="null"/>: once it is another, the request is obsolete, so that one
/// sent twice never undoes a later choice.
/// </param>
/// <param name="TeamId">The team chosen.</param>
public sealed record ChooseTeamRequest(TeamId? CurrentTeamId, TeamId TeamId);
