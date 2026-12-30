using PartyGame.Contracts.Packs;
using PartyGame.Engine.Modes;
using PartyGame.Engine.Modes.Pinpoint;
using static PartyGame.Content.Tests.TestPacks;

namespace PartyGame.Content.Tests;

/// <summary>
/// The checks of a pinpoint round and the reading of the proportions of its images.
/// </summary>
public sealed class PinpointProblemsTests : IDisposable
{
    private readonly TestPacks _packs = new();

    public void Dispose() => _packs.Dispose();

    /// <summary>
    /// The start of an image 300 wide and 200 high in each format, up to its size. The last JPEG is stored lying down, with
    /// the orientation that stands it up: 200 wide and 300 high once shown.
    /// </summary>
    public static TheoryData<string, string, double> Headers => new()
    {
        { "a.png", "89504E470D0A1A0A 0000000D 49484452 0000012C 000000C8 08", 1.5 },
        { "a.gif", "474946383961 2C01 C800 00", 1.5 },
        { "a.webp", "52494646 00000000 57454250 56503858 0A000000 00000000 2B0100 C70000", 1.5 },
        { "a.webp", "52494646 00000000 57454250 5650384C 00000000 2F 2BC13100", 1.5 },
        { "a.webp", "52494646 00000000 57454250 56503820 00000000 000000 9D012A 2C01 C800", 1.5 },
        { "a.jpg", "FFD8 FFE00004 0000 FFC4 0003 00 FF FFC2 000B 08 00C8 012C 01 000000", 1.5 },
        { "a.jpg", "FFD8 FFE10022 457869660000 49492A0008000000 0100 1201 0300 01000000 0600 0000 00000000 FFC0 000B 08 00C8 012C 01 000000", 2.0 / 3 },
        { "a.jpg", "FFD8 FFE10022 457869660000 4D4D002A00000008 0001 0112 0003 00000001 0003 0000 00000000 FFC0 000B 08 00C8 012C 01 000000", 1.5 },
    };

    [Theory]
    [MemberData(nameof(Headers))]
    public void Load_ImageOfAPinpointQuestion_ReadsItsProportions(string name, string header, double expected)
    {
        // Given
        var folder = Add(name, header);

        // When
        var pack = Load(folder);

        // Then
        Assert.True(pack.IsValid, string.Join(Environment.NewLine, Describe(pack)));
        Assert.Equal(expected, pack.ImageRatios[new MediaPath(name)], precision: 9);
    }

    [Theory]
    [InlineData("a.png", "")]
    [InlineData("a.png", "89504E470D0A1A0A 0000000D 49484452 0000")]
    [InlineData("a.png", "89504E470D0A1A0A 0000000D 49484452 00000000 000000C8 08")]
    [InlineData("a.webp", "52494646 00000000 57454250 41424344 00000000")]
    [InlineData("a.jpg", "FFD8 FFDA 0004 0000")]
    [InlineData("a.jpg", "FFD8 FFE1FFFF 4578")]
    [InlineData("a.gif", "746578746520646520746573740000")]
    public void Load_ImageWithoutReadableProportions_IsReported(string name, string header)
    {
        var pack = Load(Add(name, header));

        Assert.Equal([$"PackImageUnreadable pack.json $.rounds[0].questions[0].image media={name}"], Describe(pack));
        Assert.Empty(pack.ImageRatios);
    }

    [Fact]
    public void Load_TargetOutOfTheImage_IsReportedAtItsPath()
    {
        var folder = _packs.Add("pack", Pack("""
            { "type": "pinpoint", "title": "Manche", "falloff": 0, "questions": [
                { "text": "Où ?", "image": "a.png", "target": { "x": 101, "y": -1, "radius": 51 } },
                { "text": "Où ?", "image": "a.png" }
            ] }
            """));

        Assert.Equal(
            [
                "PackMediaMissing pack.json $.rounds[0].questions[0].image media=a.png",
                "PackMediaMissing pack.json $.rounds[0].questions[1].image media=a.png",
                "PackPropertyMissing pack.json $.rounds[0].questions[1] property=target",
                "PackValueOutOfRange pack.json $.rounds[0].falloff max=100 min=1",
                "PackValueOutOfRange pack.json $.rounds[0].questions[0].target.radius max=50 min=0",
                "PackValueOutOfRange pack.json $.rounds[0].questions[0].target.x max=100 min=0",
                "PackValueOutOfRange pack.json $.rounds[0].questions[0].target.y max=100 min=0",
            ],
            Describe(Load(folder)).Order(StringComparer.Ordinal));
    }

    private string Add(string name, string header)
    {
        var folder = _packs.Add("pack", Pack($$"""
            { "type": "pinpoint", "title": "Manche", "questions": [{ "text": "Où ?", "image": "{{name}}", "target": { "x": 50, "y": 12.5 } }] }
            """));
        File.WriteAllBytes(Path.Combine(folder, name), Convert.FromHexString(header.Replace(" ", string.Empty, StringComparison.Ordinal)));
        return folder;
    }

    private static LoadedPack Load(string folder) => new PackLoader(new GameModes([new PinpointMode()]).Validate).Load(folder);
}
