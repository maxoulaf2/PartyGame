import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import type {
    BlindTestDisplayView,
    BuzzerDisplayView,
    DisplayPlayer,
    DisplaySnapshot,
    GameId,
    PlayerId,
    QuizDisplayView,
    RoundId,
    RoundInfo,
    TopDisplayView,
} from '../shared/contracts';
import { AmbientSound, SoundCues, finalCountdownMs } from './ambientSound';

const now = 1_000_000;

const round: RoundInfo = {
    roundId: '0f8fad5b-d9cb-469f-a165-70867728950e' as RoundId,
    number: 1,
    count: 2,
    title: 'Échauffement',
    mode: 'quiz',
    description: null,
};

const lobby: DisplaySnapshot = {
    gameId: '6f9619ff-8b86-d011-b42d-00cf4fc964ff' as GameId,
    version: 1,
    phase: 'Lobby',
    joinAddress: '192.168.1.42',
    players: [],
    packTitle: 'Soirée',
    round: null,
    roundView: null,
    slide: null,
    ranking: [],
    joinCodeShown: false,
    preview: null,
    finishedAt: null,
    pausedAt: null,
    gameTitle: null,
    teams: [],
    teamRanking: [],
    bestPlayers: [],
    sounds: {
        enabled: true,
        lobby: null,
        reveal: null,
        podium: null,
        finalCountdown: null,
        timeUp: null,
        allAnswered: null,
        buzz: null,
        correct: null,
        wrong: null,
        playerJoined: null,
    },
};

const intro: DisplaySnapshot = { ...lobby, version: 2, phase: 'RoundIntro', round };

function quiz(
    phase: QuizDisplayView['phase'],
    questionNumber = 1,
    { answersCloseAt = null, answeredCount = 0 }: Partial<QuizDisplayView> = {},
): DisplaySnapshot {
    const view: QuizDisplayView = {
        type: 'quiz',
        questionNumber,
        questionCount: 2,
        phase,
        text: 'Question ?',
        imageUrl: null,
        imageFullScreen: false,
        choices: [
            { letter: 'A', text: 'Oui' },
            { letter: 'B', text: 'Non' },
        ],
        shownChoiceCount: 0,
        answersCloseAt,
        answeredCount,
        participantCount: 1,
        reveal: null,
    };
    return { ...lobby, version: 3, phase: 'Round', round, roundView: view };
}

function blindTest(
    phase: BlindTestDisplayView['phase'],
    startsAt: number | null,
    found: Partial<BlindTestDisplayView> = {},
): DisplaySnapshot {
    const view: BlindTestDisplayView = {
        type: 'blindtest',
        trackNumber: 1,
        trackCount: 2,
        phase,
        playback: { url: '/media/abc', position: 0, end: 30, startsAt },
        winner: null,
        queue: [],
        titleFoundBy: null,
        artistFoundBy: null,
        title: null,
        artist: null,
        imageUrl: null,
        ...found,
    };
    return { ...lobby, version: 4, phase: 'Round', round, roundView: view };
}

/** The sounds `snapshots` start, one after the other. */
function sounds(...snapshots: DisplaySnapshot[]) {
    const cues = new SoundCues();
    return snapshots.map((snapshot) => cues.next(snapshot, now));
}

function top(
    found: readonly string[],
    phase: TopDisplayView['phase'] = 'Open',
    winner: string | null = null,
    questionNumber = 1,
): DisplaySnapshot {
    const answers = ['Inde', 'Chine', 'États-Unis'];
    const view: TopDisplayView = {
        type: 'top',
        questionNumber,
        questionCount: 2,
        phase,
        text: 'Les pays les plus peuplés',
        imageUrl: null,
        imageFullScreen: false,
        answers: answers.map((text, index) => ({
            rank: index + 1,
            text: phase === 'Revealed' || found.includes(text) ? text : null,
            points: 200,
            revealed: phase === 'Revealed' || found.includes(text),
            foundBy: found.includes(text) ? 'Zoé' : null,
        })),
        winner,
        queue: [],
    };
    return { ...lobby, version: 3, phase: 'Round', round, roundView: view };
}

