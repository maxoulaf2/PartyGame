// The sounds of the build, played when the pack has none of its own: no request leaves the network.
import builtInLobby from '../assets/sounds/lobby.wav';
import builtInPodium from '../assets/sounds/podium.wav';
import builtInReveal from '../assets/sounds/reveal.wav';
import builtInRoundIntro from '../assets/sounds/round-intro.wav';
import { playbackAt } from '../shared/audio/playbackAt';
import type { DisplaySnapshot } from '../shared/contracts';
import { reportError } from '../shared/errors/errorReporting';

/** The jingles of the key moments of the game, named as the sounds of a pack. */
export type Jingle = 'roundIntro' | 'reveal' | 'podium';

/** Moderate: the music of the lobby stays under the voices in the room. */
const musicVolume = 0.35;

const builtIn: Readonly<Record<Jingle | 'lobby', string>> = {
    lobby: builtInLobby,
    roundIntro: builtInRoundIntro,
    reveal: builtInReveal,
    podium: builtInPodium,
};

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

/** Whether the game master lets the TV screen play its sounds now: never during a pause. */
function soundsAllowed(snapshot: DisplaySnapshot): boolean {
    return snapshot.sounds.enabled && snapshot.pausedAt === null;
}

/**
 * Picks the jingle of each screen, once: another snapshot of the same screen plays nothing, and
 * neither does the screen the page opens on, which was there before.
 */
export class JingleCues {
    /** The key of the last screen, undefined before the first snapshot. */
    #screen: string | null | undefined = undefined;

    /** The jingle to start for `snapshot`, at `serverNow` on the clock of the server, or null. */
    next(snapshot: DisplaySnapshot, serverNow: number): Jingle | null {
        const screen = jingleScreen(snapshot);
        const key = screen?.key ?? null;
        const opening = this.#screen === undefined;
        if (key === this.#screen) {
            return null;
        }
        this.#screen = key;
        return screen && !opening && soundsAllowed(snapshot) && !excerptActive(snapshot, serverNow)
            ? screen.jingle
            : null;
    }
}

/**
 * Plays the music of the lobby and the jingles on the TV screen, with an `<audio>` element of its
 * own, apart from the excerpts. A sound that cannot be played is reported to the server, which
 * logs it, and the screen goes on without it.
 */
export class AmbientSound {
    readonly #cues = new JingleCues();
    #audio: HTMLAudioElement | null = null;
    #playing: 'music' | 'jingle' | null = null;
    readonly #reported = new Set<string>();

    /** Plays what `snapshot` calls for at `serverNow`, on the clock of the server. */
    update(snapshot: DisplaySnapshot, serverNow: number): void {
        const jingle = this.#cues.next(snapshot, serverNow);
        if (jingle !== null) {
            this.#play(snapshot.sounds[jingle] ?? builtIn[jingle], 'jingle');
            return;
        }
        if (!soundsAllowed(snapshot) || excerptActive(snapshot, serverNow)) {
            this.#stop();
        } else if (snapshot.phase === 'Lobby') {
            this.#play(snapshot.sounds.lobby ?? builtIn.lobby, 'music');
        } else if (this.#playing === 'music') {
            this.#stop();
        }
    }

    #play(url: string, kind: 'music' | 'jingle'): void {
        const audio = this.#element();
        const source = new URL(url, location.href).href;
        if (kind === 'jingle' || audio.src !== source) {
            audio.src = source;
        } else if (!audio.paused) {
            return;
        }
        this.#playing = kind;
        audio.loop = kind === 'music';
        audio.volume = kind === 'music' ? musicVolume : 1;
        // Refused while the audio is locked: the music starts with the next snapshot after the
        // click on « Démarrer », a jingle is simply missed. Interrupted by another sound or a
        // pause, it needs nothing. A file that cannot be read fires an error.
        audio.play().catch(() => {});
    }

    #stop(): void {
        this.#playing = null;
        this.#audio?.pause();
    }

    #fail(source: string): void {
        if (!this.#reported.has(source)) {
            this.#reported.add(source);
            reportError('Error', new Error(`Ambient sound could not be played: ${source}`));
        }
    }

    /** Created on first use, in the page and hidden, for the tests to read its state. */
    #element(): HTMLAudioElement {
        if (this.#audio === null) {
            const audio = document.createElement('audio');
            audio.hidden = true;
            audio.dataset.audio = 'ambient';
            audio.preload = 'auto';
            audio.addEventListener('ended', () => (this.#playing = null));
            audio.addEventListener('error', () => this.#fail(audio.src));
            document.body.append(audio);
            this.#audio = audio;
        }
        return this.#audio;
    }
}
