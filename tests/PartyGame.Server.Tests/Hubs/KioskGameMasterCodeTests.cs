using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using PartyGame.Contracts;
using PartyGame.Server.Hubs;
using PartyGame.Tests.Shared.Leaks;

namespace PartyGame.Server.Tests.Hubs;

public sealed class KioskGameMasterCodeTests : IAsyncDisposable
{
    private const string Code = "482913";

    private const string OptionSetting = "GameMaster:ShowCodeOnLocalDisplay";

    private static readonly Secret _code = new(Code, Audience.AllButGameMaster);

    private readonly TempDirectory _logs = new();
    private WebApplicationFactory<Program>? _factory;

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    public async ValueTask DisposeAsync()
    {
        if (_factory is not null)
        {
            await _factory.DisposeAsync();
        }

        _logs.Dispose();
    }

    [Theory]
    [InlineData("127.0.0.1")]
    [InlineData("::1")]
    [InlineData("::ffff:127.0.0.1")]
    public async Task Announce_DisplayOfThisMachineWithTheOptionOn_ReceivesTheCode(string address)
    {
        // Given: the kiosk of the Pi
        var factory = Start(showCode: true);
        await using var display = await HubClients.ConnectAsync(factory, configureRequest: From(address));
        using var toDisplay = new ReceivedSnapshots(display);

        // When
        await AnnounceAsync(display, Role.Display);

        // Then
        await HubClients.FlushAsync<GameHub>(factory, display);
        Assert.Equal(Code, Assert.Single(toDisplay.GameMasterCodes).Code);
    }

    public static TheoryData<string?, string?> NotTheKiosk => new()
    {
        // Another device of the network.
        { "192.168.1.42", null },

        // An address the server does not know.
        { null, null },

        // A proxy on this machine, such as the one of Vite, relays every device of the network.
        { "127.0.0.1", "X-Forwarded-For" },
        { "127.0.0.1", "Forwarded" },
    };

    [Theory]
    [MemberData(nameof(NotTheKiosk))]
    public async Task Announce_DisplayNotOfThisMachine_NeverReceivesTheCode(string? address, string? proxyHeader)
    {
        // Given
        var factory = Start(showCode: true);
        await using var display = await HubClients.ConnectAsync(factory, configureRequest: request =>
        {
            From(address)(request);
            if (proxyHeader is not null)
            {
                request.Headers[proxyHeader] = "192.168.1.42";
            }
        });
        using var toDisplay = new ReceivedSnapshots(display);

        // When
        await AnnounceAsync(display, Role.Display);

        // Then
        await HubClients.FlushAsync<GameHub>(factory, display);
        Assert.Empty(toDisplay.GameMasterCodes);
        LeakAssert.NoSecretReceived(Viewer.Display, toDisplay.Messages, _code);
    }

    [Fact]
    public async Task Announce_DisplayOfThisMachineWithTheOptionOff_NeverReceivesTheCode()
    {
        // Given: a PC started by scripts/start.ps1, its TV screen opened on the host itself
        var factory = Start(showCode: false);
        await using var display = await HubClients.ConnectAsync(factory, configureRequest: From("127.0.0.1"));
        using var toDisplay = new ReceivedSnapshots(display);

        // When
        await AnnounceAsync(display, Role.Display);

        // Then
        await HubClients.FlushAsync<GameHub>(factory, display);
        Assert.Empty(toDisplay.GameMasterCodes);
        LeakAssert.NoSecretReceived(Viewer.Display, toDisplay.Messages, _code);
    }

    [Fact]
    public async Task JoinGame_PlayerOfThisMachine_NeverReceivesTheCode()
    {
        // Given
        var factory = Start(showCode: true);
        await using var zoe = await HubClients.ConnectAsync(factory, configureRequest: From("127.0.0.1"));
        using var toZoe = new ReceivedSnapshots(zoe);

        // When
        var result = await zoe.InvokeAsync<JoinResult>(GameHub.JoinGame, new JoinRequest("Zoé"), Ct);

        // Then
        Assert.Null(result.Refusal);
        await HubClients.FlushAsync<GameHub>(factory, zoe);
        Assert.Empty(toZoe.GameMasterCodes);
        LeakAssert.NoSecretReceived(Viewer.PhoneOf("Zoé"), toZoe.Messages, _code);
    }

    private static Action<HttpRequest> From(string? address) =>
        request => request.HttpContext.Connection.RemoteIpAddress = address is null ? null : IPAddress.Parse(address);

    private static async Task AnnounceAsync(HubConnection connection, Role role)
    {
        var result = await connection.InvokeAsync<AnnouncementResult>(GameHub.Announce, new Announcement(role, GameMasterCode: null), Ct);
        Assert.Null(result.Refusal);
    }

    private WebApplicationFactory<Program> Start(bool showCode) =>
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder => builder
            .UseScratchDirectory(_logs.Path)
            .UseSetting("GameMaster:Code", Code)
            .UseSetting(OptionSetting, showCode ? "true" : "false"));
}
