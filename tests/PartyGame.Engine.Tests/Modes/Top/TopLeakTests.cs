using PartyGame.Contracts.Packs;
using PartyGame.Engine.Modes.Top;
using PartyGame.Engine.State;
using PartyGame.Tests.Shared.Leaks;

namespace PartyGame.Engine.Tests.Modes.Top;

/// <summary>
/// What the views of a top round may show to each viewer: the hidden answers to the game master only, a question once
/// asked, the questions to come to nobody else, who buzzed during the arbitration and who is blocked to nobody but the
/// player themselves, the time stamps of the buzzes to nobody, the paths of the images to nobody.
/// </summary>
public sealed class TopLeakTests
{
    private static readonly string[] _players = ["Zoé", "Max", "Léa"];

    private static readonly TopRoundDescriptor _round =
        TopGames.Round(TopGames.FilmQuestion, TopGames.IllustratedQuestion, TopGames.LastQuestion);

    private static readonly LeakSuite<GameState, TopPhase> _suite = new()
    {
        PhaseOf = state => TopGames.RoundOf(state).Phase,
        Project = TopGames.Projected,
        Scenarios =
        [
            ("first question announced", Started()),
            ("illustrated question announced", TopGames.AtQuestion(Started(), 1)),
            ("question asked", TopGames.Asked(Started())),
            ("illustrated question asked", TopGames.Asked(TopGames.AtQuestion(Started(), 1))),
            ("player joined once asked", TopGames.Accepted(TopGames.Asked(TopGames.Started(_round, "Zoé", "Max")), Games.Join("Léa", player: 3))),
            ("one buzz, arbitrating", TopGames.Buzzed(Started(), (2, 40))),
            ("two buzzes, arbitrating", TopGames.Buzzed(Started(), (2, 40), (1, 10))),
            ("winner designated", TopGames.Answering(Started(), (2, 40), (1, 10))),
            ("answer found, hand passed to the queue", PassedOn(TopGames.Answering(Started(), (2, 40), (1, 10), (3, 60)))),
            ("answer found, buzzer reopened", TopGames.Played(Started(), (1, 2))),
            ("wrong answer, player blocked", TopGames.Played(Started(), (1, null))),
            ("blocked player, winner designated", TopGames.Answering(TopGames.Played(Started(), (1, null), (3, 1)), (2, 0))),
            ("every answer found", TopGames.Played(TopGames.AtQuestion(Started(), 1), (1, 2), (2, 1))),
            ("rest revealed during the arbitration", Revealed(TopGames.Buzzed(TopGames.Played(Started(), (2, 3)), (3, 0)))),
            ("last question revealed", Revealed(TopGames.Asked(TopGames.AtQuestion(Started(), 2)))),
            ("several images, question hidden", ManyImages()),
            ("several images, first one shown", TopGames.Asked(ManyImages())),
            ("several images, second one full screen", SecondImage(TopGames.Asked(ManyImages()))),
            ("several images, revealed", Revealed(TopGames.Asked(ManyImages()))),
        ],
        SecretsOf = SecretsOf,
        Pairs =
        [
            AnswerPair("hidden answer, announced", state => state),
            AnswerPair("hidden answer, asked", TopGames.Asked),
            AnswerPair("hidden answer, arbitrating", state => TopGames.Buzzed(state, (1, 10))),
            AnswerPair("hidden answer, winner designated", state => TopGames.Answering(state, (1, 10))),
            AnswerPair("hidden answer, another found", state => TopGames.Played(state, (1, 2))),

            // The TV screen shows a question once the game master asks it, and nothing of it before.
            new SecretPair<GameState>(
                "text of the question, announced",
                Started(),
                TopGames.Started(WithFirstQuestion(TopGames.FilmQuestion with { Text = "Les livres les plus vendus" }), _players),
                Audience.AllButGameMaster),

            // Nobody learns who buzzed before the winner is designated, but the player who did.
            new SecretPair<GameState>(
                "whether Max buzzed too, arbitrating",
                TopGames.Buzzed(Started(), (1, 10), (2, 20)),
                TopGames.Buzzed(Started(), (1, 10)),
                Audience.AllButGameMasterAnd("Max")),

            // The time stamps decide, and stay on the server.
            new SecretPair<GameState>(
                "when Zoé pressed, winner designated",
                TopGames.Answering(Started(), (2, 200), (1, 10)),
                TopGames.Answering(Started(), (2, 200), (1, 150)),
                Audience.Everyone),

            // A penalty is told to the phone of its player alone.
            new SecretPair<GameState>(
                "until when Zoé is blocked",
                TopGames.Played(Started(), (1, null)),
                WithPenalty(TopGames.Played(Started(), (1, null)), 1, Games.Now.AddSeconds(3)),
                Audience.AllButGameMasterAnd("Zoé")),
        ],
    };

