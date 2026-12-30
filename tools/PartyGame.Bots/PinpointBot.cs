using PartyGame.Contracts;
using PartyGame.Contracts.Pinpoint;

namespace PartyGame.Bots;

/// <summary>
/// How the bots play the pinpoint rounds: they confirm a marker put at random, and the game master moves on once the
/// markers are locked.
/// </summary>
internal static class PinpointBot
{
    /// <summary>Whether the player can still put their marker.</summary>
    public static bool CanAnswer(PinpointPlayerView view) =>
        view is { Participating: true, Confirmed: false, Phase: PinpointQuestionPhase.Answering };

    /// <summary>A marker at random on the image, confirmed.</summary>
    public static PinpointPlaceMarker Answer(RoundId roundId, PinpointPlayerView view, Random random) =>
        new(roundId, view.QuestionNumber, random.NextDouble() * 100, random.NextDouble() * 100, Confirmed: true);

    /// <summary>Whether the snapshot shows the marker recorded.</summary>
    public static bool Reflects(PlayerSnapshot snapshot, PinpointPlaceMarker marker) =>
        snapshot.Round?.RoundId == marker.RoundId
        && snapshot.RoundView is PinpointPlayerView { Confirmed: true } view
        && view.QuestionNumber == marker.QuestionNumber;

    /// <summary>What the game master does next, or null while the players put their markers.</summary>
    public static GameMasterRoundIntent? NextStep(RoundId roundId, PinpointGameMasterView view) => view.Phase switch
    {
        PinpointQuestionPhase.Presentation => new PinpointShowImage(roundId, view.QuestionNumber),
        PinpointQuestionPhase.Observing => new PinpointShowClue(roundId, view.QuestionNumber),
        PinpointQuestionPhase.Locked => new PinpointRevealTarget(roundId, view.QuestionNumber),
        PinpointQuestionPhase.Revealed => new PinpointNextQuestion(roundId, view.QuestionNumber),
        _ => null,
    };
}
