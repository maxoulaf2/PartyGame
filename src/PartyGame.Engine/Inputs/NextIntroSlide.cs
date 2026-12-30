namespace PartyGame.Engine.Inputs;

/// <summary>
/// The game master moves on from the slide of the introduction shown before the lobby. Only a connection authenticated as
/// game master gets it past the hub.
/// </summary>
/// <param name="SlideNumber">The slide shown, from 1: the request is obsolete once another one is.</param>
/// <param name="SkipRest">Whether to skip every slide left, and show the lobby at once.</param>
/// <param name="ReceivedAt">Server time at which the hub received the intent.</param>
public sealed record NextIntroSlide(int SlideNumber, bool SkipRest, DateTimeOffset ReceivedAt) : Intent(ReceivedAt);
