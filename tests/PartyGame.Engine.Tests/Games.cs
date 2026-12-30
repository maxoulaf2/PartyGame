using System.Collections.Immutable;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.Modes;
using PartyGame.Engine.Packs;
using PartyGame.Engine.Projections;
using PartyGame.Engine.State;
using PartyGame.Engine.Tests.Rounds;
using PartyGame.Tests.Shared.Leaks;

namespace PartyGame.Engine.Tests;

/// <summary>
/// Builds the states, inputs and contexts that engine tests start from.
/// </summary>
internal static class Games
{
    public static readonly DateTimeOffset Now = new(2026, 10, 1, 20, 0, 0, TimeSpan.Zero);

    /// <summary>The modes of the tests: only <see cref="FakeMode"/>, registered for its own activities.</summary>
    public static readonly GameModes Modes = new([new FakeMode()]);

    public static readonly GameEngine Engine = new(Modes);

    public static readonly Snapshots Snapshots = new(Modes);

    public const string JoinAddress = "192.168.1.42";

    public const string OtherAddress = "10.0.0.2";

    /// <summary>A host on the Wi-Fi of the venue and on a wired network without gateway.</summary>
    public static readonly ImmutableArray<JoinAddressCandidate> JoinAddressCandidates =
        [new(JoinAddress, "Wi-Fi"), new(OtherAddress, "Ethernet")];

    /// <summary>Two activities played by <see cref="FakeMode"/>.</summary>
    public static readonly ImmutableArray<RoundDescriptor> TwoRounds =
        [new FakeRoundDescriptor { Title = "Échauffement" }, new FakeRoundDescriptor { Title = "Finale" }];

    public const string PackDirectory = "/srv/partygame/packs";

    /// <summary>The identifier of <see cref="Pack"/>, the only pack of <see cref="Catalog"/>.</summary>
    public const string PackId = "soiree";

    /// <summary>A pack of <see cref="TwoRounds"/>.</summary>
    public static readonly CatalogPack Pack = ValidPack(PackId, "Soirée test", TwoRounds);

    /// <summary>A catalog with a single valid pack, <see cref="Pack"/>, which a new game chooses at once.</summary>
    public static readonly PackCatalog Catalog = new(PackDirectory, [Pack]);

    /// <summary>
    /// What each viewer receives for a state, serialized as the hub does, the phones named by the nickname of their player.
    /// </summary>
    public static ProjectionSet Projected(GameState state) =>
        new(
            Snapshots.ForDisplay(state),
            Snapshots.ForGameMaster(state),
            [.. state.Players.Select(p => (p.Nickname, (object)Snapshots.ForPlayer(state, p)))],
            FakeJson.Options);

    public static GameState NewLobby() =>
        GameState.Create(new GameId(Guid.Parse("6f9619ff-8b86-d011-b42d-00cf4fc964ff")), JoinAddress, JoinAddressCandidates, Catalog, new Random(42));

    /// <summary>
    /// A valid pack of the given rounds, with the media files they reference, as the loading lists them.
    /// </summary>
    public static CatalogPack ValidPack(string id, string title, ImmutableArray<RoundDescriptor> rounds) =>
        new(id, title, rounds.Length, new PackDescriptor { FormatVersion = 1, Title = title, Rounds = rounds }, [])
        {
            Media = [.. rounds.OfType<FakeRoundDescriptor>().Select(round => round.Image).OfType<MediaPath>().Distinct()],
        };

    /// <summary>The image of the first round of <see cref="IllustratedPack"/>.</summary>
    public static readonly MediaPath Flag = new("images/drapeau-japon.png");

    /// <summary>The image of the second round of <see cref="IllustratedPack"/>.</summary>
    public static readonly MediaPath Monument = new("monuments/tour-eiffel.jpg");

    /// <summary>A pack of two rounds, each illustrated by an image of its own.</summary>
    public static CatalogPack IllustratedPack(string id = "illustre") =>
        ValidPack(
            id,
            "Soirée illustrée",
            [new FakeRoundDescriptor { Title = "Échauffement", Image = Flag }, new FakeRoundDescriptor { Title = "Finale", Image = Monument }]);

