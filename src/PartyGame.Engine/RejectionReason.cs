namespace PartyGame.Engine;

/// <summary>
/// Why the engine rejected an input. A rejection is a normal case, not an error: the state stays the same.
/// </summary>
public enum RejectionReason
{
    /// <summary>A timer elapsed that the current state no longer waits for.</summary>
    UnexpectedTimer,

    /// <summary>The player identifier or token is already registered, for instance when a registration is replayed.</summary>
    PlayerAlreadyJoined,

    /// <summary>The nickname is empty, too long, or contains control or invisible characters.</summary>
    NicknameInvalid,

    /// <summary>Another player already has this nickname, ignoring case and accents.</summary>
    NicknameTaken,

    /// <summary>The input concerns a player who is not registered.</summary>
    PlayerUnknown,

    /// <summary>The player is already shown as disconnected.</summary>
    PlayerAlreadyDisconnected,

    /// <summary>The player is already shown as connected.</summary>
    PlayerAlreadyConnected,

    /// <summary>The game cannot start with fewer players than the minimum.</summary>
    NotEnoughPlayers,

    /// <summary>
    /// The game is already started: a start, a choice of pack, a reload of the packs and the removal of a player are only
    /// allowed from the lobby.
    /// </summary>
    GameAlreadyStarted,

    /// <summary>The game master asks to end a game that has not started: the lobby is already there.</summary>
    GameNotStarted,

    /// <summary>
    /// The request names another game than the current one: it is obsolete, for instance sent twice or by a second game
    /// master console once the game was ended.
    /// </summary>
    GameMismatch,

    /// <summary>The catalog has no pack with this identifier, for instance one removed by a reload meanwhile.</summary>
    PackUnknown,

    /// <summary>The pack has problems: it cannot be chosen until they are fixed and the packs reloaded.</summary>
    PackInvalid,

    /// <summary>The game cannot start before the game master chooses a pack.</summary>
    PackNotSelected,

    /// <summary>The address is not one of the candidates the server offers to the game master.</summary>
    AddressUnknown,

    /// <summary>An activity of the pack has no registered game mode to play it: the game cannot start.</summary>
    GameModeMissing,

    /// <summary>An intent aimed at a round arrived while no round is in progress.</summary>
    NotInRound,

    /// <summary>
    /// The input names another round than the one in progress, or than the one that just finished: it is obsolete, for
    /// instance sent twice or by a second game master console, or aimed at the wrong round.
    /// </summary>
    RoundMismatch,

    /// <summary>The next round is asked for while the game is not between two rounds.</summary>
    NotBetweenRounds,

    /// <summary>A round is started while none is announced.</summary>
    NoRoundAnnounced,

    /// <summary>A round is started while a slide is shown before it: the game master moves on from the slides first.</summary>
    SlidesInProgress,

    /// <summary>The game master moves on from a slide while none is shown.</summary>
    NoSlideShown,

    /// <summary>
    /// The game master moves on from another slide than the one shown: the request is obsolete, for instance sent twice or by
    /// a second game master console.
    /// </summary>
    SlideMismatch,

    /// <summary>The game mode of the round in progress plays no such intent.</summary>
    IntentUnsupported,

    /// <summary>
    /// The intent names another question than the one in progress: it is obsolete, for instance delayed by the network
    /// until the next question, or aimed at the wrong question.
    /// </summary>
    QuestionMismatch,

    /// <summary>
    /// The question in progress is not in the phase the intent acts in: a part of the question shown once every choice is,
    /// an answer while the answers are not open, a reveal before they are locked, a judgment while nobody has the hand or of answers not locked or already judged, a
    /// move to the next question before the reveal, or a question skipped or revealed once revealed.
    /// </summary>
    PhaseMismatch,

    /// <summary>
    /// The answer was received after the answers closed, although the loop had not handled their lock yet: what counts is
    /// when the answer arrived.
    /// </summary>
    AnswerTooLate,

    /// <summary>The player already answered the question: only their first answer counts.</summary>
    AlreadyAnswered,

    /// <summary>
    /// The player does not take part in the question, having joined after its answers opened: they play from the next one.
    /// </summary>
    NotParticipating,

    /// <summary>The intent names a choice the question does not have.</summary>
    ChoiceUnknown,

    /// <summary>The intent names an image the question does not have.</summary>
    ImageUnknown,

    /// <summary>
    /// The player chose a choice the TV screen does not show yet: their phone unlocks it only once the game master shows it.
    /// </summary>
    ChoiceHidden,

    /// <summary>
    /// The game master shows a part of the question presented that is not the next one to show: already shown, for
    /// instance sent twice or by a second console, or a choice before the question or before the choices that precede it.
    /// </summary>
    PresentationStepMismatch,

    /// <summary>
    /// The intent of a player is numbered up to the last one accepted from them: already handled, it is sent again by a
    /// phone that lost its connection before knowing it.
    /// </summary>
    IntentAlreadyHandled,

