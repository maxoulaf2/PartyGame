using PartyGame.Contracts;

namespace PartyGame.Engine.Inputs;

/// <summary>
/// A player chooses their team. The hub takes the player from the session of the connection.
/// </summary>
/// <param name="PlayerId">The player who chooses.</param>
/// <param name="CurrentTeamId">The team their phone showed as theirs: the choice is obsolete once it is another.</param>
/// <param name="TeamId">The team chosen.</param>
/// <param name="ReceivedAt">Server time at which the hub received the intent.</param>
public sealed record ChooseTeam(PlayerId PlayerId, TeamId? CurrentTeamId, TeamId TeamId, DateTimeOffset ReceivedAt) : Intent(ReceivedAt);
