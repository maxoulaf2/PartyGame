using PartyGame.Engine.Inputs;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Lobby;

/// <summary>
/// The slides of <c>global.json</c> the TV screen shows before the lobby, from the start of the server, one after the other
/// at the request of the game master. The game is in the lobby meanwhile: the phones register, and the game master
/// prepares the evening, but neither starts the game nor previews a pack.
/// </summary>
internal static class Introduction
{
    public static Transition Next(GameState state, NextIntroSlide next)
    {
        if (state is not { Phase: GamePhase.Lobby, IntroSlideIndex: { } index })
        {
            return Transition.Rejected(state, RejectionReason.NoSlideShown);
        }

        if (next.SlideNumber != index + 1)
        {
            return Transition.Rejected(state, RejectionReason.SlideMismatch);
        }

        var isOver = next.SkipRest || index + 1 >= state.Catalog.Global.Intro.Length;
        return new Transition(state with { IntroSlideIndex = isOver ? null : index + 1 }, []);
    }

    public static Transition Replay(GameState state)
    {
        if (state.Phase != GamePhase.Lobby)
        {
            return Transition.Rejected(state, RejectionReason.GameAlreadyStarted);
        }

        if (state.IntroSlideIndex is not null)
        {
            return Transition.Rejected(state, RejectionReason.IntroInProgress);
        }

        return state.Catalog.Global.Intro.IsEmpty
            ? Transition.Rejected(state, RejectionReason.IntroMissing)
            : new Transition(state with { IntroSlideIndex = 0, Preview = null }, []);
    }
}
