using PartyGame.Engine.Inputs;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Lobby;

/// <summary>
/// The game master turns the music of the lobby and the jingles of the TV screen on or off. Allowed in every phase: it
/// changes nothing but what the TV screen plays.
/// </summary>
internal static class AmbientSoundSetting
{
    public static Transition Set(GameState state, SetAmbientSound set) =>
        state.AmbientSound == set.Enabled
            ? Transition.Unchanged(state)
            : new Transition(state with { AmbientSound = set.Enabled }, []);
}
