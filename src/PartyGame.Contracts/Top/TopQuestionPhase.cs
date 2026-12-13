namespace PartyGame.Contracts.Top;

/// <summary>
/// Phase of the question in progress in a top round, as the screens show it.
/// </summary>
public enum TopQuestionPhase
{
    /// <summary>The question is announced: the game master has yet to ask it, the buzzer is closed.</summary>
    Ready,

    /// <summary>The question is asked and shows on the TV screen: the buzzer is open, until a winner is designated.</summary>
    Open,

    /// <summary>A winner has the hand: they answer out loud, the buzzer is closed.</summary>
    Answering,

    /// <summary>Every answer is revealed: found by the players, or shown by the game master.</summary>
    Revealed,
}
