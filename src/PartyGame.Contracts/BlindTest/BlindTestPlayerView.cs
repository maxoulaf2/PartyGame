using PartyGame.Contracts.Buzzer;

namespace PartyGame.Contracts.BlindTest;

/// <summary>
/// What a blind test round shows on the phone of one player: their buzzer, then who has the hand and what they found. The music plays on the
/// TV screen alone: the view holds no audio.
/// </summary>
/// <param name="TrackNumber">The track in progress, from 1.</param>
/// <param name="TrackCount">How many tracks the round has.</param>
/// <param name="Opening">The current opening of the buzzer, which a buzz names.</param>
/// <param name="OpensAt">
/// When the current opening of the buzzer starts, as the music does, in server time, in milliseconds since the Unix epoch,
/// or <see langword="null"/> before the excerpt is played: the buzzer shows closed until then.
/// </param>
/// <param name="Buzzer">What the buzzer of this player shows.</param>
/// <param name="Winner">The nickname of the player who has the hand, or <see langword="null"/>.</param>
/// <param name="QueueRank">
/// The turn of this player when <paramref name="Buzzer"/> is <see cref="BuzzerButtonState.Queued"/>, from 2, the player who
/// has the hand being the first; <see langword="null"/> otherwise.
/// </param>
/// <param name="FoundTitle">Whether this player found the title of the track.</param>
/// <param name="FoundArtist">Whether this player found the artist of the track.</param>
/// <param name="Points">
/// The points the player earned with the track, 0 included, once revealed; <see langword="null"/> before. Their total is
/// <see cref="PlayerSnapshot.Score"/>.
/// </param>
public sealed record BlindTestPlayerView(
    int TrackNumber,
    int TrackCount,
    int Opening,
    long? OpensAt,
    BuzzerButtonState Buzzer,
    string? Winner,
    int? QueueRank,
    bool FoundTitle,
    bool FoundArtist,
    int? Points) : PlayerRoundView;
