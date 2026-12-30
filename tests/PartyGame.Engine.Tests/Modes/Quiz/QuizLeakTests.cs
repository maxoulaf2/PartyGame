using System.Collections.Immutable;
using PartyGame.Contracts.Packs;
using PartyGame.Contracts.Quiz;
using PartyGame.Engine.Modes.Quiz;
using PartyGame.Engine.State;
using PartyGame.Tests.Shared.Leaks;

namespace PartyGame.Engine.Tests.Modes.Quiz;

/// <summary>
/// What the views of a quiz round may show to each viewer: the correct answer and the choices of the players to the game
/// master only before the reveal, the choice of a player never to the other phones, no score before the reveal, the
/// questions as they come, and each part of a question only once the game master shows it, a skipped question to nobody
/// once the round moved on, the paths of the images to nobody.
/// </summary>
public sealed class QuizLeakTests
{
    private static readonly string[] _players = ["Zoé", "Max", "Léa"];

    private static readonly ImmutableArray<QuizRoundDescriptor> _rounds =
        [QuizGames.Round(QuizGames.CapitalQuestion, QuizGames.IllustratedQuestion, QuizGames.LastQuestion)];

    private static readonly ImmutableArray<QuizRoundDescriptor> _shuffled = [_rounds[0] with { ShuffleChoices = true }];

    private static readonly ImmutableArray<QuizRoundDescriptor> _fast = [_rounds[0] with { SpeedBonus = 500 }];

