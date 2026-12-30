using System.Collections.Immutable;
using PartyGame.Contracts.Packs;
using PartyGame.Contracts.Serialization;
using PartyGame.Contracts.Top;
using PartyGame.Engine.Inputs;
using PartyGame.Engine.Modes;
using PartyGame.Engine.Modes.Top;
using PartyGame.Engine.Packs;
using PartyGame.Engine.Projections;
using PartyGame.Engine.State;
using PartyGame.Tests.Shared.Leaks;
using EngineBuzzer = PartyGame.Engine.Modes.Common.Buzzer;

namespace PartyGame.Engine.Tests.Modes.Top;

/// <summary>
/// Builds the top rounds and the games that play them, with the real top mode.
/// </summary>
internal static class TopGames
{
    public static readonly TopMode Mode = new();

    public static readonly GameModes Modes = new([Mode]);

    public static readonly GameEngine Engine = new(Modes);

    public static readonly Snapshots Snapshots = new(Modes);

    public const string PackId = "top";

    /// <summary>The image of <see cref="IllustratedQuestion"/>, named after its first answer as an author would.</summary>
    public static readonly MediaPath Poster = new("images/affiche-titanic.png");

    /// <summary>Four answers: with the default points and bonus, they earn 500, 400, 300 and 200.</summary>
    public static TopQuestion FilmQuestion { get; } =
        new() { Text = "Les films ayant fait le plus d'entrées en France", Answers = ["Titanic", "Bienvenue chez les Ch'tis", "Intouchables", "Avatar"] };

    public static TopQuestion IllustratedQuestion { get; } =
        new() { Text = "Les plus grands succès de James Cameron", Answers = ["Avatar", "Titanic"], Image = Poster };

    /// <summary>A question that comes after the others: no screen but the console may show it before its turn.</summary>
    public static TopQuestion LastQuestion { get; } =
        new() { Text = "Les pays les plus peuplés", Answers = ["Inde", "Chine", "États-Unis"] };

    /// <summary>A question illustrated by three images, which the game master shows one at a time.</summary>
    public static TopQuestion ManyImagesQuestion { get; } =
        IllustratedQuestion with { Text = "Quel est ce monument ?", Image = null, Images = [new("images/indice-loin.png"), new("images/indice-moyen.png"), new("images/indice-proche.png")] };

    public static TopRoundDescriptor Round(params TopQuestion[] questions) =>
        new() { Title = "Le top", Questions = [.. questions] };

    /// <summary>
    /// A game of a pack of the given round, with the given players, registered in order, whose round has just started.
    /// </summary>
    public static GameState Started(TopRoundDescriptor round, params string[] nicknames)
    {
        ImmutableArray<RoundDescriptor> descriptors = [round];
        var pack = new CatalogPack(PackId, "Soirée top", 1, new PackDescriptor { FormatVersion = 1, Title = "Soirée top", Rounds = descriptors }, [])
        {
            Media = [.. round.Questions.SelectMany(q => Games.ImagesOf(q)).Distinct()],
        };
        var lobby = Games.Accepted(Games.Accepted(Games.LobbyWith(nicknames), Games.Loaded(pack)), Games.Select(PackId));
        var announced = Accepted(lobby, Games.Start());
        return Accepted(announced, Games.StartRound(announced));
    }

    /// <summary>
    /// The state after an input the test expects the top mode to accept.
    /// </summary>
    public static GameState Accepted(GameState state, GameInput input, GameContext? context = null) =>
        Handled(state, input, context).State;

    /// <summary>
    /// The transition of an input the test expects the top mode to accept.
    /// </summary>
    public static Transition Handled(GameState state, GameInput input, GameContext? context = null)
    {
        var transition = Engine.Handle(state, input, context ?? Games.Context());
        Assert.Null(transition.Rejection);
        return transition;
    }

    /// <summary>
    /// The same game, its round in progress on another question, as if the questions before it were played.
    /// </summary>
    public static GameState AtQuestion(GameState state, int questionIndex) =>
        state with { CurrentRound = state.CurrentRound! with { State = new TopRound(RoundOf(state).Descriptor, questionIndex) } };

    /// <summary>The game master asks the question in progress.</summary>
    public static GameMasterRoundInput AskQuestion(GameState state, int? questionNumber = null) =>
        new(new TopAskQuestion(state.CurrentRound!.Id, questionNumber ?? RoundOf(state).QuestionNumber), Games.Now);

    /// <summary>
    /// The game master judges the answer of the player who has the hand on the current opening: the answer at
    /// <paramref name="rank"/>, or none of the ranking.
    /// </summary>
    public static GameMasterRoundInput Judge(GameState state, int? rank, int? opening = null, int? questionNumber = null) =>
        new(
            new TopJudge(
                state.CurrentRound!.Id,
                questionNumber ?? RoundOf(state).QuestionNumber,
                opening ?? RoundOf(state).Buzzer.Opening,
                rank),
            Games.Now);

