// The sounds of the build, played when the pack has none of its own: no request leaves the network.
import builtInAllAnswered from '../assets/sounds/all-answered.wav';
import builtInBuzz from '../assets/sounds/buzz.wav';
import builtInCorrect from '../assets/sounds/correct.wav';
import builtInFinalCountdown from '../assets/sounds/final-countdown.wav';
import builtInLobby from '../assets/sounds/lobby.wav';
import builtInPlayerJoined from '../assets/sounds/player-joined.wav';
import builtInPodium from '../assets/sounds/podium.wav';
import builtInReveal from '../assets/sounds/reveal.wav';
import builtInRoundIntro from '../assets/sounds/round-intro.wav';
import builtInTick from '../assets/sounds/tick.wav';
import builtInTimeUp from '../assets/sounds/time-up.wav';
import builtInWrong from '../assets/sounds/wrong.wav';
import { playbackAt } from '../shared/audio/playbackAt';
import type { DisplayRoundView, DisplaySnapshot, DisplaySounds } from '../shared/contracts';
import { reportError } from '../shared/errors/errorReporting';

/** Every sound of the TV screen but the excerpts, named as the sounds of a pack. */
export type Sound = Exclude<keyof DisplaySounds, 'enabled'>;

/** The jingles of the key moments of the game. */
export type Jingle = 'roundIntro' | 'reveal' | 'podium';

/** The sounds of what happens in the play, which a snapshot tells by its difference with the one before. */
export type PlaySound = 'buzz' | 'correct' | 'wrong' | 'timeUp' | 'allAnswered' | 'playerJoined';

/** A sound played once: a jingle or a sound of the play. */
export type Effect = Jingle | PlaySound;

/** Moderate: the music of the lobby and the ticking stay under the voices in the room. */
const loopVolume = 0.35;

/** The length of the countdown that ends a question, which starts as the ticking stops. */
export const finalCountdownMs = 3_000;

/** Short enough to go over the start of an excerpt, which resumes 500 ms after a judgement. */
const overExcerpts: ReadonlySet<string> = new Set<Effect>(['buzz', 'correct', 'wrong']);

const builtIn: Readonly<Record<Sound, string>> = {
    lobby: builtInLobby,
    roundIntro: builtInRoundIntro,
    reveal: builtInReveal,
    podium: builtInPodium,
    tick: builtInTick,
    finalCountdown: builtInFinalCountdown,
    timeUp: builtInTimeUp,
    allAnswered: builtInAllAnswered,
    buzz: builtInBuzz,
    correct: builtInCorrect,
    wrong: builtInWrong,
    playerJoined: builtInPlayerJoined,
};

const urlOf = (sounds: DisplaySounds, sound: Sound): string => sounds[sound] ?? builtIn[sound];

/**
 * The screen of `snapshot` that has a jingle, as a key of its own: the introduction of a round, the
 * reveal of an answer, whatever the mode, or the podium. Null for any other screen.
 */
export function jingleScreen(
    snapshot: DisplaySnapshot,
): { readonly jingle: Jingle; readonly key: string } | null {
    const { phase, round, roundView } = snapshot;
    if (phase === 'RoundIntro' && round) {
        return { jingle: 'roundIntro', key: `roundIntro/${round.roundId}` };
    }
    // A top reveals its ranking answer by answer: each one revealed is a screen of its own.
    if (phase === 'Round' && round && roundView?.type === 'top') {
        const revealed = roundView.answers.filter((answer) => answer.text !== null).length;
        return revealed === 0
            ? null
            : {
                  jingle: 'reveal',
                  key: `reveal/${round.roundId}/${roundView.questionNumber}/${revealed}`,
              };
    }
    // Every mode names the reveal of its step the same way.
    if (phase === 'Round' && round && roundView?.phase === 'Revealed') {
        return { jingle: 'reveal', key: `reveal/${round.roundId}` };
    }
    return phase === 'Finished' ? { jingle: 'podium', key: 'podium' } : null;
}

/** The question or the track a round view shows. */
const stepOf = (view: DisplayRoundView): number =>
    view.type === 'blindtest' ? view.trackNumber : view.questionNumber;

