namespace PartyGame.Contracts.OpenQuestion;

/// <summary>
/// The game master shows on the TV screen another image of the question shown, before or after the current one: nothing
/// else of the question changes.
/// </summary>
/// <param name="RoundId">The round the intent is aimed at.</param>
/// <param name="QuestionNumber">The question in progress, from 1.</param>
/// <param name="ImageNumber">
/// The image to show, from 1, rather than a direction: sent twice, the intent is obsolete and skips no image.
/// </param>
public sealed record OpenQuestionShowImage(RoundId RoundId, int QuestionNumber, int ImageNumber) : GameMasterRoundIntent(RoundId);
