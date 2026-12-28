namespace PartyGame.Contracts.Packs;

/// <summary>
/// Marks a <see cref="MediaPath"/> property that references a video file: the loading of the pack accepts only MP4 and
/// WebM files there. Their codec is not checked: a video the TV screen cannot play is reported to the game master then.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class VideoFileAttribute : Attribute;
