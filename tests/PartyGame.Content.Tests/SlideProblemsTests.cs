using static PartyGame.Content.Tests.TestPacks;

namespace PartyGame.Content.Tests;

/// <summary>
/// The slides shown before a round, whatever its game mode: what they show, and their media files.
/// </summary>
public sealed class SlideProblemsTests : IDisposable
{
    private const string SlidePath = "$.rounds[0].slides[0]";

    private readonly TestPacks _packs = new();

    public void Dispose() => _packs.Dispose();

    [Fact]
    public void Load_SlidesOfEveryKind_AreValidAndListTheirMedia()
    {
        // When
        var pack = _packs.Load(
            Pack(QuizWithSlides(
                """{ "image": "gags/chat.gif", "text": "Raté !" }""",
                """{ "video": "gags/chute.mp4" }""",
                """{ "video": "gags/plongeon.WEBM", "text": "Plouf" }""",
                """{ "text": "Prêts ?\nC'est parti" }""")),
            "gags/chat.gif",
            "gags/chute.mp4",
            "gags/plongeon.WEBM");

        // Then
        Assert.Empty(Describe(pack));
        Assert.Equal(["gags/chat.gif", "gags/chute.mp4", "gags/plongeon.WEBM"], pack.Media.Select(m => m.Value).Order(StringComparer.Ordinal));
        Assert.Equal(4, pack.Descriptor!.Rounds[0].Slides.Length);
    }

    [Fact]
    public void Load_SlideWithNothingToShow_IsReported()
    {
        // When
        var pack = _packs.Load(Pack(QuizWithSlides("{}")));

        // Then
        Assert.Equal([$"SlideEmpty pack.json {SlidePath}"], Describe(pack));
    }

    [Fact]
    public void Load_SlideWithAnImageAndAVideo_IsReported()
    {
        // When
        var pack = _packs.Load(Pack(QuizWithSlides("""{ "image": "chat.png", "video": "chute.mp4" }""")), "chat.png", "chute.mp4");

        // Then
        Assert.Equal([$"SlideImageAndVideo pack.json {SlidePath}"], Describe(pack));
    }

    [Theory]
    [InlineData("chute.avi", ".avi")]
    [InlineData("chute.gif", ".gif")]
    [InlineData("chute", "")]
    public void Load_VideoOfAnUnsupportedType_IsReported(string video, string extension)
    {
        // When
        var pack = _packs.Load(Pack(QuizWithSlides($$"""{ "video": "{{video}}" }""")), video);

        // Then
        Assert.Equal([$"PackMediaTypeUnsupported pack.json {SlidePath}.video expected=video extension={extension} media={video}"], Describe(pack));
    }

    [Fact]
    public void Load_SlideMediaMissing_IsReported()
    {
        // When
        var pack = _packs.Load(Pack(QuizWithSlides("""{ "video": "chute.mp4" }""")));

        // Then
        Assert.Equal([$"PackMediaMissing pack.json {SlidePath}.video media=chute.mp4"], Describe(pack));
    }

    [Fact]
    public void Load_TooManySlides_IsReported()
    {
        // When
        var pack = _packs.Load(Pack(QuizWithSlides([.. Enumerable.Repeat("""{ "text": "Encore" }""", 21)])));

        // Then
        Assert.Equal(["PackItemCountOutOfRange pack.json $.rounds[0].slides max=20 min=0"], Describe(pack));
    }

    private static string QuizWithSlides(params string[] slides) =>
        $$"""{ "type": "quiz", "title": "Manche", "slides": [{{string.Join(", ", slides)}}], "questions": [{{ValidQuestion}}] }""";
}
