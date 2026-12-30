namespace PartyGame.Contracts;

/// <summary>
/// The slide the TV screen shows full screen before the round announced or before the lobby, as the TV screen and the game master console see
/// it. A slide holds no secret.
/// </summary>
/// <param name="Number">Number of the slide among those shown with it, from 1.</param>
/// <param name="Count">Number of slides shown before the round, or in the introduction.</param>
/// <param name="ImageUrl">URL of its image, animated or not, or <see langword="null"/> when it has none.</param>
/// <param name="VideoUrl">URL of its video, or <see langword="null"/> when it has none.</param>
/// <param name="Text">Its text, or <see langword="null"/> when it has none.</param>
public sealed record SlideView(int Number, int Count, string? ImageUrl, string? VideoUrl, string? Text);
