using PartyGame.Engine.Inputs;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Players;

/// <summary>
/// Removal of a player by the game master, in the lobby only: once a game is started, rounds and scores refer to every
/// player, who therefore stays registered until the game ends. The token and the reconnection code of the player are
/// forgotten with them, so that their phone registers again.
/// </summary>
internal static class Removal
{
    public static Transition Remove(GameState state, RemovePlayer remove)
    {
        if (state.Phase != GamePhase.Lobby)
        {
            return Transition.Rejected(state, RejectionReason.GameAlreadyStarted);
        }

        var player = state.Players.FirstOrDefault(p => p.Id == remove.PlayerId);
        if (player is null)
        {
            return Transition.Rejected(state, RejectionReason.PlayerUnknown);
        }

        var newState = state with
        {
            Players = state.Players.Remove(player),
            PlayerTokens = state.PlayerTokens.RemoveRange(state.PlayerTokens.Where(t => t.Value == player.Id).Select(t => t.Key)),
            ReconnectionCodes = state.ReconnectionCodes.Remove(player.Id),
        };
        return new Transition(newState, []);
    }
}
