import { afterEach, describe, expect, it } from 'vitest';
import type { IGameClient } from '../contracts';
import { fr } from '../i18n/fr';
import type { GameConnection } from './gameHub';
import { gameTitle, watchGameTitle } from './gameTitle.svelte';

type Handler = (message: { gameTitle: string | null }) => void;

function fakeConnection() {
    const handlers = new Map<string, Handler>();
    const connection = {
        on: (message: string, handler: Handler) => {
            handlers.set(message, handler);
            return () => handlers.delete(message);
        },
    };
    // The fake only implements what watchGameTitle uses, with loose signatures.
    return { typed: connection as unknown as GameConnection<IGameClient>, handlers };
}

describe('watchGameTitle', () => {
    let stop = () => {};

    afterEach(() => {
        stop();
    });

    it('shows the name of the build until the server tells another one', () => {
        const { typed, handlers } = fakeConnection();
        stop = watchGameTitle(typed, () => {});
        handlers.get('ReceiveWelcome')?.({ gameTitle: null });

        expect(gameTitle.current).toBe(fr.app.name);
        expect(gameTitle.isCustom).toBe(false);
    });

    it('follows the welcome, then every snapshot, into the tab of the browser too', () => {
        const { typed, handlers } = fakeConnection();
        let tab = '';
        stop = watchGameTitle(typed, (title) => (tab = title));

        handlers.get('ReceiveWelcome')?.({ gameTitle: 'Soirée de Zoé' });
        expect(gameTitle.current).toBe('Soirée de Zoé');
        expect(gameTitle.isCustom).toBe(true);
        expect(tab).toBe('Soirée de Zoé');

        // global.json removed, then the packs reloaded: the next snapshot brings the name back.
        handlers.get('ReceiveDisplaySnapshot')?.({ gameTitle: null });
        expect(gameTitle.current).toBe(fr.app.name);
        expect(tab).toBe(fr.app.name);
    });

    it('stops following once stopped', () => {
        const { typed, handlers } = fakeConnection();
        watchGameTitle(typed, () => {})();

        expect(handlers.size).toBe(0);
    });
});
