namespace PartyGame.Contracts.OpenQuestion;

/// <summary>
/// The game master shows on the TV screen another image of the question shown, before or after the current one, or has the
/// image fill the screen or go back beside the question: nothing else of the question changes.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">The question in progress, from 1.</param>
/// <param name="ImageNumber">
/// The image to show, from 1, rather than a direction: sent twice, the intent is obsolete and skips no image.
/// </param>
/// <param name="FullScreen">
/// Whether the image fills the TV screen, over the question: the state to reach rather than a toggle, for the same reason.
/// </param>
public sealed record OpenQuestionShowImage(RoundId RoundId, int QuestionNumber, int ImageNumber, bool FullScreen) : GameMasterRoundIntent(RoundId);