    /// <summary>The game master reveals the answers of the question in progress nobody found.</summary>
    public static GameMasterRoundInput RevealAnswers(GameState state, int? questionNumber = null) =>
        new(new TopRevealAnswers(state.CurrentRound!.Id, questionNumber ?? RoundOf(state).QuestionNumber), Games.Now);

    /// <summary>The game master moves on from the question in progress, once revealed.</summary>
    public static GameMasterRoundInput NextQuestion(GameState state, int? questionNumber = null) =>
        new(new TopNextQuestion(state.CurrentRound!.Id, questionNumber ?? RoundOf(state).QuestionNumber), Games.Now);

    /// <summary>The game master skips the question in progress.</summary>
    public static GameMasterRoundInput SkipQuestion(GameState state, int? questionNumber = null) =>
        new(new TopSkipQuestion(state.CurrentRound!.Id, questionNumber ?? RoundOf(state).QuestionNumber), Games.Now);

    /// <summary>
    /// A player buzzes on the current opening of the question in progress, pressed at the given time, by default at
    /// <see cref="Games.Now"/>, and received at once unless told otherwise.
    /// </summary>
    public static PlayerRoundInput Buzz(
        GameState state,
        int player,
        DateTimeOffset? pressedAt = null,
        DateTimeOffset? receivedAt = null,
        int? questionNumber = null,
        int? opening = null) =>
        new(
            Games.PlayerIdOf(player),
            Games.NextClientSeq(state, player),
            new TopBuzz(
                state.CurrentRound!.Id,
                questionNumber ?? RoundOf(state).QuestionNumber,
                opening ?? RoundOf(state).Buzzer.Opening,
                (pressedAt ?? Games.Now).ToUnixTimeMilliseconds()),
            receivedAt ?? pressedAt ?? Games.Now);

    /// <summary>The arbitration window of the buzzer in progress ends.</summary>
    public static TimerElapsed ArbitrationElapsed(GameState state) =>
        new(EngineBuzzer.ArbitrationTimer, RoundOf(state).Buzzer.ArbitrateAt!.Value) { RoundId = state.CurrentRound!.Id };

    /// <summary>The same game, its question in progress asked: the buzzer is open.</summary>
    public static GameState Asked(GameState state) => Accepted(state, AskQuestion(state));

    /// <summary>
    /// The same game, its question asked if it was not, then buzzed by the given players in this order, each pressed the given
    /// number of milliseconds after the current opening: the arbitration window runs.
    /// </summary>
    public static GameState Buzzed(GameState state, params (int Player, int PressedAfter)[] buzzes)
    {
        if (RoundOf(state).Phase == TopPhase.Ready)
        {
            state = Asked(state);
        }

        foreach (var (player, pressedAfter) in buzzes)
        {
            state = Accepted(state, Buzz(state, player, Games.Now.AddMilliseconds(pressedAfter)));
        }

        return state;
    }

    /// <summary>
    /// The same game, buzzed as <see cref="Buzzed"/> does, then arbitrated: the earliest press has the hand.
    /// </summary>
    public static GameState Answering(GameState state, params (int Player, int PressedAfter)[] buzzes)
    {
        state = Buzzed(state, buzzes);
        return Accepted(state, ArbitrationElapsed(state));
    }

    /// <summary>
    /// The same game, its question asked if it was not, then for each given player in turn: they buzz alone, and the game
    /// master judges their answer, at the given rank or none of the ranking.
    /// </summary>
    public static GameState Played(GameState state, params (int Player, int? Rank)[] answers)
    {
        if (RoundOf(state).Phase == TopPhase.Ready)
        {
            state = Asked(state);
        }

        foreach (var (player, rank) in answers)
        {
            state = Accepted(state, Buzz(state, player));
            state = Accepted(state, ArbitrationElapsed(state));
            state = Accepted(state, Judge(state, rank));
        }

        return state;
    }

    /// <summary>The game master shows another image of the question in progress on the TV screen.</summary>
    public static GameMasterRoundInput ShowImage(GameState state, int imageNumber, int? questionNumber = null, bool fullScreen = false) =>
        new(new TopShowImage(state.CurrentRound!.Id, questionNumber ?? RoundOf(state).QuestionNumber, imageNumber, fullScreen), Games.Now);

    /// <summary>
    /// The round in progress of a top game.
    /// </summary>
    public static TopRound RoundOf(GameState state) => Assert.IsType<TopRound>(state.CurrentRound?.State);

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
