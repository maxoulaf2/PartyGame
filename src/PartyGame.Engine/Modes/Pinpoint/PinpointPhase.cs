namespace PartyGame.Engine.Modes.Pinpoint;

/// <summary>
/// Phase of the question in progress in a <see cref="PinpointRound"/>.
/// </summary>
public enum PinpointPhase
{
    /// <summary>Only the game master sees the question.</summary>
    Presentation,

    /// <summary>The image shows: no marker is accepted yet.</summary>
    Observing,

    /// <summary>The clue shows and the countdown runs: the players put their marker.</summary>
    Answering,

    /// <summary>The markers are locked.</summary>
    Locked,

    /// <summary>The target and the markers show, and the points are awarded.</summary>
    Revealed,
}
