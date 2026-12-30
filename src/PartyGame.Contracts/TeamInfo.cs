using System.Collections.Immutable;

namespace PartyGame.Contracts;

/// <summary>
/// A team as the screens list it, for the players to choose theirs and for everybody to see who plays with whom.
/// </summary>
/// <param name="Id">Identifier of the team, which lets a client follow it through a rename.</param>
/// <param name="Name">Name of the team, to show as plain text.</param>
/// <param name="Color">
/// The colour of the team, from 0, which no other team has. Never the only way to tell teams apart: the name always shows.
/// </param>
/// <param name="Members">The nicknames of its players, in order of arrival.</param>
/// <param name="Multiplier">
/// What the points of its players are multiplied by for the team in the modes where everybody answers, rounded to two
/// decimals: above 1 for a team smaller than the largest one.
/// </param>
public sealed record TeamInfo(TeamId Id, string Name, int Color, ImmutableArray<string> Members, double Multiplier);
