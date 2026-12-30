namespace PartyGame.Contracts;

/// <summary>
/// The answer of the hub to a <see cref="CreateTeamRequest"/> or a <see cref="RenameTeamRequest"/>. The team itself reaches
/// every client through the snapshots.
/// </summary>
/// <param name="Refusal">Why the name was refused, or <see langword="null"/> when the team has it.</param>
public sealed record NameTeamResult(NameTeamRefusal? Refusal);
