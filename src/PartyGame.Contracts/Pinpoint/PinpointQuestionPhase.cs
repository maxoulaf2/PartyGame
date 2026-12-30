namespace PartyGame.Contracts.Pinpoint;

/// <summary>
/// Phase of the question in progress in a pinpoint round, as the snapshots show it to the clients.
/// </summary>
public enum PinpointQuestionPhase
{
    /// <summary>
    /// The TV screen shows the number of the question only.
    /// </summary>
    Presentation,

    /// <summary>
    /// The image shows on the TV screen and on the phones, for the players to look at it: no marker is accepted yet.
    /// </summary>
    Observing,

    /// <summary>
    /// The clue shows on the TV screen and the countdown runs: the players put their marker, until every participant
    /// confirmed theirs or the countdown ends.
    /// </summary>
    Answering,

    /// <summary>
    /// The markers are locked: the question waits for its reveal.
    /// </summary>
    Locked,

    /// <summary>
    /// The target and every marker show on the TV screen, and the points of the question are awarded.
    /// </summary>
    Revealed,
}
