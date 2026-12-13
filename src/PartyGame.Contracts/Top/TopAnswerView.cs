namespace PartyGame.Contracts.Top;

/// <summary>
/// An answer of the ranking of a top question, as a view shows it.
/// </summary>
/// <param name="Rank">The rank of the answer, from 1.</param>
/// <param name="Text">
/// The answer, or <see langword="null"/> on the TV screen while it is hidden: the console always has it.
/// </param>
/// <param name="Points">What the answer earns whoever finds it, from its rank.</param>
/// <param name="Revealed">Whether the answer is revealed, found by a player or shown by the game master.</param>
/// <param name="FoundBy">The nickname of the player who found it, or <see langword="null"/>.</param>
public sealed record TopAnswerView(int Rank, string? Text, int Points, bool Revealed, string? FoundBy);
