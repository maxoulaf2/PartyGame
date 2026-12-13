using PartyGame.Contracts;
using PartyGame.Contracts.Top;

namespace PartyGame.Bots;

/// <summary>
/// How the bots play tops: they press as for buzzer questions, once their penalty is over, and the game master judges each
/// answer at random, a hidden answer of the ranking or none, then reveals the rest when nobody buzzes.
/// </summary>
internal static class TopBot
{
    /// <summary>Whether the snapshot shows the buzz recorded.</summary>
    public static bool Reflects(PlayerSnapshot snapshot, TopBuzz buzz) =>
        snapshot.Round?.RoundId == buzz.RoundId
        && snapshot.RoundView is TopPlayerView view
        && view.QuestionNumber == buzz.QuestionNumber
        && view.Opening == buzz.Opening
        && BuzzerBot.Pressed(view.Buzzer);

    /// <summary>
    /// What the game master does next: asks the question, judges the player who has the hand at random, reveals the rest
    /// once nobody buzzed for a while (<paramref name="stalled"/>), then moves to the next question.
    /// </summary>
    public static GameMasterRoundIntent? NextStep(RoundId roundId, TopGameMasterView view, bool stalled, Random random) => view.Phase switch
    {
        TopQuestionPhase.Ready => new TopAskQuestion(roundId, view.QuestionNumber),
        TopQuestionPhase.Open when stalled => new TopRevealAnswers(roundId, view.QuestionNumber),
        TopQuestionPhase.Answering => new TopJudge(roundId, view.QuestionNumber, view.Opening, RankOf(view, random)),
        TopQuestionPhase.Revealed => new TopNextQuestion(roundId, view.QuestionNumber),
        _ => null,
    };

    /// <summary>A hidden answer half of the time, none of the ranking otherwise.</summary>
    private static int? RankOf(TopGameMasterView view, Random random)
    {
        var hidden = view.Answers.Where(answer => !answer.Revealed).ToList();
        return random.Next(2) == 0 ? hidden[random.Next(hidden.Count)].Rank : null;
    }
}
