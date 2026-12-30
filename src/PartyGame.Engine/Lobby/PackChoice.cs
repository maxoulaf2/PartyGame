using PartyGame.Engine.Inputs;
using PartyGame.Engine.Packs;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Lobby;

/// <summary>
/// Choice of the pack by the game master, and reload of the packs, in the lobby only: once the game is started, its pack is
/// fixed, and nothing that happens to the files can reach it.
/// </summary>
internal static class PackChoice
{
    public static Transition Select(GameState state, SelectPack select, GameContext context)
    {
        if (state.Phase != GamePhase.Lobby)
        {
            return Transition.Rejected(state, RejectionReason.GameAlreadyStarted);
        }

        if (state.Catalog.Find(select.PackId) is not { } pack)
        {
            return Transition.Rejected(state, RejectionReason.PackUnknown);
        }

        if (!pack.IsValid)
        {
            return Transition.Rejected(state, RejectionReason.PackInvalid);
        }

        if (string.Equals(state.SelectedPackId, pack.Id, StringComparison.Ordinal))
        {
            return Transition.Unchanged(state);
        }

        return new Transition(WithLobbyMusic(state with { SelectedPackId = pack.Id }, context.Random), []);
    }

    public static Transition Load(GameState state, PacksLoaded loaded, GameContext context)
    {
        if (state.Phase != GamePhase.Lobby)
        {
            return Transition.Rejected(state, RejectionReason.GameAlreadyStarted);
        }

        return new Transition(WithCatalog(state, loaded.Catalog, context.Random), []);
    }

    /// <summary>
    /// Replaces the catalog. The selection is kept while its pack is still there and valid, and cancelled otherwise. With
    /// no selection, a single valid pack is chosen at once: the game master has nothing to choose. The music of
    /// the lobby of the pack chosen gets an identifier drawn from <c>random</c>.
    /// </summary>
    /// <remarks>
    /// A cancelled selection is never replaced by another pack, even a single valid one: the game would not play the pack
    /// the game master chose without them noticing. The media files of <c>global.json</c> get theirs too,
    /// and an introduction in progress starts over with its new slides, or ends when there are none left.
    /// </remarks>
    public static GameState WithCatalog(GameState state, PackCatalog catalog, Random random)
    {
        string? selected;
        if (state.SelectedPackId is { } previous)
        {
            selected = catalog.Find(previous) is { IsValid: true } ? previous : null;
        }
        else
        {
            var valid = catalog.Packs.Where(pack => pack.IsValid).Take(2).ToList();
            selected = valid is [var single] ? single.Id : null;
        }

        return WithLobbyMusic(
            state with
            {
                Catalog = catalog,
                SelectedPackId = selected,
                GlobalMedia = PackMedia.Draw(catalog.Global.Media, random),
                IntroSlideIndex = state.IntroSlideIndex is null || catalog.Global.Intro.IsEmpty ? null : 0,
            },
            random);
    }

    /// <summary>
    /// The media files of the lobby: the music of the pack chosen, if it defines one, under an identifier drawn as for a
    /// game, so that the TV screen plays it before the game starts. The start of the game draws them all again.
    /// </summary>
    public static GameState WithLobbyMusic(GameState state, Random random) =>
        state with
        {
            Media = state.SelectedPackId is { } packId && state.Catalog.Find(packId)?.Descriptor?.Sounds?.Lobby is { } music
                ? PackMedia.Draw([music], random)
                : PackMedia.Empty,
        };
}
