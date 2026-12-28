import type { IGameClient } from '../contracts';
import { fr } from '../i18n/fr';
import type { GameConnection } from './gameHub';

// Null until the server tells otherwise: the name of the build.
let custom = $state<string | null>(null);

/**
 * The name the pages show instead of PartyGame, as `global.json` sets it on the server, or the
 * name of the build. Known from the welcome, before a phone registers, then from every snapshot,
 * so that a reload of the packs reaches every page at once.
 */
export const gameTitle = {
    get current(): string {
        return custom ?? fr.app.name;
    },
    /** Whether `global.json` sets the name: the logo then shows it as written, on one line. */
    get isCustom(): boolean {
        return custom !== null;
    },
};

/**
 * Follows the name the server sends, and shows it in the tab of the browser too. To call before
 * the connection starts, so as not to miss the welcome. Returns a function that stops following.
 */
export function watchGameTitle(
    connection: GameConnection<IGameClient>,
    showInTab: (title: string) => void = (title) => (document.title = title),
): () => void {
    const follow = ({ gameTitle }: { readonly gameTitle: string | null }) => {
        custom = gameTitle;
        showInTab(gameTitle ?? fr.app.name);
    };
    const stops = [
        connection.on('ReceiveWelcome', follow),
        connection.on('ReceiveDisplaySnapshot', follow),
        connection.on('ReceiveGameMasterSnapshot', follow),
        connection.on('ReceivePlayerSnapshot', follow),
    ];
    return () => {
        for (const stop of stops) {
            stop();
        }
    };
}
