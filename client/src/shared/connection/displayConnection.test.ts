import { describe, expect, it, vi } from 'vitest';
import type { DisplaySnapshot, GameId, IGameClient, PlayerId } from '../contracts';
import { connectDisplay, mediaIdOf, reportMediaFailure } from './displayConnection';
import type { GameConnection } from './gameHub';
import { SnapshotStore } from './snapshotStore.svelte';

const gameId = '6f9619ff-8b86-d011-b42d-00cf4fc964ff' as GameId;
const playerId = '00000001-0000-0000-0000-000000000000' as PlayerId;

function fakeConnection(startFails = false) {
    const handlers = new Map<string, (snapshot: DisplaySnapshot) => void>();
    const unsubscribe = vi.fn();
    let reconnecting = () => {};
    let reconnected = () => {};
    const connection = {
        start: vi.fn(() => (startFails ? Promise.reject(new Error('offline')) : Promise.resolve())),
        stop: vi.fn(() => Promise.resolve()),
        invoke: vi.fn(() => Promise.resolve({ refusal: null })),
        on: vi.fn((message: string, handler: (snapshot: DisplaySnapshot) => void) => {
            handlers.set(message, handler);
            return unsubscribe;
        }),
        onReconnecting: vi.fn((callback: () => void) => {
            reconnecting = callback;
        }),
        onReconnected: vi.fn((callback: () => void) => {
            reconnected = callback;
        }),
    };
    // The fake only implements what connectDisplay uses, with loose signatures.
    const typed = connection as unknown as GameConnection<IGameClient>;
    return {
        connection,
        typed,
        handlers,
        unsubscribe,
        lose: () => reconnecting(),
        reconnect: () => reconnected(),
    };
}

describe('connectDisplay', () => {
    it('announces the page as the TV screen without any code once connected', async () => {
        const { connection, typed } = fakeConnection();

        connectDisplay(new SnapshotStore<DisplaySnapshot>(), typed);

        await vi.waitFor(() =>
            expect(connection.invoke).toHaveBeenCalledWith('Announce', {
                role: 'Display',
                gameMasterCode: null,
            }),
        );
    });

    it('announces the page again when the connection comes back', async () => {
        const { connection, typed, reconnect } = fakeConnection();

        connectDisplay(new SnapshotStore<DisplaySnapshot>(), typed);
        await vi.waitFor(() => expect(connection.invoke).toHaveBeenCalledOnce());
        reconnect();

        expect(connection.invoke).toHaveBeenCalledTimes(2);
        expect(connection.invoke).toHaveBeenLastCalledWith('Announce', {
            role: 'Display',
            gameMasterCode: null,
        });
    });

    it('hands the display snapshots to the store', () => {
        const { typed, handlers } = fakeConnection();
        const store = new SnapshotStore<DisplaySnapshot>();

        connectDisplay(store, typed);
        handlers.get('ReceiveDisplaySnapshot')?.({
            gameId,
            version: 2,
            phase: 'Lobby',
            joinAddress: '192.168.1.42',
            players: [{ id: playerId, nickname: 'Zoé', isConnected: true, teamId: null }],
            packTitle: null,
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
        });

        expect(store.current?.players.map((player) => player.nickname)).toEqual(['Zoé']);
    });

    it('keeps the last snapshot, marked stale, while the connection is lost', () => {
        const { typed, handlers, lose } = fakeConnection();
        const store = new SnapshotStore<DisplaySnapshot>();
        connectDisplay(store, typed);
        const shown: DisplaySnapshot = {
            gameId,
            version: 2,
            phase: 'Lobby',
            joinAddress: '192.168.1.42',
            players: [],
            packTitle: null,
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
        handlers.get('ReceiveDisplaySnapshot')?.(shown);

        lose();

        expect(store.current).toBe(shown);
        expect(store.fresh).toBe(false);
        handlers.get('ReceiveDisplaySnapshot')?.(shown);
        expect(store.fresh).toBe(true);
    });

    it('stays quiet when the server cannot be reached', async () => {
        const { connection, typed } = fakeConnection(true);

        connectDisplay(new SnapshotStore<DisplaySnapshot>(), typed);

        await vi.waitFor(() => expect(connection.start).toHaveBeenCalled());
        expect(connection.invoke).not.toHaveBeenCalled();
    });

    it('stops handling snapshots and disconnects when disposed', () => {
        const { connection, typed, unsubscribe } = fakeConnection();

        const disconnect = connectDisplay(new SnapshotStore<DisplaySnapshot>(), typed);
        disconnect();

        expect(unsubscribe).toHaveBeenCalledOnce();
        expect(connection.stop).toHaveBeenCalledOnce();
    });
});

describe('mediaIdOf', () => {
    it('reads the identifier of a media URL, relative or absolute', () => {
        expect(mediaIdOf('/media/q2Xv_r-9AbCdEfGhIjKlMn')).toBe('q2Xv_r-9AbCdEfGhIjKlMn');
        expect(mediaIdOf('http://192.168.1.42:5000/media/q2Xv_r-9AbCdEfGhIjKlMn')).toBe(
            'q2Xv_r-9AbCdEfGhIjKlMn',
        );
    });

    it('gives nothing for any other URL', () => {
        expect(mediaIdOf('/media/')).toBeNull();
        expect(mediaIdOf('/media/a/b')).toBeNull();
        expect(mediaIdOf('/assets/logo.png')).toBeNull();
        expect(mediaIdOf('http://[invalid')).toBeNull();
    });
});

describe('reportMediaFailure', () => {
    it('tells the server the identifier of the media, never its URL', () => {
        const { connection, typed } = fakeConnection();

        reportMediaFailure(typed, '/media/q2Xv_r-9AbCdEfGhIjKlMn');

        expect(connection.invoke).toHaveBeenCalledWith('ReportDisplayMediaFailure', {
            mediaId: 'q2Xv_r-9AbCdEfGhIjKlMn',
        });
    });

    it('sends nothing for a URL that is no media of the pack', () => {
        const { connection, typed } = fakeConnection();

        reportMediaFailure(typed, '/assets/logo.png');

        expect(connection.invoke).not.toHaveBeenCalled();
    });

    it('drops a report the connection cannot send, without any error', async () => {
        const { connection, typed } = fakeConnection();
        connection.invoke.mockReturnValueOnce(Promise.reject(new Error('offline')));

        expect(() => reportMediaFailure(typed, '/media/q2Xv_r-9AbCdEfGhIjKlMn')).not.toThrow();
        await Promise.resolve();
    });
});
