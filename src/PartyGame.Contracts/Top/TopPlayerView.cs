using PartyGame.Contracts.Buzzer;

namespace PartyGame.Contracts.Top;

/// <summary>
/// What a top round shows on the phone of one player: their buzzer alone. The question and its ranking are read on the TV
/// screen.
/// </summary>
/// <param name="QuestionNumber">The question in progress, from 1.</param>
/// <param name="QuestionCount">How many questions the round has.</param>
/// <param name="Opening">The current opening of the buzzer, which a buzz names.</param>
/// <param name="Buzzer">
/// What the buzzer of this player shows. Never <see cref="BuzzerButtonState.Blocked"/>: the phone tells it from
/// <paramref name="BlockedUntil"/>.
/// </param>
/// <param name="Winner">The nickname of the player who has the hand, or <see langword="null"/>.</param>
/// <param name="QueueRank">
/// The turn of this player when <paramref name="Buzzer"/> is <see cref="BuzzerButtonState.Queued"/>, from 2, the player who
/// has the hand being the first; <see langword="null"/> otherwise.
/// </param>
/// <param name="BlockedUntil">
/// Until when this player may not buzz after their last wrong answer to the question, in server time, in milliseconds since
/// the Unix epoch, or <see langword="null"/>. It may be past already: the phone compares it to the clock of the server.
/// </param>
public sealed record TopPlayerView(
    int QuestionNumber,
    int QuestionCount,
    int Opening,
    BuzzerButtonState Buzzer,
    string? Winner,
    int? QueueRank,
    long? BlockedUntil) : PlayerRoundView;