describe('SoundCues', () => {
    it('plays the jingle of each key screen as it comes, none for the introduction of a round', () => {
        expect(
            sounds(lobby, intro, quiz('Answering'), quiz('Revealed'), {
                ...lobby,
                phase: 'Finished',
            }),
        ).toEqual([null, null, null, 'reveal', 'podium']);
    });

    it('plays a jingle once per screen, whatever the snapshots during it', () => {
        const revealed = quiz('Revealed');
        expect(
            sounds(lobby, revealed, { ...revealed, version: 4 }, { ...revealed, version: 5 }),
        ).toEqual([null, 'reveal', null, null]);
    });

    it('plays the reveal of every question of a round', () => {
        expect(
            sounds(
                quiz('Answering'),
                quiz('Revealed'),
                quiz('Presentation', 2),
                quiz('Revealed', 2),
            ),
        ).toEqual([null, 'reveal', null, 'reveal']);
    });

    it('plays the reveal of each answer of a top as it is found, and of the rest', () => {
        expect(
            sounds(
                top([]),
                top([]),
                top(['Chine']),
                top(['Chine']),
                top(['Chine', 'Inde']),
                top(['Chine', 'Inde'], 'Revealed'),
            ),
        ).toEqual([null, null, 'reveal', null, 'reveal', 'reveal']);
    });

    it('plays nothing for the screen the page opens on', () => {
        expect(sounds(quiz('Revealed'))).toEqual([null]);
    });

    it('plays no jingle while an excerpt plays, nor once the screen has passed', () => {
        const listening = blindTest('Listening', now - 5_000);
        const revealedWhilePlaying = blindTest('Revealed', now - 5_000);
        expect(
            sounds(listening, revealedWhilePlaying, { ...revealedWhilePlaying, version: 5 }),
        ).toEqual([null, null, null]);
    });

    it('plays the reveal of an excerpt over or stopped', () => {
        expect(sounds(blindTest('Answering', null), blindTest('Revealed', now - 60_000))).toEqual([
            null,
            'reveal',
        ]);
    });

    it('plays nothing while the sounds are off or the game paused', () => {
        const revealed = quiz('Revealed');
        const off = { ...revealed, sounds: { ...revealed.sounds, enabled: false } };
        const paused = { ...revealed, pausedAt: now };
        expect(sounds(lobby, off)).toEqual([null, null]);
        expect(sounds(lobby, paused, revealed)).toEqual([null, null, null]);
    });
});

function player(id: number, isConnected = true): DisplayPlayer {
    return { id: `player-${id}` as PlayerId, nickname: `Joueur ${id}`, isConnected, teamId: null };
}

function buzzer(
    phase: BuzzerDisplayView['phase'],
    winner: string | null = null,
    foundBy: string | null = null,
): DisplaySnapshot {
    const view: BuzzerDisplayView = {
        type: 'buzzer',
        questionNumber: 1,
        questionCount: 2,
        phase,
        text: 'Question ?',
        imageUrl: null,
        imageFullScreen: false,
        winner,
        queue: [],
        answer: phase === 'Revealed' ? 'Réponse' : null,
        foundBy,
    };
    return { ...lobby, version: 3, phase: 'Round', round, roundView: view };
}

describe('SoundCues, sounds of the play', () => {
    it('pops when a new player joins the lobby, not when one comes back', () => {
        const one = { ...lobby, players: [player(1)] };
        const away = { ...lobby, players: [player(1, false)] };
        const two = { ...lobby, players: [player(1), player(2)] };
        expect(sounds(lobby, one, away, one, two)).toEqual([
            null,
            'playerJoined',
            null,
            null,
            'playerJoined',
        ]);
    });

    it('rings the buzzer once a winner has the hand, not on the screen the page opens on', () => {
        expect(sounds(buzzer('Open'), buzzer('Answering', 'Zoé'))).toEqual([null, 'buzz']);
        expect(sounds(buzzer('Answering', 'Zoé'), buzzer('Answering', 'Zoé'))).toEqual([
            null,
            null,
        ]);
    });

    it('says whether the player who had the hand was right, instead of the reveal', () => {
        expect(
            sounds(
                buzzer('Answering', 'Zoé'),
                buzzer('Revealed', null, 'Zoé'),
                buzzer('Revealed', null, 'Zoé'),
            ),
        ).toEqual([null, 'correct', null]);
        expect(sounds(buzzer('Answering', 'Zoé'), buzzer('Open'))).toEqual([null, 'wrong']);
        // Revealed by the game master once nobody may buzz any more: the jingle.
        expect(sounds(buzzer('Answering', 'Zoé'), buzzer('Closed'), buzzer('Revealed'))).toEqual([
            null,
            'wrong',
            'reveal',
        ]);
    });

    it('judges a top by the answers its winner found', () => {
        expect(
            sounds(
                top([], 'Open'),
                top([], 'Answering', 'Zoé'),
                top(['Chine'], 'Open'),
                top(['Chine'], 'Answering', 'Zoé'),
                top(['Chine'], 'Open'),
            ),
        ).toEqual([null, 'buzz', 'correct', 'buzz', 'wrong']);
    });

    it('judges a blind test over the excerpt that resumes', () => {
        const resumes = blindTest('Listening', now + 500, { titleFoundBy: 'Zoé' });
        expect(sounds(blindTest('Answering', null, { winner: 'Zoé' }), resumes)).toEqual([
            null,
            'correct',
        ]);
    });

    it('tells the answers locked by everybody from those locked by the countdown', () => {
        const running = quiz('Answering', 1, { answersCloseAt: now + 10_000 });
        expect(sounds(running, quiz('Locked', 1, { answeredCount: 1 }))).toEqual([
            null,
            'allAnswered',
        ]);
        expect(sounds(running, quiz('Locked'))).toEqual([null, 'timeUp']);
        expect(sounds(quiz('Presentation'), quiz('Locked', 1, { answeredCount: 1 }))).toEqual([
            null,
            'allAnswered',
        ]);
    });

    it('plays nothing when the step changes under the hand of a player', () => {
        expect(sounds(top([], 'Answering', 'Zoé'), top([], 'Ready', null, 2))).toEqual([
            null,
            null,
        ]);
    });
});

