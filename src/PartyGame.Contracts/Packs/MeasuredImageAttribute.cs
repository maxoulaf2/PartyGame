namespace PartyGame.Contracts.Packs;

/// <summary>
/// Marks a <see cref="MediaPath"/> property that references an image whose proportions the game needs, to measure
/// distances on it: the loading of the pack reads them, and refuses an image it cannot read them from.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class MeasuredImageAttribute : Attribute;
