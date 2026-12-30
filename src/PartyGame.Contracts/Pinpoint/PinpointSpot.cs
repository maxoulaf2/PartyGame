namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// The marker of a player on the image of a question.
/// </summary>
/// <param name="X">Its horizontal position, in percent of the width of the image, from its left edge.</param>
/// <param name="Y">Its vertical position, in percent of the height of the image, from its top edge.</param>
public sealed record PinpointSpot(double X, double Y);