    private static readonly LeakSuite<GameState, QuizPhase> _suite = new()
    {
        PhaseOf = state => QuizGames.RoundOf(state).Phase,
        Project = QuizGames.Projected,
        Scenarios =
        [
            ("first question", QuizGames.Started(_rounds, _players)),
            ("shuffled choices", QuizGames.Started(_shuffled, _players)),
            ("illustrated question", QuizGames.AtQuestion(QuizGames.Started(_rounds, _players), 1)),
            ("question shown, its choices hidden", QuizGames.Shown(QuizGames.Started(_rounds, _players), choiceCount: 0)),
            ("illustrated question shown", QuizGames.Shown(QuizGames.AtQuestion(QuizGames.Started(_rounds, _players), 1), choiceCount: 0)),
            ("shuffled choices partly shown", QuizGames.Shown(QuizGames.Started(_shuffled, _players), choiceCount: 2)),
            ("every choice shown", QuizGames.Shown(QuizGames.Started(_rounds, _players))),
            ("first choice shown, answers open", QuizGames.Shown(QuizGames.Started(_shuffled, _players), choiceCount: 1)),
            ("answers given while the choices show", Showing(QuizGames.Started(_shuffled, _players), (2, QuizChoiceLetter.B), (1, QuizChoiceLetter.A))),
            ("everybody answered while the choices show", Showing(QuizGames.Started(_rounds, _players), (1, QuizChoiceLetter.A), (2, QuizChoiceLetter.A), (3, QuizChoiceLetter.B))),
            ("player joined once the first choice showed", QuizGames.Accepted(QuizGames.Shown(QuizGames.Started(_rounds, ["Zoé", "Max"]), choiceCount: 1), Games.Join("Léa", player: 3))),
            ("locked without countdown", QuizGames.Shown(Showing(QuizGames.Started(_shuffled, _players), (1, QuizChoiceLetter.A), (2, QuizChoiceLetter.B), (3, QuizChoiceLetter.B)))),
            ("last question", QuizGames.AtQuestion(QuizGames.Started(_rounds, _players), 2)),
            ("player joined during the presentation", QuizGames.Accepted(QuizGames.Started(_rounds, ["Zoé", "Max"]), Games.Join("Léa", player: 3))),
            ("countdown just started", QuizGames.Answering(QuizGames.Started(_rounds, _players))),
            ("some answers", QuizGames.Answering(QuizGames.Started(_shuffled, _players), (2, QuizChoiceLetter.C), (1, QuizChoiceLetter.A))),
            ("locked once everybody answered", QuizGames.Answering(QuizGames.Started(_rounds, _players), (1, QuizChoiceLetter.A), (2, QuizChoiceLetter.A), (3, QuizChoiceLetter.D))),
            ("player joined during the answers", QuizGames.Accepted(QuizGames.Answering(QuizGames.Started(_rounds, ["Zoé", "Max"]), (1, QuizChoiceLetter.B)), Games.Join("Léa", player: 3))),
            ("locked without answer", QuizGames.Locked(QuizGames.Started(_rounds, _players))),
            ("locked with answers", QuizGames.Locked(QuizGames.Started(_rounds, _players), (3, QuizChoiceLetter.B), (1, QuizChoiceLetter.C))),
            ("revealed without answer", QuizGames.Revealed(QuizGames.Started(_rounds, _players))),
            ("revealed with answers", QuizGames.Revealed(QuizGames.Started(_shuffled, _players), (1, QuizChoiceLetter.B), (3, QuizChoiceLetter.D))),
            ("revealed to a player who joined during the answers", RevealedAfterLateJoin()),
            ("revealed with a speed bonus", QuizGames.Revealed(QuizGames.Started(_fast, _players), (1, QuizChoiceLetter.A), (2, QuizChoiceLetter.B))),
            ("second question, after a revealed one", Next(QuizGames.Revealed(QuizGames.Started(_shuffled, _players), (1, QuizChoiceLetter.A)))),
            ("second question, after a skipped one", Skip(QuizGames.Locked(QuizGames.Started(_rounds, _players), (1, QuizChoiceLetter.A), (2, QuizChoiceLetter.B)))),
            ("second question locked, after scores", QuizGames.Locked(Next(QuizGames.Revealed(QuizGames.Started(_fast, _players), (1, QuizChoiceLetter.A))), (1, QuizChoiceLetter.A))),
            ("second question answered, after a skipped one", QuizGames.Answering(Skip(QuizGames.Answering(QuizGames.Started(_rounds, _players), (1, QuizChoiceLetter.A))), (2, QuizChoiceLetter.B))),
            ("several images, question hidden", ManyImages()),
            ("several images, first one shown", QuizGames.Shown(ManyImages(), choiceCount: 0)),
            ("several images, second one full screen", SecondImage(QuizGames.Shown(ManyImages(), choiceCount: 0))),
            ("several images, revealed", QuizGames.Revealed(ManyImages())),
        ],
        SecretsOf = SecretsOf,
        Pairs =
        [
            // The TV screen shows a question as the game master reads it out, and nothing of it before.
            new SecretPair<GameState>(
                "text of the question hidden",
                QuizGames.Started(_rounds, _players),
                QuizGames.Started([_rounds[0] with { Questions = _rounds[0].Questions.SetItem(0, QuizGames.CapitalQuestion with { Text = "Quelle est la capitale du Canada ?" }) }], _players),
                Audience.AllButGameMaster),

            CorrectAnswerPair("correct answer", _rounds),
            CorrectAnswerPair("correct answer, shuffled", _shuffled),
            CorrectAnswerPair("correct answer, answers given while the choices show", _rounds, state => Showing(state, (1, QuizChoiceLetter.A))),
            CorrectAnswerPair("correct answer, answers open", _rounds, state => QuizGames.Answering(state, (1, QuizChoiceLetter.A))),
            CorrectAnswerPair(
                "correct answer, locked without countdown with a speed bonus",
                _fast,
                state => QuizGames.Shown(Showing(state, (1, QuizChoiceLetter.A), (2, QuizChoiceLetter.B), (3, QuizChoiceLetter.A)))),
            CorrectAnswerPair("correct answer, locked", _shuffled, state => QuizGames.Locked(state, (1, QuizChoiceLetter.A))),

            // No score moves before the reveal, whether the answers received are right or wrong, fast or slow.
            CorrectAnswerPair(
                "correct answer, locked with a speed bonus",
                _fast,
                state => QuizGames.Locked(state, (1, QuizChoiceLetter.A), (2, QuizChoiceLetter.A), (3, QuizChoiceLetter.C))),
            new SecretPair<GameState>(
                "correct answer of the second question, locked after scores",
                LockedAfterScores(_fast[0]),
                LockedAfterScores(_fast[0] with { Questions = _fast[0].Questions.SetItem(1, QuizGames.WithCorrectChoice(_fast[0].Questions[1], 1)) }),
                Audience.AllButGameMaster),
            new SecretPair<GameState>(
                "how fast Zoé answered right, locked with a speed bonus",
                LockedAfter(QuizGames.Started(_fast, _players), seconds: 1),
                LockedAfter(QuizGames.Started(_fast, _players), seconds: 15),
                Audience.AllButGameMaster),

            // The choice of a player is told to nobody but them and the game master before the reveal.
            ChoicePair("choice of Zoé, choices showing", Showing, QuizChoiceLetter.A, QuizChoiceLetter.B),
            ChoicePair("choice of Zoé, answers open", QuizGames.Answering, QuizChoiceLetter.A, QuizChoiceLetter.C),
            ChoicePair("choice of Zoé, locked", QuizGames.Locked, QuizChoiceLetter.D, QuizChoiceLetter.B),

            // Once revealed, the TV screen shows who chose what, but a phone still tells its own player only: a wrong
            // answer looks the same to the others whichever it was.
            ChoicePair("wrong choice of Zoé, revealed", QuizGames.Revealed, QuizChoiceLetter.D, QuizChoiceLetter.B, Audience.OtherPlayersThan("Zoé")),
            ChoicePair("right or wrong choice of Zoé, revealed", QuizGames.Revealed, QuizChoiceLetter.A, QuizChoiceLetter.C, Audience.OtherPlayersThan("Zoé")),

            // Whether a player answered shows on the TV screen as a count, never on the phones of the others.
            new SecretPair<GameState>(
                "whether Zoé answered",
                QuizGames.Answering(QuizGames.Started(_rounds, _players), (2, QuizChoiceLetter.B), (1, QuizChoiceLetter.A)),
                QuizGames.Answering(QuizGames.Started(_rounds, _players), (2, QuizChoiceLetter.B)),
                Audience.OtherPlayersThan("Zoé")),
            new SecretPair<GameState>(
                "whether Zoé answered, choices showing",
                Showing(QuizGames.Started(_rounds, _players), (2, QuizChoiceLetter.B), (1, QuizChoiceLetter.A)),
                Showing(QuizGames.Started(_rounds, _players), (2, QuizChoiceLetter.B)),
                Audience.OtherPlayersThan("Zoé")),
            new SecretPair<GameState>(
                "whether Zoé answered, revealed",
                QuizGames.Revealed(QuizGames.Started(_rounds, _players), (2, QuizChoiceLetter.B), (1, QuizChoiceLetter.A)),
                QuizGames.Revealed(QuizGames.Started(_rounds, _players), (2, QuizChoiceLetter.B)),
                Audience.OtherPlayersThan("Zoé")),

            // A skipped question leaves no trace: neither its correct answer nor what the players chose.
            CorrectAnswerPair("correct answer of the skipped question", _rounds, state => Skip(QuizGames.Locked(state, (1, QuizChoiceLetter.A))), Audience.Everyone),
            ChoicePair("choice of Zoé on the skipped question", (state, answers) => Skip(QuizGames.Locked(state, answers)), QuizChoiceLetter.A, QuizChoiceLetter.C, Audience.Everyone),
            new SecretPair<GameState>(
                "whether Zoé answered the skipped question",
                Skip(QuizGames.Answering(QuizGames.Started(_rounds, _players), (1, QuizChoiceLetter.A))),
                Skip(QuizGames.Answering(QuizGames.Started(_rounds, _players))),
                Audience.Everyone),
        ],
    };

