namespace PartyGame.Server.GameMaster;

internal sealed class GameMasterOptions
{
    public const string SectionName = "GameMaster";

    public const string CodeSetting = $"{SectionName}:{nameof(Code)}";

    // Fixed code, kept across restarts (ADR 0007). When empty, a new code is generated at each start.
    public string? Code { get; init; }

    // Sends the code to the TV screen connected from this machine, the kiosk of the Pi (ADR 0006). Set by install.sh --kiosk.
    public bool ShowCodeOnLocalDisplay { get; init; }

    public static bool IsValidCode(string? code) =>
        code is not null && code.Trim() is { Length: GameMasterCode.Length } trimmed && trimmed.All(char.IsAsciiDigit);
}
