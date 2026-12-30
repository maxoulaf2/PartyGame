namespace PartyGame.Contracts;

/// <summary>
/// The game master moves on from the slide of the introduction shown before the lobby: to the next slide, or to the lobby
/// after the last one or when skipping the rest.
/// </summary>
/// <param name="SlideNumber">
/// The slide shown, from 1. A request that names another slide is obsolete (double tap, second console) and changes
/// nothing: a slide is left only once.
/// </param>
/// <param name="SkipRest">Whether to skip every slide left, and show the lobby at once.</param>
public sealed record NextIntroSlideRequest(int SlideNumber, bool SkipRest);
