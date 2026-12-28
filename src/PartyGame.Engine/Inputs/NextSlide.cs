using PartyGame.Contracts;

namespace PartyGame.Engine.Inputs;

/// <summary>
/// The game master moves on from the slide shown before the round announced. Only a connection authenticated as game
/// master gets it past the hub.
/// </summary>
/// <param name="RoundId">The round announced: the request is obsolete once another one is.</param>
/// <param name="SlideNumber">The slide shown, from 1: the request is obsolete once another one is.</param>
/// <param name="SkipRest">Whether to skip every slide left, and announce the round at once.</param>
/// <param name="ReceivedAt">Server time at which the hub received the intent.</param>
public sealed record NextSlide(RoundId RoundId, int SlideNumber, bool SkipRest, DateTimeOffset ReceivedAt) : Intent(ReceivedAt);