/** How many things `player` has found in `view`: an answer, answers of a top, a title or an artist. */
function findsOf(view: DisplayRoundView, player: string): number {
    switch (view.type) {
        case 'buzzer':
            return view.foundBy === player ? 1 : 0;
        case 'top':
            return view.answers.filter((answer) => answer.foundBy === player).length;
        case 'blindtest':
            return [view.titleFoundBy, view.artistFoundBy].filter((found) => found === player)
                .length;
        default:
            return 0;
    }
}

/**
 * What happened in the play from `previous` to `current`: a player who joined the lobby, the
 * buzzer won, the player who had the hand judged, or the answers locked. Null for anything else.
 */
export function playSound(previous: DisplaySnapshot, current: DisplaySnapshot): PlaySound | null {
    if (previous.phase === 'Lobby' && current.phase === 'Lobby') {
        const known = new Set(previous.players.map((player) => player.id));
        return current.players.some((player) => !known.has(player.id)) ? 'playerJoined' : null;
    }
    const before = previous.roundView;
    const after = current.roundView;
    if (
        !before ||
        !after ||
        before.type !== after.type ||
        previous.round?.roundId !== current.round?.roundId ||
        stepOf(before) !== stepOf(after)
    ) {
        return null;
    }
    if ('winner' in before && 'winner' in after) {
        // The hand is over: judged, or the answer revealed while the player had it.
        if (before.phase === 'Answering' && before.winner !== null && after.phase !== 'Answering') {
            return findsOf(after, before.winner) > findsOf(before, before.winner)
                ? 'correct'
                : 'wrong';
        }
        return after.phase === 'Answering' && before.phase !== 'Answering' ? 'buzz' : null;
    }
    if ('answersCloseAt' in after && after.phase === 'Locked' && before.phase !== 'Locked') {
        return after.answeredCount === after.participantCount ? 'allAnswered' : 'timeUp';
    }
    return null;
}

/**
 * Whether an excerpt of a blind test plays at `serverNow`, or is about to, in the round or in the
 * preview of a pack: it has the sound to itself.
 */
export function excerptActive(snapshot: DisplaySnapshot, serverNow: number): boolean {
    return [snapshot.roundView, snapshot.preview?.view].some((view) => {
        if (!view || !('playback' in view) || view.playback.startsAt === null) {
            return false;
        }
        return playbackAt(view.playback, serverNow).position < view.playback.end;
    });
}

/**
 * The end of the countdown of the question `snapshot` shows, in milliseconds on the clock of the
 * server, while the players answer against it. Null otherwise.
 */
export function countdownEnd(snapshot: DisplaySnapshot): number | null {
    const view = snapshot.roundView;
    return snapshot.phase === 'Round' &&
        view &&
        'answersCloseAt' in view &&
        view.phase === 'Answering'
        ? view.answersCloseAt
        : null;
}

/** Whether the game master lets the TV screen play its sounds now: never during a pause. */
function soundsAllowed(snapshot: DisplaySnapshot): boolean {
    return snapshot.sounds.enabled && snapshot.pausedAt === null;
}

/**
 * Picks the sound each snapshot calls for, once: what happened in the play since the snapshot
 * before, else the jingle of a new screen. Another snapshot of the same screen plays nothing, and
 * neither does the snapshot the page opens on, which tells what was there before.
 */
export class SoundCues {
    /** The last snapshot, undefined before the first one. */
    #previous: DisplaySnapshot | undefined = undefined;
    /** The key of the last screen. */
    #screen: string | null = null;

    /** The sound to start for `snapshot`, at `serverNow` on the clock of the server, or null. */
    next(snapshot: DisplaySnapshot, serverNow: number): Effect | null {
        const previous = this.#previous;
        const screen = jingleScreen(snapshot);
        const newScreen = (screen?.key ?? null) !== this.#screen;
        this.#previous = snapshot;
        this.#screen = screen?.key ?? null;
        if (previous === undefined || !soundsAllowed(snapshot)) {
            return null;
        }
        // A judgement that reveals the answer says it all: no jingle after it.
        const played = playSound(previous, snapshot);
        if (played !== null) {
            return played;
        }
        return newScreen && screen && !excerptActive(snapshot, serverNow) ? screen.jingle : null;
    }
}

/**
 * One `<audio>` element of the page, created on first use, hidden, for the tests to read its
 * state. A sound that cannot be read is reported to the server, which logs it, once per file.
 */
class Channel {
    readonly #name: string;
    #audio: HTMLAudioElement | null = null;
    readonly #reported = new Set<string>();

