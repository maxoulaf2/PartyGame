using System.Collections.Immutable;
using PartyGame.Contracts.Packs;
using PartyGame.Contracts.Pinpoint;
using PartyGame.Contracts.Serialization;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.Modes;
using PartyGame.Engine.Modes.Pinpoint;
using PartyGame.Engine.Projections;
using PartyGame.Engine.State;
using PartyGame.Tests.Shared.Leaks;

namespace PartyGame.Engine.Tests.Modes.Pinpoint;

/// <summary>
/// Builds the pinpoint rounds and the games that play them, with the real mode.
/// </summary>
internal static class PinpointGames
{
    public static readonly PinpointMode Mode = new();

    public static readonly GameModes Modes = new([Mode]);

    public static readonly GameEngine Engine = new(Modes);

    public static readonly Snapshots Snapshots = new(Modes);

    public const string PackId = "pinpoint";

    /// <summary>The images, named after what they show as an author would: the map is twice as wide as high.</summary>
    public static readonly MediaPath Map = new("images/carte-italie.png");

    public static readonly MediaPath Portrait = new("images/portrait-joconde.png");

    public static PinpointQuestion MapQuestion { get; } = new()
    {
        Text = "Où est Rome ?",
        Image = Map,
        Target = new PinpointTarget { X = 50, Y = 50 },
    };

    public static PinpointQuestion PortraitQuestion { get; } = new()
    {
        Text = "Où sont ses mains ?",
        Image = Portrait,
        Target = new PinpointTarget { X = 40, Y = 80, Radius = 5 },
        AnswerSeconds = 15,
    };

    public static PinpointRoundDescriptor Round(params PinpointQuestion[] questions) => new() { Title = "Où est-ce ?", Questions = [.. questions] };

    /// <summary>
    /// A game of a pack of a single round, with the given players, whose round has just started.
    /// </summary>
    public static GameState Started(PinpointRoundDescriptor round, params string[] nicknames)
    {
        var pack = Games.ValidPack(PackId, "Soirée pointage", [round]) with
        {
            Media = [.. round.Questions.Select(question => question.Image).Distinct()],
            ImageRatios = ImmutableDictionary<MediaPath, double>.Empty.Add(Map, 2).Add(Portrait, 0.5),
        };
        var lobby = Games.Accepted(Games.Accepted(Games.LobbyWith(nicknames), Games.Loaded(pack)), Games.Select(PackId));
        var announced = Accepted(lobby, Games.Start());
        return Accepted(announced, Games.StartRound(announced));
    }

    /// <summary>
    /// The state after an input the test expects the mode to accept.
    /// </summary>
    public static GameState Accepted(GameState state, GameInput input)
    {
        var transition = Engine.Handle(state, input, Games.Context());
        Assert.Null(transition.Rejection);
        return transition.State;
    }

    public static GameMasterRoundInput ShowImage(GameState state, int? questionNumber = null) =>
        new(new PinpointShowImage(state.CurrentRound!.Id, questionNumber ?? RoundOf(state).QuestionNumber), Games.Now);

    public static GameMasterRoundInput ShowClue(GameState state, int? questionNumber = null) =>
        new(new PinpointShowClue(state.CurrentRound!.Id, questionNumber ?? RoundOf(state).QuestionNumber), Games.Now);

    public static GameMasterRoundInput Reveal(GameState state, int? questionNumber = null) =>
        new(new PinpointRevealTarget(state.CurrentRound!.Id, questionNumber ?? RoundOf(state).QuestionNumber), Games.Now);

    public static GameMasterRoundInput Next(GameState state, int? questionNumber = null) =>
        new(new PinpointNextQuestion(state.CurrentRound!.Id, questionNumber ?? RoundOf(state).QuestionNumber), Games.Now);

    public static GameMasterRoundInput Skip(GameState state, int? questionNumber = null) =>
        new(new PinpointSkipQuestion(state.CurrentRound!.Id, questionNumber ?? RoundOf(state).QuestionNumber), Games.Now);

    /// <summary>A player puts their marker, received by the hub at <paramref name="receivedAt"/>.</summary>
    public static PlayerRoundInput Place(
        GameState state, int player, double x, double y, bool confirmed = true, DateTimeOffset? receivedAt = null, int? questionNumber = null) =>
        new(
            Games.PlayerIdOf(player),
            Games.NextClientSeq(state, player),
            new PinpointPlaceMarker(state.CurrentRound!.Id, questionNumber ?? RoundOf(state).QuestionNumber, x, y, confirmed),
            receivedAt ?? Games.Now);

    /// <summary>The timer that locks the markers elapses, when it was due.</summary>
    public static TimerElapsed TimerElapsed(GameState state, DateTimeOffset? dueAt = null) =>
        new(PinpointMode.AnswersTimer, dueAt ?? RoundOf(state).AnswersCloseAt!.Value) { RoundId = state.CurrentRound!.Id };

    /// <summary>The same game, the image of its question in progress shown.</summary>
    public static GameState Observing(GameState state) => Accepted(state, ShowImage(state));

    /// <summary>The same game, its clue shown, then the given markers confirmed, in this order.</summary>
    public static GameState Answering(GameState state, params (int Player, double X, double Y)[] markers)
    {
        state = Observing(state);
        state = Accepted(state, ShowClue(state));
        return markers.Aggregate(state, (s, marker) => Accepted(s, Place(s, marker.Player, marker.X, marker.Y)));
    }

    /// <summary>The same game, its markers locked: already, once every participant confirmed theirs, or else by the end of the countdown.</summary>
    public static GameState Locked(GameState state, params (int Player, double X, double Y)[] markers)
    {
        state = Answering(state, markers);
        return RoundOf(state).Phase == PinpointPhase.Answering ? Accepted(state, TimerElapsed(state)) : state;
    }

    /// <summary>The same game, its question in progress revealed with the given markers.</summary>
    public static GameState Revealed(GameState state, params (int Player, double X, double Y)[] markers)
    {
        state = Locked(state, markers);
        return Accepted(state, Reveal(state));
    }

    public static PinpointRound RoundOf(GameState state) => Assert.IsType<PinpointRound>(state.CurrentRound?.State);

    public static PinpointPlayerView PlayerView(GameState state, int player) =>
        Assert.IsType<PinpointPlayerView>(Snapshots.ForPlayer(state, state.Players.Single(p => p.Id == Games.PlayerIdOf(player))).RoundView);

    public static PinpointDisplayView DisplayView(GameState state) => Assert.IsType<PinpointDisplayView>(Snapshots.ForDisplay(state).RoundView);

    public static PinpointGameMasterView GameMasterView(GameState state) => Assert.IsType<PinpointGameMasterView>(Snapshots.ForGameMaster(state).RoundView);

    /// <summary>
    /// What each viewer receives for a state, serialized as the hub does, the phones named by the nickname of their player.
    /// </summary>
    public static ProjectionSet Projected(GameState state) =>
        new(
            Snapshots.ForDisplay(state),
            Snapshots.ForGameMaster(state),
            [.. state.Players.Select(p => (p.Nickname, (object)Snapshots.ForPlayer(state, p)))],
            ContractJsonOptions.Default);
}
