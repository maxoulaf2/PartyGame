using PartyGame.Contracts;

namespace PartyGame.Engine.State;

/// <summary>
/// A team of the game. Its players are those whose <see cref="Player.TeamId"/> names it.
/// </summary>
/// <param name="Id">Identifier of the team.</param>
/// <param name="Name">Name shown to everybody, already normalized by <see cref="Players.NicknameRules"/>.</param>
/// <param name="Color">The colour of the team, from 0, which no other team has.</param>
/// <param name="PreviousRank">
/// The rank of the team in the ranking shown after the round before the current one, or <see langword="null"/>.
/// </param>
public sealed record Team(TeamId Id, string Name, int Color, int? PreviousRank = null);
