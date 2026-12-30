namespace PartyGame.Contracts;

/// <summary>
/// The images of the question in progress on the game master console, whatever its game mode: the one the TV screen shows,
/// or starts with, and the one that follows it. The game master alone receives them ahead of the TV screen.
/// </summary>
/// <param name="Number">The current image, from 1.</param>
/// <param name="Count">How many images the question has, at least 1.</param>
/// <param name="Url">URL of the current image.</param>
/// <param name="NextUrl">URL of the image that follows it, or <see langword="null"/> after the last one.</param>
/// <param name="Shown">Whether the TV screen shows the current image: the game master may then change it.</param>
/// <param name="FullScreen">Whether the image fills the TV screen, over the question.</param>
public sealed record QuestionIllustration(int Number, int Count, string Url, string? NextUrl, bool Shown, bool FullScreen);
