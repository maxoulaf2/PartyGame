using PartyGame.Tests.Shared.Audio;
using static PartyGame.Content.Tests.TestPacks;

namespace PartyGame.Content.Tests;

/// <summary>
/// The checks of the sounds of a pack, which replace those of the build: MP3 files of the pack, like the excerpts.
/// </summary>
public sealed class PackSoundsProblemsTests : IDisposable
{
    private static readonly byte[] _jingle = Mp3Samples.Constant(100);

    private readonly TestPacks _packs = new();

    public void Dispose() => _packs.Dispose();

    [Fact]
    public void Load_PackWithReadableSounds_IsValidAndListsThem()
    {
        // When
        var pack = Load("""{ "lobby": "sons/attente.mp3", "podium": "sons/podium.mp3", "buzz": "sons/buzz.mp3" }""", "sons/attente.mp3", "sons/podium.mp3", "sons/buzz.mp3");

        // Then
        Assert.Empty(Describe(pack));
        Assert.Equal(["sons/attente.mp3", "sons/buzz.mp3", "sons/podium.mp3"], pack.Media.Select(media => media.Value).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Load_SoundMissingOrNotAnMp3_IsReportedAtItsPathInTheDescriptor()
    {
        // When
        var pack = Load("""{ "lobby": "sons/absent.mp3", "tick": "sons/tictac.wav" }""", "sons/tictac.wav");

        // Then
        Assert.False(pack.IsValid);
        Assert.Equal(
            [
                "PackMediaMissing pack.json $.sounds.lobby media=sons/absent.mp3",
                "PackMediaTypeUnsupported pack.json $.sounds.tick expected=audio extension=.wav media=sons/tictac.wav",
            ],
            Describe(pack).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Load_UnknownSound_IsReported()
    {
        // When
        var pack = Load("""{ "victory": "sons/victoire.mp3" }""", "sons/victoire.mp3");

        // Then
        Assert.Equal(["PackPropertyUnknown pack.json $.sounds.victory property=victory"], Describe(pack));
    }

    private LoadedPack Load(string sounds, params string[] files)
    {
        var descriptor = $$"""{ "formatVersion": 1, "title": "Pack de test", "rounds": [{{Quiz(ValidQuestion)}}], "sounds": {{sounds}} }""";
        var folder = _packs.Add("pack", descriptor, files);
        foreach (var file in files)
        {
            File.WriteAllBytes(Path.Combine(folder, file.Replace('/', Path.DirectorySeparatorChar)), _jingle);
        }

        return new PackLoader(NoModeCheck).Load(folder);
    }
}
