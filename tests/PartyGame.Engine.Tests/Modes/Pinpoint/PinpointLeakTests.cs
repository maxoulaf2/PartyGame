using PartyGame.Contracts.Packs;
using PartyGame.Engine.Modes.Pinpoint;
using PartyGame.Engine.State;
using PartyGame.Tests.Shared.Leaks;
using static PartyGame.Engine.Tests.Modes.Pinpoint.PinpointGames;

namespace PartyGame.Engine.Tests.Modes.Pinpoint;

/// <summary>
/// What the views of a pinpoint round may show to each viewer: the target to the game master only until the reveal, the
/// marker of a player to nobody but them and the game master until the reveal, then still to no other phone, the image only
/// once the game master shows it, the clue then to the TV screen only, the paths of the images to nobody.
/// </summary>
public sealed class PinpointLeakTests
{
    private static readonly LeakSuite<GameState, PinpointPhase> _suite = new()
    {
        PhaseOf = state => RoundOf(state).Phase,
        Project = Projected,
        Scenarios =
        [
            ("first question", Started()),
            ("image shown", Observing(Started())),
            ("clue shown", Answering(Started())),
            ("some markers", Answering(Started(), (2, 11, 12), (1, 13, 14))),
            ("marker not confirmed", Moved(13)),
            ("player joined during the answers", Accepted(Answering(Started(), (1, 13, 14)), Games.Join("Tom", player: 4))),
            ("locked", Locked(Started(), (1, 13, 14))),
            ("locked without marker", Locked(Started())),
            ("revealed", Revealed(Started(), (1, 13, 14), (3, 60, 61))),
            ("revealed without marker", Revealed(Started())),
            ("second question", Accepted(Started(), Skip(Started()))),
        ],
        SecretsOf = SecretsOf,
        Pairs =
        [
            TargetPair("target, presented", state => state),
            TargetPair("target, image shown", Observing),
            TargetPair("target, clue shown", state => Answering(state, (1, 13, 14))),
            TargetPair("target, locked", state => Locked(state, (1, 13, 14), (2, 60, 61))),

            new SecretPair<GameState>("marker of Zoé, not confirmed", Moved(13), Moved(80), Audience.AllButGameMasterAnd("Zoé")),
            MarkerPair("marker of Zoé, confirmed", Answering, Audience.AllButGameMasterAnd("Zoé")),
            MarkerPair("marker of Zoé, locked", Locked, Audience.AllButGameMasterAnd("Zoé")),
            MarkerPair("marker of Zoé, revealed", Revealed, Audience.OtherPlayersThan("Zoé")),

            // The TV screen counts the markers confirmed, the other phones know nothing of them, nor does anyone of the
            // others.
            new SecretPair<GameState>("whether Zoé confirmed", Answering(Started(), (1, 13, 14)), Answering(Started()), Audience.OtherPlayersThan("Zoé")),
            new SecretPair<GameState>("whether Zoé put a marker", Moved(13), Answering(Started()), Audience.AllButGameMasterAnd("Zoé")),
        ],
    };

    [Fact]
    public void PinpointViews_EveryPhase_IsCoveredForEachRole() => _suite.AssertEveryPhaseIsCovered();

    [Fact]
    public void PinpointViews_AnyScenario_ShowNoSecretToWhomItIsHiddenFrom() => _suite.AssertNoSecretIsShown();

    [Fact]
    public void PinpointViews_WithoutTheSecrets_LookTheSameToWhomTheyAreHiddenFrom() => _suite.AssertPairsLookTheSame();

    private static GameState Started() => StartedWith(MapQuestion);

    private static GameState StartedWith(PinpointQuestion first) => PinpointGames.Started(Round(first, PortraitQuestion), "Zoé", "Max", "Léa");

    /// <summary>Zoé put her marker without confirming it.</summary>
    private static GameState Moved(double x)
    {
        var state = Answering(Started());
        return Accepted(state, Place(state, 1, x, 14, confirmed: false));
    }

    private static SecretPair<GameState> TargetPair(string name, Func<GameState, GameState> play) =>
        new(
            name,
            play(Started()),
            play(StartedWith(MapQuestion with { Target = new PinpointTarget { X = 5, Y = 95, Radius = 3 } })),
            Audience.AllButGameMaster);

    // The marker of Zoé moves around the target, as far from it, so that her points stay the same.
    private static SecretPair<GameState> MarkerPair(
        string name, Func<GameState, (int, double, double)[], GameState> play, Audience hiddenFrom) =>
        new(name, play(Started(), [(1, 40, 50), (2, 52, 50)]), play(Started(), [(1, 60, 50), (2, 52, 50)]), hiddenFrom);

    private static IEnumerable<Secret> SecretsOf(GameState state)
    {
        var round = RoundOf(state);

        // The phones never tell the clue: the players read it on the TV screen.
        var clueShown = round.Phase is not (PinpointPhase.Presentation or PinpointPhase.Observing);
        yield return new Secret(round.Question.Text, clueShown ? Audience.Players : Audience.AllButGameMaster);
        foreach (var player in state.Players)
        {
            yield return new Secret(player.Nickname, Audience.OtherPlayersThan(player.Nickname));
            yield return new Secret(player.Id.Value.ToString(), Audience.OtherPlayersThan(player.Nickname));
        }

        if (round.Phase == PinpointPhase.Presentation)
        {
            yield return new Secret(state.Media.UrlOf(round.Question.Image), Audience.AllButGameMaster);
        }

        foreach (var question in round.Descriptor.Questions.Skip(round.QuestionNumber))
        {
            yield return new Secret(question.Text, Audience.AllButGameMaster);
            yield return new Secret(state.Media.UrlOf(question.Image), Audience.AllButGameMaster);
        }

        // An image is named after what it shows, which may be the answer.
        foreach (var path in state.Media.Files.Values.Select(m => m.Value))
        {
            yield return new Secret(path, Audience.Everyone);
            yield return new Secret(Path.GetFileNameWithoutExtension(path), Audience.Everyone);
        }
    }
}
