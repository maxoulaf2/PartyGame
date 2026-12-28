namespace PartyGame.Contracts;

/// <summary>
/// The step of a pack the TV screen previews, at the request of the game master in the lobby: shown as during a game, and
/// already revealed. No player takes part in it.
/// </summary>
/// <param name="Round">The round of the pack the step belongs to.</param>
/// <param name="Step">Where the step stands among those of its round, its slides first.</param>
/// <param name="View">
/// What the game mode of the round shows on the TV screen at this step, revealed, or <see langword="null"/> at a slide
/// shown before the round.
/// </param>
/// <param name="Slide">
/// The slide shown before the round at this step, the first steps of the round when it has some, or
/// <see langword="null"/> at a step of its game mode.
/// </param>
public sealed record DisplayPreview(RoundInfo Round, RoundStep Step, DisplayRoundView? View, SlideView? Slide);