    /// <summary>
    /// A lobby with the given players, where <see cref="IllustratedPack"/> is chosen.
    /// </summary>
    public static GameState IllustratedLobbyWith(params string[] nicknames)
    {
        var pack = IllustratedPack();
        return Accepted(Accepted(LobbyWith(nicknames), Loaded(Pack, pack)), Select(pack.Id));
    }

    /// <summary>The music of the lobby of <see cref="SoundPack"/>.</summary>
    public static readonly MediaPath LobbyMusic = new("sons/attente-du-lobby.mp3");

    /// <summary>The jingle of the reveals of <see cref="SoundPack"/>.</summary>
    public static readonly MediaPath RevealJingle = new("sons/fanfare-revelation.mp3");

    /// <summary>The sound of a buzzer won of <see cref="SoundPack"/>.</summary>
    public static readonly MediaPath BuzzSound = new("sons/klaxon-du-buzz.mp3");

    /// <summary>A pack of <see cref="TwoRounds"/> with its own music of the lobby, jingle of the reveals and sound of the buzzer.</summary>
    public static CatalogPack SoundPack() =>
        new(
            "ambiance",
            "Soirée sonore",
            TwoRounds.Length,
            new PackDescriptor
            {
                FormatVersion = 1,
                Title = "Soirée sonore",
                Rounds = TwoRounds,
                Sounds = new PackSounds { Lobby = LobbyMusic, Reveal = RevealJingle, Buzz = BuzzSound },
            },
            [])
        {
            Media = [LobbyMusic, RevealJingle, BuzzSound],
        };

    /// <summary>
    /// A lobby with the given players, where <see cref="SoundPack"/> is chosen.
    /// </summary>
    public static GameState SoundLobbyWith(params string[] nicknames)
    {
        var pack = SoundPack();
        return Accepted(Accepted(LobbyWith(nicknames), Loaded(Pack, pack)), Select(pack.Id));
    }

    /// <summary>The animated image of the first slide of <see cref="SlidePack"/>.</summary>
    public static readonly MediaPath SlideImage = new("gags/chat-qui-rate-son-saut.gif");

    /// <summary>The video of the second slide of <see cref="SlidePack"/>.</summary>
    public static readonly MediaPath SlideVideo = new("gags/chute-a-velo.mp4");

    /// <summary>The caption of the first slide of <see cref="SlidePack"/>.</summary>
    public const string SlideCaption = "Le félin manque sa cible";

    /// <summary>The text of the third and last slide of the first round of <see cref="SlidePack"/>.</summary>
    public const string SlideJoke = "Pourquoi les plongeurs plongent-ils en arrière ?";

    /// <summary>The text of the slide of the second round of <see cref="SlidePack"/>.</summary>
    public const string SlideTeaser = "Silence, on tourne la page";

    /// <summary>
    /// A pack of two rounds: the first one after three slides, an animated image with a caption, a video and a text; the
    /// second one after a slide of text.
    /// </summary>
    public static CatalogPack SlidePack() =>
        ValidPack(
            "humour",
            "Soirée blagues",
            [
                new FakeRoundDescriptor
                {
                    Title = "Mise en jambes",
                    Slides = [new Slide { Image = SlideImage, Text = SlideCaption }, new Slide { Video = SlideVideo }, new Slide { Text = SlideJoke }],
                },
                new FakeRoundDescriptor { Title = "Grande finale", Slides = [new Slide { Text = SlideTeaser }] },
            ]) with
        {
            Media = [SlideImage, SlideVideo],
        };

    /// <summary>
    /// A lobby with the given players, where <see cref="SlidePack"/> is chosen.
    /// </summary>
    public static GameState SlideLobbyWith(params string[] nicknames)
    {
        var pack = SlidePack();
        return Accepted(Accepted(LobbyWith(nicknames), Loaded(Pack, pack)), Select(pack.Id));
    }

    /// <summary>The game master moves on from the slide shown before the round announced.</summary>
    public static NextSlide NextSlide(GameState state, bool skipRest = false) =>
        new(state.CurrentRound!.Id, state.CurrentRound.SlideIndex!.Value + 1, skipRest, Now);

