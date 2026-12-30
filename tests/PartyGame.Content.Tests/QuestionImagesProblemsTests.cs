using static PartyGame.Content.Tests.TestPacks;

namespace PartyGame.Content.Tests;

/// <summary>
/// The images of a question, one or several, whatever its game mode.
/// </summary>
public sealed class QuestionImagesProblemsTests : IDisposable
{
    private const string QuestionPath = "$.rounds[0].questions[0]";

    private readonly TestPacks _packs = new();

    public void Dispose() => _packs.Dispose();

    [Fact]
    public void Load_SeveralImages_AreValidAndListed()
    {
        // When
        var pack = _packs.Load(Pack(Round(""" "images": ["a.png", "b.jpg"] """)), "a.png", "b.jpg");

        // Then
        Assert.Empty(Describe(pack));
        Assert.Equal(["a.png", "b.jpg"], pack.Media.Select(m => m.Value).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Load_MissingImageAmongSeveral_IsReportedWhereItIs()
    {
        // When
        var pack = _packs.Load(Pack(Round(""" "images": ["a.png", "b.jpg"] """)), "a.png");

        // Then
        Assert.StartsWith($"PackMediaMissing pack.json {QuestionPath}.images[1]", Assert.Single(Describe(pack)), StringComparison.Ordinal);
    }

    [Fact]
    public void Load_ImageAndImages_IsReported()
    {
        // When
        var pack = _packs.Load(Pack(Round(""" "image": "a.png", "images": ["b.jpg"] """)), "a.png", "b.jpg");

        // Then
        Assert.Equal([$"QuestionImageAndImages pack.json {QuestionPath}"], Describe(pack));
    }

    [Fact]
    public void Load_TooManyImages_IsReported()
    {
        // When
        var images = string.Join(", ", Enumerable.Repeat("\"a.png\"", 11));
        var pack = _packs.Load(Pack(Round($"\"images\": [{images}]")), "a.png");

        // Then
        Assert.StartsWith($"PackItemCountOutOfRange pack.json {QuestionPath}.images", Assert.Single(Describe(pack)), StringComparison.Ordinal);
    }

    private static string Round(string images) =>
        $$"""{ "type": "buzzer", "title": "Images", "questions": [{ "text": "Qui ?", "answer": "Lui", {{images}} }] }""";
}