    [Fact]
    public void QuizViews_EveryPhase_IsCoveredForEachRole() => _suite.AssertEveryPhaseIsCovered();

    [Fact]
    public void QuizViews_AnyScenario_ShowNoSecretToWhomItIsHiddenFrom() => _suite.AssertNoSecretIsShown();

    [Fact]
    public void QuizViews_WithoutTheSecrets_LookTheSameToWhomTheyAreHiddenFrom() => _suite.AssertPairsLookTheSame();

    /// <summary>
    /// The same game, its first question with the correct answer first, as authors often write it, or third: the shuffle,
    /// drawn from the same seed, puts the choices in the same order.
    /// </summary>
    private static SecretPair<GameState> CorrectAnswerPair(
        string name,
        ImmutableArray<QuizRoundDescriptor> rounds,
        Func<GameState, GameState>? play = null,
        Audience? hiddenFrom = null)
    {
        play ??= state => state;
        var moved = rounds[0] with { Questions = rounds[0].Questions.SetItem(0, QuizGames.WithCorrectChoice(rounds[0].Questions[0], 2)) };
        return new SecretPair<GameState>(
            name,
            play(QuizGames.Started(rounds, _players)),
            play(QuizGames.Started([moved], _players)),
            hiddenFrom ?? Audience.AllButGameMaster);
    }

    /// <summary>
    /// The same game, where Zoé chose one choice or another, Max having answered as well. Hidden by default from all but
    /// the game master and Zoé, as before the reveal.
    /// </summary>
    private static SecretPair<GameState> ChoicePair(
        string name,
        Func<GameState, (int, QuizChoiceLetter)[], GameState> play,
        QuizChoiceLetter one,
        QuizChoiceLetter other,
        Audience? hiddenFrom = null) =>
        new(
            name,
            play(QuizGames.Started(_rounds, _players), [(1, one), (2, QuizChoiceLetter.B)]),
            play(QuizGames.Started(_rounds, _players), [(1, other), (2, QuizChoiceLetter.B)]),
            hiddenFrom ?? Audience.AllButGameMasterAnd("Zoé"));

