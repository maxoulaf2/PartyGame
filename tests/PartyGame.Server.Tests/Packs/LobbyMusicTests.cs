using PartyGame.Contracts;
using PartyGame.Contracts.Packs;
using PartyGame.Engine.Packs;
using PartyGame.Engine.State;
using PartyGame.Server.Packs;

namespace PartyGame.Server.Tests.Packs;

/// <summary>
/// The music of the lobby a pack defines, served before the game starts, while no other file of the pack is.
/// </summary>
public sealed class LobbyMusicTests
{
    private static readonly MediaPath _music = new("sons/attente.mp3");

    [Fact]
    public void Find_MusicOfThePackChosenInTheLobby_IsItsFile()
    {
        // Given: a pack without a folder in the pack directory, as a zip extracted to the cache
        var lobby = Lobby();
        var id = Assert.Single(lobby.Media.Files).Key;

        // When
        var file = PackMediaFiles.Find(lobby, id, "cache");

        // Then
        Assert.Equal(Path.GetFullPath(Path.Combine("cache", "soiree", "sons", "attente.mp3")), file);
    }

    [Fact]
    public void Find_UnknownIdentifierInTheLobby_IsNothing()
    {
        // When
        var file = PackMediaFiles.Find(Lobby(), new MediaId("AAAAAAAAAAAAAAAAAAAAAA"), "cache");

        // Then
        Assert.Null(file);
    }

    private static GameState Lobby()
    {
        var descriptor = new PackDescriptor { FormatVersion = 1, Title = "Soirée", Rounds = [], Sounds = new PackSounds { Lobby = _music } };
        var catalog = new PackCatalog("packs", [new CatalogPack("soiree", "Soirée", 0, descriptor, []) { Media = [_music] }]);
        return GameState.Create(new GameId(Guid.NewGuid()), "192.168.1.42", [], catalog, new Random(42));
    }
}
