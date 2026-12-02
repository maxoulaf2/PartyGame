namespace PartyGame.Contracts;

/// <summary>
/// The game master removes a player from the lobby, such as a duplicate registration or a guest who left. The phone of
/// the player returns to the registration form.
/// </summary>
/// <param name="PlayerId">The player to remove.</param>
public sealed record RemovePlayerRequest(PlayerId PlayerId);
