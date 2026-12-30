namespace PartyGame.Engine.Modes.Pinpoint;

/// <summary>
/// The marker of a player on the image of the question in progress.
/// </summary>
/// <param name="X">Its horizontal position, in percent of the width of the image.</param>
/// <param name="Y">Its vertical position, in percent of the height of the image.</param>
/// <param name="Confirmed">Whether the player confirmed it: it no longer moves.</param>
public sealed record PinpointMarker(double X, double Y, bool Confirmed);