    /// <summary>A pack with a missing media file and a question without correct choice.</summary>
    public static CatalogPack InvalidPack(string id, string title = "Pack cassé") =>
        new(
            id,
            title,
            RoundCount: 1,
            Descriptor: null,
            [
                new PackProblem(PackProblemCode.PackMediaMissing, PackDescriptor.FileName, "$.rounds[0].questions[0].image", ImmutableDictionary<string, string>.Empty.Add("media", "images/tour-eiffel.jpg")),
                new PackProblem(PackProblemCode.QuizCorrectChoiceMissing, PackDescriptor.FileName, "$.rounds[0].questions[1]", ImmutableDictionary<string, string>.Empty),
            ]);

    public static SelectPack Select(string packId) => new(packId, Now);

    public static PacksLoaded Loaded(params CatalogPack[] packs) => new(new PackCatalog(PackDirectory, [.. packs]));

    public static GameContext Context(int seed = 42) => new(Now, new Random(seed));

    public static JoinGame Join(string nickname, int player = 1) =>
        new(PlayerIdOf(player), new PlayerToken($"token-{player}"), nickname, Now, $"CODE{player:D2}");

    public static RenamePlayer Rename(int player, string nickname) => new(PlayerIdOf(player), nickname, Now);

    public static StartGame Start() => new(Now);

    public static ChooseAdvertisedAddress ChooseAddress(string address) => new(address, Now);

    public static PlayerRoundInput PlayerActs(GameState state, int player, string action) =>
        new(PlayerIdOf(player), NextClientSeq(state, player), new FakePlayerIntent(state.CurrentRound!.Id, action), Now);

    /// <summary>
    /// The number the phone of a player gives their next intent: one more than the last one the engine accepted from
    /// them, or 1 for a player the game does not know.
    /// </summary>
    public static long NextClientSeq(GameState state, int player) =>
        (state.Players.FirstOrDefault(p => p.Id == PlayerIdOf(player))?.LastClientSeq ?? 0) + 1;

    public static GameMasterRoundInput GameMasterActs(GameState state, string action) =>
        new(new FakeGameMasterIntent(state.CurrentRound!.Id, action), Now);

    public static NextRound NextRound(GameState state) => new(state.CurrentRound!.Id, Now);

    public static StartRound StartRound(GameState state) => new(state.CurrentRound!.Id, Now);

    /// <summary>
    /// The state once the game master asked for the next round, between two rounds, and started it after its introduction.
    /// </summary>
    public static GameState NextRoundStarted(GameState state)
    {
        var announced = SlidesSkipped(Accepted(state, NextRound(state), seed: 43));
        return Accepted(announced, StartRound(announced));
    }

    public static SkipRound SkipRound(GameState state) => new(state.CurrentRound!.Id, Now);

    public static ReturnToLobby ReturnToLobby(GameState state) => new(state.GameId, Now);

    public static PlayerId PlayerIdOf(int player) => new(new Guid(player, 0, 0, new byte[8]));

    /// <summary>When the game of <see cref="Pending"/> was saved, a few minutes before <see cref="Now"/>.</summary>
    public static readonly DateTimeOffset SavedAt = Now.AddMinutes(-3);

    /// <summary>
    /// The state of a restarted server that found <paramref name="saved"/>, waiting for the game master, with the given
    /// media files of its pack missing from the disk.
    /// </summary>
    public static GameState Pending(GameState saved, params MediaPath[] missing) =>
        GameState.CreateResumePending(
            new GameId(Guid.Parse("0b7c4a5e-5d3e-4b8a-9c3f-2a1d6e8f9b70")),
            JoinAddress,
            JoinAddressCandidates,
            Catalog,
            new Random(42),
            new PendingGame(saved, SavedAt, [.. missing]));

    public static ResumeSavedGame Resume(GameState pending) => new(pending.PendingGame!.Game.GameId, Now);

    public static DiscardSavedGame Discard(GameState pending) => new(pending.PendingGame!.Game.GameId, Now);

    /// <summary>
    /// A lobby with the given players, registered in order.
    /// </summary>
    public static GameState LobbyWith(params string[] nicknames)
    {
        var state = NewLobby();
        for (var i = 0; i < nicknames.Length; i++)
        {
            state = Engine.Handle(state, Join(nicknames[i], player: i + 1), Context()).State;
        }

        return state;
    }

