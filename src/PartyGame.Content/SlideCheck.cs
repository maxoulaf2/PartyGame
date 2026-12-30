using System.Collections.Immutable;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;

namespace PartyGame.Content;

/// <summary>
/// Checks what the slides of an activity, or of the introduction, show: the walk of the descriptor checks each property on
/// its own, not how they go together.
/// </summary>
internal static class SlideCheck
{
    private static readonly string _slidesProperty = PackJsonOptions.Default.PropertyNamingPolicy!.ConvertName(nameof(RoundDescriptor.Slides));
    private static readonly string _introProperty = PackJsonOptions.Default.PropertyNamingPolicy!.ConvertName(nameof(GlobalDescriptor.Intro));

    /// <param name="round">An activity of the pack.</param>
    /// <param name="path">The JSON path of the activity in the descriptor.</param>
    public static IEnumerable<PackProblem> Check(RoundDescriptor round, string path) =>
        Check(round.Slides, JsonPath.Property(path, _slidesProperty));

    /// <param name="global">The settings of <c>global.json</c>.</param>
    public static IEnumerable<PackProblem> Check(GlobalDescriptor global) =>
        Check(global.Intro, JsonPath.Property(JsonPath.Root, _introProperty));

    private static IEnumerable<PackProblem> Check(ImmutableArray<Slide> slides, string path)
    {
        for (var index = 0; index < slides.Length; index++)
        {
            var slide = slides[index];
            var slidePath = JsonPath.Index(path, index);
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
