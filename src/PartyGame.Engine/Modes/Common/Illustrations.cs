using System.Collections.Immutable;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;
using PartyGame.Engine.Packs;

namespace PartyGame.Engine.Modes.Common;

/// <summary>
/// The images of the questions, which every game mode with questions shows the same way: one at a time on the TV screen,
/// the game master choosing which. The mode keeps the position of the current one in the state of its round.
/// </summary>
internal static class Illustrations
{
    /// <summary>
    /// The images of a question, in order, whether the pack gives one or several.
    /// </summary>
    public static ImmutableArray<MediaPath> Of(IIllustratedQuestion question) => question.Image is { } image ? [image] : question.Images;

    /// <summary>
    /// The URL of the current image of a question, or <see langword="null"/> when it has none.
    /// </summary>
    public static string? UrlOf(IIllustratedQuestion question, int imageIndex, PackMedia media) =>
        Of(question) is { IsEmpty: false } images ? media.UrlOf(images[imageIndex]) : null;

    /// <summary>
    /// What the game master console shows of the images of a question, or <see langword="null"/> when it has none.
    /// </summary>
    public static QuestionIllustration? Project(IIllustratedQuestion question, int imageIndex, bool shown, bool fullScreen, PackMedia media)
    {
        var images = Of(question);
        return images.IsEmpty
            ? null
            : new QuestionIllustration(
                imageIndex + 1,
                images.Length,
                media.UrlOf(images[imageIndex]),
                imageIndex + 1 < images.Length ? media.UrlOf(images[imageIndex + 1]) : null,
                shown,
                fullScreen);
    }

    /// <summary>
    /// Why the game master cannot show an image of a question now, or <see langword="null"/> when they can.
    /// </summary>
    /// <param name="question">The question in progress.</param>
    /// <param name="imageIndex">The position of the current image.</param>
    /// <param name="shown">Whether the TV screen shows the image of the question.</param>
    /// <param name="fullScreen">Whether the image fills the TV screen.</param>
    /// <param name="imageNumber">The image asked for, from 1.</param>
    /// <param name="fullScreenAsked">Whether it is asked to fill the TV screen.</param>
    public static RejectionReason? RejectionOf(
        IIllustratedQuestion question, int imageIndex, bool shown, bool fullScreen, int imageNumber, bool fullScreenAsked) =>
        !shown ? RejectionReason.PhaseMismatch
        : imageNumber < 1 || imageNumber > Of(question).Length ? RejectionReason.ImageUnknown
        : imageNumber == imageIndex + 1 && fullScreenAsked == fullScreen ? RejectionReason.PresentationStepMismatch
        : null;

    /// <summary>
    /// The number of the question an image illustrates: the question in progress when it does, since the TV screen shows
    /// only its images, or else the first one of the round.
    /// </summary>
    public static int? Locate(IEnumerable<IIllustratedQuestion> questions, int questionIndex, MediaPath media)
    {
        int[] illustrated = [.. questions.Index().Where(question => Of(question.Item).Contains(media)).Select(question => question.Index)];
        return illustrated.Length == 0 ? null
            : illustrated.Contains(questionIndex) ? questionIndex + 1
            : illustrated[0] + 1;
    }

    /// <summary>
    /// The steps of the preview of a round: one per image of each question, or a single one for a question without image.
    /// </summary>
    /// <param name="questions">The questions of the round.</param>
    /// <param name="hiddenOnceRevealed">
    /// Whether the TV screen takes the image away at the reveal: the steps of the images then show the question before its
    /// reveal, which has a step of its own after them.
    /// </param>
    /// <returns>For each step, its question, its image, and whether it is revealed.</returns>
    public static ImmutableArray<(int QuestionIndex, int ImageIndex, bool Revealed)> PreviewSteps(
        IEnumerable<IIllustratedQuestion> questions, bool hiddenOnceRevealed)
    {
        var steps = ImmutableArray.CreateBuilder<(int, int, bool)>();
        foreach (var (questionIndex, question) in questions.Index())
        {
            var count = Of(question).Length;
            for (var imageIndex = 0; imageIndex < count; imageIndex++)
            {
                steps.Add((questionIndex, imageIndex, !hiddenOnceRevealed));
            }

            if (count == 0 || hiddenOnceRevealed)
            {
                steps.Add((questionIndex, 0, true));
            }
        }

        return steps.ToImmutable();
    }
}