    /// <summary>
    /// A game revealed with Léa, who joined once the answers were open: she sees the correct answer without verdict.
    /// </summary>
    private static GameState RevealedAfterLateJoin()
    {
        var state = QuizGames.Accepted(QuizGames.Answering(QuizGames.Started(_rounds, ["Zoé", "Max"]), (1, QuizChoiceLetter.B)), Games.Join("Léa", player: 3));
        state = QuizGames.Closed(state);
        return QuizGames.Accepted(state, QuizGames.RevealAnswer(state));
    }

    /// <summary>
    /// The same game, the first two choices of its question in progress shown, then answered by the given players, in this
    /// order, while the other choices still hide.
    /// </summary>
    private static GameState Showing(GameState state, params (int Player, QuizChoiceLetter Choice)[] answers)
    {
        state = QuizGames.Shown(state, choiceCount: 2);
        foreach (var (player, choice) in answers)
        {
            state = QuizGames.Accepted(state, QuizGames.Answer(state, player, choice));
        }

        return state;
    }

    /// <summary>
    /// The same game, every choice shown, answered right by Zoé the given time after the start of the countdown, then
    /// locked.
    /// </summary>
    private static GameState LockedAfter(GameState state, int seconds)
    {
        state = QuizGames.Shown(state);
        state = QuizGames.Accepted(state, QuizGames.Answer(state, 1, QuizChoiceLetter.A, Games.Now.AddSeconds(seconds)));
        return QuizGames.Closed(state);
    }

    /// <summary>
    /// A game of the given round whose first question gave Zoé and Max points, its second question answered by Zoé, then
    /// locked.
    /// </summary>
    private static GameState LockedAfterScores(QuizRoundDescriptor round) =>
        QuizGames.Locked(Next(QuizGames.Revealed(QuizGames.Started([round], _players), (1, QuizChoiceLetter.A), (2, QuizChoiceLetter.A))), (1, QuizChoiceLetter.A));

    /// <summary>
    /// The same game, moved on from its revealed question to the next one.
    /// </summary>
    private static GameState Next(GameState state) => QuizGames.Accepted(state, QuizGames.NextQuestion(state));

    /// <summary>
    /// The same game, its question in progress skipped for the next one.
    /// </summary>
    private static GameState Skip(GameState state) => QuizGames.Accepted(state, QuizGames.SkipQuestion(state));

    /// <summary>
    /// A game whose only question has several images.
    /// </summary>
    private static GameState ManyImages() => QuizGames.Started([QuizGames.Round(QuizGames.ManyImagesQuestion)], _players);

    private static GameState SecondImage(GameState state) => QuizGames.Accepted(state, QuizGames.ShowImage(state, 2, fullScreen: true));

    private static IEnumerable<Secret> SecretsOf(GameState state)
    {
        var round = QuizGames.RoundOf(state);

        // The question in progress shows as the game master reads it out: its text and image.
        if (!round.QuestionShown)
        {
            yield return new Secret(round.Question.Text, Audience.AllButGameMaster);
        }

        // The images show one at a time: those the TV screen does not show are for the game master only.
        foreach (var url in Games.HiddenImageUrls(state, round.Question, round.ImageIndex, round.QuestionShown))
        {
            yield return new Secret(url, Audience.AllButGameMaster);
        }

        // The TV screen gets every choice from the start to lay them out at once, and hides those not shown yet; the
        // phones never get their texts.
        foreach (var index in round.ChoiceOrder.Skip(round.ShownChoiceCount))
        {
            yield return new Secret(round.Question.Choices[index].Text, Audience.Players);
        }

        // The questions to come, and their images, are discovered as they are played.
        foreach (var question in round.Descriptor.Questions.Skip(round.QuestionIndex + 1))
        {
            yield return new Secret(question.Text, Audience.AllButGameMaster);
            foreach (var choice in question.Choices)
            {
                yield return new Secret(choice.Text, Audience.AllButGameMaster);
            }

            foreach (var image in Games.ImagesOf(question))
            {
                yield return new Secret(state.Media.UrlOf(image), Audience.AllButGameMaster);
            }
        }

        // An image is named after what it shows, which may be the answer.
        foreach (var path in state.Media.Files.Values.Select(m => m.Value))
        {
            yield return new Secret(path, Audience.Everyone);
            foreach (var part in path.Split('/'))
            {
                yield return new Secret(Path.GetFileNameWithoutExtension(part), Audience.Everyone);
            }
        }

        foreach (var player in state.Players)
        {
            yield return new Secret(player.Nickname, Audience.OtherPlayersThan(player.Nickname));
            yield return new Secret(player.Id.Value.ToString(), Audience.OtherPlayersThan(player.Nickname));
        }
    }
}
