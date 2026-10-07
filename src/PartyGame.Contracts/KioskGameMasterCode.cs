namespace PartyGame.Contracts;

/// <summary>
/// The code of the game master, sent to the TV screen of the kiosk alone: the screen the server shows on its own HDMI
/// output, where nobody sees the console of the server (ADR 0006). No other client ever receives it.
/// </summary>
/// <param name="Code">The code the game master types on their console, valid until the server stops.</param>
public sealed record KioskGameMasterCode(string Code);