    [Fact]
    public void TopViews_EveryPhase_IsCoveredForEachRole() => _suite.AssertEveryPhaseIsCovered();

    [Fact]
    public void TopViews_AnyScenario_ShowNoSecretToWhomItIsHiddenFrom() => _suite.AssertNoSecretIsShown();

    [Fact]
    public void TopViews_WithoutTheSecrets_LookTheSameToWhomTheyAreHiddenFrom() => _suite.AssertPairsLookTheSame();

    private static GameState Started() => TopGames.Started(_round, _players);

    private static GameState PassedOn(GameState state) => TopGames.Accepted(state, TopGames.Judge(state, rank: 2));

    private static GameState Revealed(GameState state) => TopGames.Accepted(state, TopGames.RevealAnswers(state));

    private static TopRoundDescriptor WithFirstQuestion(TopQuestion question) =>
        _round with { Questions = _round.Questions.SetItem(0, question) };

    private static GameState WithPenalty(GameState state, int player, DateTimeOffset until)
    {
        var round = TopGames.RoundOf(state);
        var blocked = round with { BlockedUntil = round.BlockedUntil.SetItem(Games.PlayerIdOf(player), until) };
        return state with { CurrentRound = state.CurrentRound! with { State = blocked } };
    }

    /// <summary>
    /// The same game, the first answer of its first question worded otherwise.
    /// </summary>
    private static SecretPair<GameState> AnswerPair(string name, Func<GameState, GameState> play) =>
        new(
            name,
            play(Started()),
            play(TopGames.Started(WithFirstQuestion(TopGames.FilmQuestion with { Answers = TopGames.FilmQuestion.Answers.SetItem(0, "Astérix") }), _players)),
            Audience.AllButGameMaster);

    /// <summary>
    /// A game whose only question has several images.
    /// </summary>
    private static GameState ManyImages() => TopGames.Started(TopGames.Round(TopGames.ManyImagesQuestion), _players);

    private static GameState SecondImage(GameState state) => TopGames.Accepted(state, TopGames.ShowImage(state, 2, fullScreen: true));

    private static IEnumerable<Secret> SecretsOf(GameState state)
    {
        var round = TopGames.RoundOf(state);

        // Each answer shows to everybody once revealed only.
        for (var rank = 1; rank <= round.Question.Answers.Length; rank++)
        {
            if (!round.IsRevealed(rank))
            {
                yield return new Secret(round.Question.Answers[rank - 1], Audience.AllButGameMaster);
            }
        }

        // The question shows on the TV screen once asked.
        if (round.Phase == TopPhase.Ready)
        {
            yield return new Secret(round.Question.Text, Audience.AllButGameMaster);
        }

        // The images show one at a time: those the TV screen does not show are for the game master only.
        foreach (var url in Games.HiddenImageUrls(state, round.Question, round.ImageIndex, round.Phase != TopPhase.Ready))
        {
            yield return new Secret(url, Audience.AllButGameMaster);
        }

        // The questions to come, and their images, are discovered as they are played.
        foreach (var question in round.Descriptor.Questions.Skip(round.QuestionIndex + 1))
        {
            yield return new Secret(question.Text, Audience.AllButGameMaster);
            foreach (var answer in question.Answers.Where(answer => !round.Question.Answers.Contains(answer)))
            {
                yield return new Secret(answer, Audience.AllButGameMaster);
            }

            foreach (var image in Games.ImagesOf(question))
            {
                yield return new Secret(state.Media.UrlOf(image), Audience.AllButGameMaster);
            }
        }

        // An image is named after what it shows, which may be an answer.
        foreach (var path in state.Media.Files.Values.Select(m => m.Value))
        {
            yield return new Secret(path, Audience.Everyone);
            foreach (var part in path.Split('/'))
            {
                yield return new Secret(Path.GetFileNameWithoutExtension(part), Audience.Everyone);
            }
        }

        // The winner, then who found, is named on every screen, the other players on their phone alone: never who was
        // refused, nor who is blocked.
        foreach (var player in state.Players)
        {
            if (player.Id != round.Buzzer.Winner && !round.FoundBy.ContainsValue(player.Id))
            {
                yield return new Secret(player.Nickname, Audience.OtherPlayersThan(player.Nickname));
            }

            yield return new Secret(player.Id.Value.ToString(), Audience.OtherPlayersThan(player.Nickname));
        }
    }
}