    /** `name` tells the element apart in the page, as its `data-audio`. */
    constructor(name: string) {
        this.#name = name;
    }

    /** Plays `url` from its start, or goes on if `restart` is false and it plays already. */
    play(
        url: string,
        { loop, volume, restart }: { loop: boolean; volume: number; restart: boolean },
    ) {
        const audio = this.#element();
        const source = new URL(url, location.href).href;
        if (!restart && audio.src === source && !audio.paused) {
            return;
        }
        audio.src = source;
        audio.loop = loop;
        audio.volume = volume;
        // Refused while the audio is locked: a loop starts with the next snapshot after the click
        // on « Démarrer », a sound played once is simply missed. Interrupted by another sound or a
        // pause, it needs nothing. A file that cannot be read fires an error.
        audio.play().catch(() => {});
    }

    stop(): void {
        this.#audio?.pause();
    }

    #element(): HTMLAudioElement {
        if (this.#audio === null) {
            const audio = document.createElement('audio');
            audio.hidden = true;
            audio.dataset.audio = this.#name;
            audio.preload = 'auto';
            audio.addEventListener('error', () => {
                if (!this.#reported.has(audio.src)) {
                    this.#reported.add(audio.src);
                    reportError('Error', new Error(`Sound could not be played: ${audio.src}`));
                }
            });
            document.body.append(audio);
            this.#audio = audio;
        }
        return this.#audio;
    }
}

/**
 * Plays the sounds of the TV screen apart from the excerpts, on two `<audio>` elements: one for the
 * loops (the music of the lobby, the ticking of a countdown), one for the sounds played once (the
 * jingles and the sounds of the play), each one cutting the one before.
 */
export class AmbientSound {
    readonly #cues = new SoundCues();
    readonly #loop = new Channel('loop');
    readonly #effect = new Channel('effect');
    /** The sound played once that plays, or played last. */
    #playing: Effect | 'finalCountdown' | null = null;
    #countdownTimer: ReturnType<typeof setTimeout> | undefined = undefined;
    /** The end of the countdown whose final seconds have started: they never start twice. */
    #countdownStarted: number | null = null;

    /** Plays what `snapshot` calls for at `serverNow`, on the clock of the server. */
    update(snapshot: DisplaySnapshot, serverNow: number): void {
        const allowed = soundsAllowed(snapshot);
        const excerpt = excerptActive(snapshot, serverNow);
        const end = allowed ? countdownEnd(snapshot) : null;
        this.#schedule(snapshot.sounds, end, serverNow);

        if (!allowed || excerpt) {
            this.#loop.stop();
        } else if (snapshot.phase === 'Lobby') {
            this.#loop.play(urlOf(snapshot.sounds, 'lobby'), {
                loop: true,
                volume: loopVolume,
                restart: false,
            });
        } else if (end !== null && serverNow < end - finalCountdownMs) {
            this.#loop.play(urlOf(snapshot.sounds, 'tick'), {
                loop: true,
                volume: loopVolume,
                restart: false,
            });
        } else {
            this.#loop.stop();
        }

        const effect = this.#cues.next(snapshot, serverNow);
        if (effect !== null) {
            this.#play(snapshot.sounds, effect);
        } else if (
            !allowed ||
            (excerpt && this.#playing !== null && !overExcerpts.has(this.#playing))
        ) {
            this.#playing = null;
            this.#effect.stop();
        }
    }

    #play(sounds: DisplaySounds, sound: Effect | 'finalCountdown'): void {
        this.#playing = sound;
        this.#effect.play(urlOf(sounds, sound), { loop: false, volume: 1, restart: true });
    }

    /**
     * Starts the final seconds of the countdown that ends at `end` on time, once. A page that opens
     * past their start does not play them.
     */
    #schedule(sounds: DisplaySounds, end: number | null, serverNow: number): void {
        clearTimeout(this.#countdownTimer);
        this.#countdownTimer = undefined;
        if (end === null || end === this.#countdownStarted) {
            return;
        }
        const delay = end - finalCountdownMs - serverNow;
        if (delay >= 0) {
            this.#countdownTimer = setTimeout(() => {
                this.#countdownStarted = end;
                this.#loop.stop();
                this.#play(sounds, 'finalCountdown');
            }, delay);
        }
    }
}
