using System.Text.Json;
using PartyGame.Contracts;
using PartyGame.Contracts.Packs;
using PartyGame.Contracts.Serialization;
using PartyGame.Engine.Packs;
using PartyGame.Engine.State;

namespace PartyGame.Engine.Tests.Lobby;

/// <summary>
/// The settings of <c>global.json</c>: the title instead of PartyGame for every role, and sounds that replace those of the
/// build unless the pack defines its own.
/// </summary>
public sealed class GlobalSettingsTests
{
    private static readonly MediaPath _globalMusic = new("ambiance/attente-generale.mp3");
    private static readonly MediaPath _globalReveal = new("ambiance/revelation-generale.mp3");
    private static readonly MediaPath _globalPodium = new("ambiance/podium-general.mp3");

    private static readonly GlobalSettings _settings = new(
        new GlobalDescriptor
        {
            FormatVersion = 1,
            Title = "Soirée de Zoé",
            Sounds = new PackSounds { Lobby = _globalMusic, Reveal = _globalReveal, Podium = _globalPodium },
        },
        [])
    {
        Media = [_globalMusic, _globalReveal, _globalPodium],
    };

    [Fact]
    public void Snapshots_GlobalTitle_IsShownToEveryRole()
    {
        // When
        var state = Loaded(Games.Pack);

        // Then
        var player = state.Players.Single();
        Assert.Equal("Soirée de Zoé", Games.Snapshots.ForDisplay(state).GameTitle);
        Assert.Equal("Soirée de Zoé", Games.Snapshots.ForGameMaster(state).GameTitle);
        Assert.Equal("Soirée de Zoé", Games.Snapshots.ForPlayer(state, player).GameTitle);
    }

    [Fact]
    public void Snapshots_WithoutGlobalFile_KeepTheNameOfTheBuild()
    {
        // When
        var state = Games.LobbyWith("Zoé");

        // Then
        Assert.Null(Games.Snapshots.ForDisplay(state).GameTitle);
    }

    [Fact]
    public void Handle_PacksLoadedWithGlobalSounds_PlaysTheGlobalMusicBeforeAnyPackIsChosen()
    {
        // Given
        var lobby = Games.LobbyWith("Zoé") with { SelectedPackId = null };

        // When: two packs, so that none is chosen at once
        var state = Games.Accepted(lobby, LoadedWithSettings(Games.Pack, Games.ValidPack("autre", "Autre soirée", Games.TwoRounds)));

        // Then
        Assert.Null(state.SelectedPackId);
        var sounds = Games.Snapshots.ForDisplay(state).Sounds;
        Assert.Equal(state.GlobalMedia.UrlOf(_globalMusic), sounds.Lobby);
        Assert.Equal(state.GlobalMedia.UrlOf(_globalReveal), sounds.Reveal);
        Assert.Null(sounds.Buzz);
    }

    [Fact]
    public void Snapshots_PackWithItsOwnSounds_WinsOverTheGlobalOnes()
    {
        // Given
        var pack = Games.SoundPack();
        var lobby = Games.Accepted(Loaded(Games.Pack, pack), Games.Select(pack.Id));

        // When
        var state = Games.PlayedUpTo(GamePhase.Round, lobby);

        // Then: the pack defines its music and its reveal, not its podium
        var sounds = Games.Snapshots.ForDisplay(state).Sounds;
        Assert.Equal(state.Media.UrlOf(Games.RevealJingle), sounds.Reveal);
        Assert.Equal(state.GlobalMedia.UrlOf(_globalPodium), sounds.Podium);
        Assert.Equal(state.Media.UrlOf(Games.BuzzSound), sounds.Buzz);
    }

    [Fact]
    public void Snapshots_GlobalSounds_NeverRevealTheirPath()
    {
        // When
        var state = Games.PlayedUpTo(GamePhase.Round, Loaded(Games.Pack));

        // Then: the round view of the fake mode does not serialize, the sounds do
        var json = JsonSerializer.Serialize(Games.Snapshots.ForDisplay(state).Sounds, ContractJsonOptions.Default);
        Assert.DoesNotContain("ambiance", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Snapshots_GlobalFileWithProblems_AreShownToTheGameMasterOnly()
    {
        // Given
        var problem = new PackProblem(PackProblemCode.PackMediaMissing, GlobalDescriptor.FileName, "$.sounds.lobby", Parameters());
        var catalog = new PackCatalog(Games.PackDirectory, [Games.Pack]) { Global = new GlobalSettings(Descriptor: null, [problem]) };

        // When
        var state = Games.Accepted(Games.LobbyWith("Zoé"), new Inputs.PacksLoaded(catalog));

        // Then
        Assert.Equal([problem], Games.Snapshots.ForGameMaster(state).PackCatalog!.GlobalProblems);
        Assert.Null(Games.Snapshots.ForDisplay(state).GameTitle);
        Assert.Empty(state.GlobalMedia.Files);
    }

    [Fact]
    public void Locate_GlobalSound_BelongsToNoRound()
    {
        // Given
        var state = Games.PlayedUpTo(GamePhase.Round, Loaded(Games.Pack));
        var id = state.GlobalMedia.Files.Single(file => file.Value == _globalReveal).Key;

        // When
        var location = new MediaLocator(Games.Modes).Locate(state, id);

        // Then
        Assert.Equal(new MediaLocation(_globalReveal, Round: null, Step: null), location);
    }

    private static GameState Loaded(params CatalogPack[] packs) => Games.Accepted(Games.LobbyWith("Zoé"), LoadedWithSettings(packs));

    private static Inputs.PacksLoaded LoadedWithSettings(params CatalogPack[] packs) =>
        new(new PackCatalog(Games.PackDirectory, [.. packs]) { Global = _settings });

    private static System.Collections.Immutable.ImmutableDictionary<string, string> Parameters() =>
        System.Collections.Immutable.ImmutableDictionary<string, string>.Empty.Add("media", "ambiance/absent.mp3");
}
