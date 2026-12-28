namespace PartyGame.Contracts;

/// <summary>
/// The game master moves on from the slide shown before the round announced: to the next slide, or to the announcement
/// of the round after the last one or when skipping the rest.
/// </summary>
/// <param name="RoundId">The round announced.</param>
/// <param name="SlideNumber">
/// The slide shown, from 1. A request that names another round or another slide is obsolete (double tap, second console,
/// request sent again after a reconnection) and changes nothing: a slide is left only once.
/// </param>
/// <param name="SkipRest">Whether to skip every slide left, and announce the round at once.</param>
public sealed record NextSlideRequest(RoundId RoundId, int SlideNumber, bool SkipRest);
