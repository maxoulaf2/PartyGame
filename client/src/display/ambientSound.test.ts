import { describe, expect, it } from 'vitest';
import type {
    BlindTestDisplayView,
    DisplaySnapshot,
    GameId,
    QuizDisplayView,
    RoundId,
    RoundInfo,
    TopDisplayView,
} from '../shared/contracts';
import { JingleCues } from './ambientSound';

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
    ranking: [],
    joinCodeShown: false,
    preview: null,
    finishedAt: null,
    pausedAt: null,
    sounds: { enabled: true, lobby: null, roundIntro: null, reveal: null, podium: null },
};

const intro: DisplaySnapshot = { ...lobby, version: 2, phase: 'RoundIntro', round };

function quiz(phase: QuizDisplayView['phase'], questionNumber = 1): DisplaySnapshot {
    const view: QuizDisplayView = {
        type: 'quiz',
        questionNumber,
        questionCount: 2,
        phase,
        text: 'Question ?',
        imageUrl: null,
        choices: [
            { letter: 'A', text: 'Oui' },
            { letter: 'B', text: 'Non' },
        ],
        shownChoiceCount: 0,
        answersCloseAt: null,
        answeredCount: 0,
        participantCount: 1,
        reveal: null,
    };
    return { ...lobby, version: 3, phase: 'Round', round, roundView: view };
}

function blindTest(phase: BlindTestDisplayView['phase'], startsAt: number | null): DisplaySnapshot {
    const view: BlindTestDisplayView = {
        type: 'blindtest',
        trackNumber: 1,
        trackCount: 2,
        phase,
        playback: { url: '/media/abc', position: 0, end: 30, startsAt },
        winner: null,
        titleFoundBy: null,
        artistFoundBy: null,
        title: null,
        artist: null,
        imageUrl: null,
    };
    return { ...lobby, version: 4, phase: 'Round', round, roundView: view };
}

/** The jingles `snapshots` start, one after the other. */
function jingles(...snapshots: DisplaySnapshot[]) {
    const cues = new JingleCues();
    return snapshots.map((snapshot) => cues.next(snapshot, now));
}

function top(found: readonly string[], phase: TopDisplayView['phase'] = 'Open'): DisplaySnapshot {
    const answers = ['Inde', 'Chine', 'États-Unis'];
    const view: TopDisplayView = {
        type: 'top',
        questionNumber: 1,
        questionCount: 1,
        phase,
        text: 'Les pays les plus peuplés',
        imageUrl: null,
        answers: answers.map((text, index) => ({
            rank: index + 1,
            text: phase === 'Revealed' || found.includes(text) ? text : null,
            points: 200,
            revealed: phase === 'Revealed' || found.includes(text),
            foundBy: found.includes(text) ? 'Zoé' : null,
        })),
        winner: null,
    };
    return { ...lobby, version: 3, phase: 'Round', round, roundView: view };
}

describe('JingleCues', () => {
    it('plays the jingle of each key screen as it comes', () => {
        expect(
            jingles(lobby, intro, quiz('Answering'), quiz('Revealed'), {
                ...lobby,
                phase: 'Finished',
            }),
        ).toEqual([null, 'roundIntro', null, 'reveal', 'podium']);
    });

    it('plays a jingle once per screen, whatever the snapshots during it', () => {
        expect(jingles(lobby, intro, { ...intro, version: 3 }, { ...intro, version: 4 })).toEqual([
            null,
            'roundIntro',
            null,
            null,
        ]);
    });

    it('plays the reveal of every question of a round', () => {
        expect(
            jingles(
                quiz('Answering'),
                quiz('Revealed'),
                quiz('Presentation', 2),
                quiz('Revealed', 2),
            ),
        ).toEqual([null, 'reveal', null, 'reveal']);
    });

    it('plays the reveal of each answer of a top as it is found, and of the rest', () => {
        expect(
            jingles(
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
        expect(jingles(quiz('Revealed'))).toEqual([null]);
    });

    it('plays no jingle while an excerpt plays, nor once the screen has passed', () => {
        const listening = blindTest('Listening', now - 5_000);
        const revealedWhilePlaying = blindTest('Revealed', now - 5_000);
        expect(
            jingles(listening, revealedWhilePlaying, { ...revealedWhilePlaying, version: 5 }),
        ).toEqual([null, null, null]);
    });

    it('plays the reveal of an excerpt over or stopped', () => {
        expect(jingles(blindTest('Answering', null), blindTest('Revealed', now - 60_000))).toEqual([
            null,
            'reveal',
        ]);
    });

    it('plays nothing while the sounds are off or the game paused', () => {
        const off = { ...intro, sounds: { ...intro.sounds, enabled: false } };
        const paused = { ...intro, pausedAt: now };
        expect(jingles(lobby, off)).toEqual([null, null]);
        expect(jingles(lobby, paused, intro)).toEqual([null, null, null]);
    });
});