/** An `<audio>` element of the page, as far as the sounds use it. */
interface FakeAudio {
    src: string;
    paused: boolean;
    loop: boolean;
    volume: number;
    dataset: Record<string, string>;
}

describe('AmbientSound', () => {
    let elements: FakeAudio[];
    const channel = (name: string) => elements.find((audio) => audio.dataset.audio === name);

    beforeEach(() => {
        vi.useFakeTimers();
        elements = [];
        vi.stubGlobal('location', { href: 'http://tv.local/display/' });
        vi.stubGlobal('document', {
            body: { append: () => {} },
            createElement: () => {
                const audio = {
                    src: '',
                    paused: true,
                    loop: false,
                    volume: 1,
                    hidden: false,
                    preload: '',
                    dataset: {},
                    addEventListener: () => {},
                    play() {
                        this.paused = false;
                        return Promise.resolve();
                    },
                    pause() {
                        this.paused = true;
                    },
                };
                elements.push(audio);
                return audio;
            },
        });
    });

    afterEach(() => {
        vi.useRealTimers();
        vi.unstubAllGlobals();
    });

    it('stays silent during the countdown, then plays its final seconds on time', () => {
        const ambient = new AmbientSound();
        const end = now + 10_000;
        ambient.update(quiz('Answering', 1, { answersCloseAt: end }), now);
        expect(channel('loop')).toBeUndefined();

        vi.advanceTimersByTime(10_000 - finalCountdownMs - 1);
        expect(channel('effect')).toBeUndefined();
        vi.advanceTimersByTime(1);
        expect(channel('effect')?.src).toContain('final-countdown');
    });

    it('plays no final seconds on a page opened past their start, nor during a pause', () => {
        const ambient = new AmbientSound();
        const end = now + finalCountdownMs - 1;
        ambient.update(quiz('Answering', 1, { answersCloseAt: end }), now);
        vi.runAllTimers();
        expect(channel('loop')).toBeUndefined();
        expect(channel('effect')).toBeUndefined();

        const paused = { ...quiz('Answering', 1, { answersCloseAt: now + 10_000 }), pausedAt: now };
        ambient.update(paused, now);
        vi.runAllTimers();
        expect(channel('effect')).toBeUndefined();
    });

    it('keeps silent over the introduction, then plays the music of the lobby', () => {
        const ambient = new AmbientSound();
        const slide = { number: 1, count: 1, imageUrl: null, videoUrl: null, text: 'Bienvenue' };
        ambient.update({ ...lobby, slide }, now);
        ambient.update({ ...lobby, slide, players: [player(1)] }, now);
        expect(channel('loop')).toBeUndefined();
        expect(channel('effect')).toBeUndefined();

        ambient.update({ ...lobby, players: [player(1)] }, now);
        expect(channel('loop')?.src).toContain('lobby');
    });

    it('pops over the music of the lobby', () => {
        const ambient = new AmbientSound();
        ambient.update(lobby, now);
        ambient.update({ ...lobby, players: [player(1)] }, now);
        expect(channel('loop')).toMatchObject({ paused: false });
        expect(channel('loop')?.src).toContain('lobby');
        expect(channel('effect')?.src).toContain('player-joined');
    });
});
