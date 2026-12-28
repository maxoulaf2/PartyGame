using PartyGame.Contracts;
using PartyGame.Contracts.Packs;

namespace PartyGame.Content;

/// <summary>
/// Checks what the slides of an activity show, whatever its game mode: the walk of the descriptor checks each property on
/// its own, not how they go together.
/// </summary>
internal static class SlideCheck
{
    private static readonly string _slidesProperty = PackJsonOptions.Default.PropertyNamingPolicy!.ConvertName(nameof(RoundDescriptor.Slides));

    /// <param name="round">An activity of the pack.</param>
    /// <param name="path">The JSON path of the activity in the descriptor.</param>
    public static IEnumerable<PackProblem> Check(RoundDescriptor round, string path)
    {
        for (var index = 0; index < round.Slides.Length; index++)
        {
            var slide = round.Slides[index];
            var slidePath = JsonPath.Index(JsonPath.Property(path, _slidesProperty), index);
            if (slide is { Image: null, Video: null, Text: null })
            {
                yield return Problems.InDescriptor(PackProblemCode.SlideEmpty, slidePath);
            }
            else if (slide is { Image: not null, Video: not null })
            {
                yield return Problems.InDescriptor(PackProblemCode.SlideImageAndVideo, slidePath);
            }
        }
    }
}
