using PartyGame.Contracts;
using PartyGame.Tests.Shared.Audio;
using static PartyGame.Content.Tests.TestPacks;

namespace PartyGame.Content.Tests;

/// <summary>
/// The checks of <c>global.json</c>, at the root of the pack directory: the same as a descriptor, its media relative to the
/// pack directory, and its problems never stop the packs from loading.
/// </summary>
public sealed class GlobalSettingsTests : IDisposable
{
    private readonly TestPacks _packs = new();

    public void Dispose() => _packs.Dispose();

    [Fact]
    public void LoadAll_WithoutGlobalFile_HasNoSettings()
    {
        // Given
        _packs.Add("pack", Pack(Quiz(ValidQuestion)));

        // When
        var library = LoadAll();

        // Then
        Assert.Same(LoadedGlobal.None, library.Global);
    }

    [Fact]
    public void LoadAll_ValidGlobalFile_ReadsTitleAndSoundsRelativeToThePackDirectory()
    {
        // Given
        _packs.Add("pack", Pack(Quiz(ValidQuestion)));
        Write("sons/attente.mp3", Mp3Samples.Constant(100));
        WriteGlobal("""{ "formatVersion": 1, "title": "Soirée de Zoé", "sounds": { "lobby": "sons/attente.mp3" } }""");

        // When
        var global = LoadAll().Global;

        // Then
        Assert.Empty(global.Problems);
        Assert.Equal("Soirée de Zoé", global.Descriptor?.Title);
        Assert.Equal(["sons/attente.mp3"], global.Media.Select(media => media.Value));
    }

    [Fact]
    public void LoadAll_InvalidGlobalFile_ReportsEveryProblemInGlobalJsonAndKeepsThePacks()
    {
        // Given
        _packs.Add("pack", Pack(Quiz(ValidQuestion)));
        WriteGlobal($$"""{ "formatVersion": 1, "title": "{{new string('a', 41)}}", "theme": "gala", "sounds": { "buzz": "../buzz.mp3", "wrong": "sons/absent.mp3" } }""");

        // When
        var library = LoadAll();

        // Then
        Assert.Null(library.Global.Descriptor);
        Assert.Empty(library.Global.Media);
        Assert.Equal(
            [
                "PackMediaMissing global.json $.sounds.wrong media=sons/absent.mp3",
                "PackMediaOutsidePack global.json $.sounds.buzz media=../buzz.mp3",
                "PackPropertyUnknown global.json $.theme property=theme",
                "PackTextLengthOutOfRange global.json $.title max=40 min=1",
            ],
            library.Global.Problems.Select(Describe).Order(StringComparer.Ordinal));
        Assert.True(Assert.Single(library.Packs).IsValid);
    }

    [Fact]
    public void LoadAll_GlobalFileWithIntro_ReadsItsSlidesAndMedia()
    {
        // Given
        Write("intro/affiche.png", [0x89, 0x50, 0x4E, 0x47]);
        WriteGlobal("""{ "formatVersion": 1, "intro": [{ "image": "intro/affiche.png" }, { "text": "Prêts ?" }] }""");

        // When
        var global = LoadAll().Global;

        // Then
        Assert.Empty(global.Problems);
        Assert.Equal(["intro/affiche.png", null], global.Descriptor!.Intro.Select(slide => slide.Image?.Value));
        Assert.Equal(["intro/affiche.png"], global.Media.Select(media => media.Value));
    }

    [Fact]
    public void LoadAll_GlobalFileWithInvalidIntro_ReportsEachSlide()
    {
        // Given
        WriteGlobal("""{ "formatVersion": 1, "intro": [{}, { "image": "intro/absente.png" }, { "image": "a.png", "video": "b.mp4" }] }""");

        // When
        var global = LoadAll().Global;

        // Then
        Assert.Null(global.Descriptor);
        Assert.Contains("SlideEmpty global.json $.intro[0]", global.Problems.Select(problem => Describe(problem).TrimEnd()));
        Assert.Contains("PackMediaMissing global.json $.intro[1].image media=intro/absente.png", global.Problems.Select(Describe));
        Assert.Contains("SlideImageAndVideo global.json $.intro[2]", global.Problems.Select(problem => Describe(problem).TrimEnd()));
    }

    [Fact]
    public void LoadAll_GlobalFileNotJson_ReportsTheSyntaxError()
    {
        // Given
        WriteGlobal("""{ "formatVersion": 1, """);

        // When
        var problem = Assert.Single(LoadAll().Global.Problems);

        // Then
        Assert.Equal(PackProblemCode.PackJsonInvalid, problem.Code);
        Assert.Equal("global.json", problem.File);
    }

    private PackLibrary LoadAll() => new PackLoader(NoModeCheck).LoadAll(_packs.Root, _packs.Cache);

    private void WriteGlobal(string json) => Write("global.json", System.Text.Encoding.UTF8.GetBytes(json));

    private void Write(string file, byte[] content)
    {
        var path = Path.Combine(_packs.Root, file.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, content);
    }
}