    /// <summary>
    /// The server waits for the game master to resume the saved game or start a new one: nothing else is accepted
    /// meanwhile.
    /// </summary>
    GamePending,

    /// <summary>
    /// The decision names another game than the one found saved, or comes once the decision is made: it is obsolete, for
    /// instance sent twice or by a second game master console.
    /// </summary>
    SavedGameObsolete,

    /// <summary>The saved game cannot be resumed while media files of its pack are missing from the disk.</summary>
    SavedGameMediaMissing,

    /// <summary>
    /// The buzz or the judgment names another opening of the buzzer than the current one: it is obsolete, for instance a
    /// buzz sent again after a reconnection once the buzzer reopened, or a judgment sent twice.
    /// </summary>
    BuzzerOpeningMismatch,

    /// <summary>
    /// The buzzer does not accept buzzes: not opened, its winner already designated, or the buzz received after the end of
    /// its arbitration window.
    /// </summary>
    BuzzerClosed,

    /// <summary>The player may not buzz until the buzzer opens anew, for instance after their wrong answer.</summary>
    PlayerBlocked,

    /// <summary>The player already buzzed during this opening of the buzzer: only their first buzz counts.</summary>
    AlreadyBuzzed,

    /// <summary>
    /// The judgment awards an element of the answer already awarded, for instance the title of a track found by an earlier
    /// player: it is found once only.
    /// </summary>
    ElementAlreadyFound,

    /// <summary>The judgment awards the artist of a track played on its title only.</summary>
    ArtistMissing,

    /// <summary>The answer typed is empty once normalized (« ! », « Les »): no answer could match it.</summary>
    AnswerEmpty,

    /// <summary>The answer typed is longer than the round allows: the server never truncates it.</summary>
    AnswerTooLong,

    /// <summary>The marker is put out of the image.</summary>
    MarkerOutsideImage,

    /// <summary>The judgment accepts the answer of a player who gave none.</summary>
    PlayerWithoutAnswer,

    /// <summary>No pack is previewed: the preview ended, or never started.</summary>
    PreviewNotStarted,

    /// <summary>The TV screen shows the introduction: the start of the game and the preview of a pack wait for its end.</summary>
    IntroInProgress,

    /// <summary>The game master plays the introduction again, but <c>global.json</c> defines none.</summary>
    IntroMissing,

    /// <summary>The pack previewed has no such round, or the round no such step.</summary>
    PreviewStepUnknown,

    /// <summary>The game master pauses a game in the lobby, finished, or waiting for a saved game to be resumed.</summary>
    NotPausable,

    /// <summary>
    /// The game master pauses a game already paused, or resumes one that is not: the request is obsolete, for instance sent
    /// twice or by a second game master console.
    /// </summary>
    PauseUnchanged,

    /// <summary>The game is paused: nothing moves in a round until the game master resumes it.</summary>
    GamePaused,

    /// <summary>The game master adjusts a score in the lobby, before the game is started.</summary>
    NotAdjustable,

    /// <summary>The game master gives a player a negative score.</summary>
    ScoreNegative,

    /// <summary>
    /// The game master corrects a score that is no longer the one of the player: the request is obsolete, for instance sent
    /// twice or by a second game master console.
    /// </summary>
    ScoreObsolete,

    /// <summary>The game master changes the programme outside a game in progress: in the lobby, or once it is finished.</summary>
    NotReorderable,

    /// <summary>
    /// The game master replaces a programme that is no longer the current one: the request is obsolete, for instance sent
    /// twice or by a second game master console.
    /// </summary>
    ScheduleObsolete,

    /// <summary>The game master names a round the pack does not have.</summary>
    RoundUnknown,

    /// <summary>The game master moves or withdraws a round already played, or the current one.</summary>
    RoundFixed,

    /// <summary>The new programme does not hold exactly the rounds to come and withdrawn, each once.</summary>
    ScheduleIncomplete,

    /// <summary>The name of the team is empty, too long, or contains control or invisible characters.</summary>
    TeamNameInvalid,

    /// <summary>Another team already has this name, ignoring case and accents.</summary>
    TeamNameTaken,

    /// <summary>The game already has as many teams as it may.</summary>
    TooManyTeams,

    /// <summary>The input names a team the game does not have.</summary>
    TeamUnknown,

    /// <summary>The player can no longer choose their team, or the game has none: the game master alone moves them.</summary>
    TeamFixed,

    /// <summary>The player chose from another team than theirs: the choice is obsolete, for instance sent twice.</summary>
    TeamObsolete,

    /// <summary>The player has no team yet in a game played in teams: they take part once they chose one.</summary>
    TeamMissing,

    /// <summary>The game cannot start with a single team.</summary>
    NotEnoughTeams,

    /// <summary>The game cannot start while some players have no team.</summary>
    PlayersWithoutTeam,

    /// <summary>The game cannot start with a team without any player.</summary>
    TeamEmpty,
}