    /// <summary>
    /// A game of <see cref="Pack"/> with the given players, in the given phase: the first round announced or in progress,
    /// between the two rounds, or finished.
    /// </summary>
    public static GameState InPhase(GamePhase phase, params string[] nicknames) => PlayedUpTo(phase, LobbyWith(nicknames));

    /// <summary>
    /// A game of <see cref="Pack"/> with the given players, its second and last round in progress.
    /// </summary>
    public static GameState InLastRound(params string[] nicknames)
    {
        return NextRoundStarted(InPhase(GamePhase.BetweenRounds, nicknames));
    }

    /// <summary>
    /// Plays a lobby whose selected pack has two rounds up to the given phase: the first round announced or in progress,
    /// between the two rounds, or finished. Waiting for a decision of the game master, the game found is in its first round.
    /// </summary>
    public static GameState PlayedUpTo(GamePhase phase, GameState lobby)
    {
        if (phase == GamePhase.Lobby)
        {
            return lobby;
        }

        if (phase == GamePhase.ResumePending)
        {
            return Pending(PlayedUpTo(GamePhase.Round, lobby));
        }

        var state = Accepted(lobby, Start());
        if (phase == GamePhase.RoundIntro)
        {
            return state;
        }

        state = SlidesSkipped(state);
        state = Accepted(state, StartRound(state));
        if (phase == GamePhase.Round)
        {
            return state;
        }

        state = Accepted(state, GameMasterActs(state, FakeGameMasterIntent.Finish));
        if (phase == GamePhase.BetweenRounds)
        {
            return state;
        }

        state = NextRoundStarted(state);
        return Accepted(state, GameMasterActs(state, FakeGameMasterIntent.Finish));
    }

    /// <summary>
    /// The state once the game master skipped the slides of the round announced, if it has some.
    /// </summary>
    public static GameState SlidesSkipped(GameState state) =>
        state.CurrentRound?.SlideIndex is null ? state : Accepted(state, NextSlide(state, skipRest: true));

    /// <summary>
    /// The state with the given scores, one per player in order of arrival, as the rounds played would have awarded them.
    /// </summary>
    public static GameState WithScores(GameState state, params int[] scores) =>
        state with { Players = [.. state.Players.Zip(scores, (player, score) => player with { Score = score })] };

    /// <summary>The name of the team at a position, from 1, among those of <see cref="InTeams"/>.</summary>
    public static string TeamNameOf(int team) => $"Équipe {(char)('A' + team - 1)}";

    public static TeamId TeamIdOf(int team) => new(new Guid(team, 1, 0, new byte[8]));

    /// <summary>
    /// The state with the teams needed to place each player, in order of arrival, in the one at the given position, from 1;
    /// 0 leaves the player without a team.
    /// </summary>
    public static GameState InTeams(GameState state, params int[] teams) =>
        state with
        {
            Teams = [.. Enumerable.Range(1, teams.Max()).Select(team => new Team(TeamIdOf(team), TeamNameOf(team), team - 1))],
            Players = [.. state.Players.Zip(teams, (player, team) => player with { TeamId = team == 0 ? null : TeamIdOf(team) })],
        };

    /// <summary>
    /// The images of a question of a pack, whether it gives one or several.
    /// </summary>
    public static ImmutableArray<MediaPath> ImagesOf(IIllustratedQuestion question) =>
        question.Image is { } image ? [image] : question.Images;

    /// <summary>
    /// The URLs of the images of the question in progress the TV screen does not show: all of them until the question
    /// shows, then all but the current one.
    /// </summary>
    public static IEnumerable<string> HiddenImageUrls(GameState state, IIllustratedQuestion question, int imageIndex, bool shown) =>
        ImagesOf(question).Where((_, index) => !shown || index != imageIndex).Select(state.Media.UrlOf);

    /// <summary>
    /// The state after an input the test expects to be accepted.
    /// </summary>
    /// <param name="state">The state to handle the input in.</param>
    /// <param name="input">The input.</param>
    /// <param name="seed">
    /// Seed of the context. The loop draws every round identifier from one generator: a test that starts a second round
    /// gives it another seed, so that it gets another identifier.
    /// </param>
    public static GameState Accepted(GameState state, GameInput input, int seed = 42)
    {
        var transition = Engine.Handle(state, input, Context(seed));
        Assert.Null(transition.Rejection);
        return transition.State;
    }
}
