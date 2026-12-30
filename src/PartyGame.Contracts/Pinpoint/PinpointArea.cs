namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// The place to find on the image of a question, secret until the reveal but to the game master.
/// </summary>
/// <param name="X">Its horizontal position, in percent of the width of the image, from its left edge.</param>
/// <param name="Y">Its vertical position, in percent of the height of the image, from its top edge.</param>
/// <param name="Radius">
/// The radius of the circle where a marker counts as right on it, in percent of the longest side of the image.
/// </param>
public sealed record PinpointArea(double X, double Y, double Radius);
