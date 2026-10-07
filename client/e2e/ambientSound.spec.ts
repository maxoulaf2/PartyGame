import { fileURLToPath } from 'node:url';
import type { Page } from '@playwright/test';
import { fr } from '../src/shared/i18n/fr.ts';
import { expect, test } from './fixtures/table.ts';

// The music of the lobby and the jingles of the TV screen: the game master turns them off from the
// console, the TV screen stays silent even reloaded, then plays again once they are back on.

/** A single pack, chosen at once, without sounds of its own: the TV screen plays those of the build. */
const introPacks = fileURLToPath(new URL('./intro-packs', import.meta.url));

test.use({ serverPacks: introPacks });

/** Clicks « Démarrer » if the browser locks the audio of the TV screen. */
async function unlockAudio(display: Page): Promise<void> {
    await display
        .getByRole('button', { name: fr.display.startAudio })
        .click({ timeout: 2_000 })
        .catch(() => undefined);
}

/** What the element of the TV screen that plays the music and the jingles does. */
function ambientOf(display: Page) {
    return display
        .locator('audio[data-audio="ambient"]')
        .evaluate((audio: HTMLAudioElement) => ({ src: audio.src, paused: audio.paused }));
}

test('the game master turns the sounds of the tv screen off and on', async ({ table }) => {
    const { display, gm } = table;
    const ambientSound = gm.getByRole('checkbox', { name: fr.gm.ambientSound });
    await unlockAudio(display);

    // In the lobby, the music of the build plays in a loop.
    await expect.poll(async () => (await ambientOf(display)).paused).toBe(false);
    expect((await ambientOf(display)).src).toContain('lobby');
    await expect(ambientSound).toBeChecked();

    // Off: the TV screen falls silent, and stays so once reloaded.
    await ambientSound.uncheck();
    await expect.poll(async () => (await ambientOf(display)).paused).toBe(true);
    await display.reload();
    await unlockAudio(display);
    await expect(display.getByRole('img', { name: fr.display.qrCodeLabel })).toBeVisible();
    await expect(display.locator('audio[data-audio="ambient"]')).toHaveCount(0);
    await expect(ambientSound).not.toBeChecked();

    // On again: the music is back, then the jingle of the introduction of the first round.
    await ambientSound.check();
    await expect.poll(async () => (await ambientOf(display)).paused).toBe(false);
    await gm.getByRole('button', { name: fr.gm.start.action, exact: true }).click();
    await gm
        .getByRole('dialog', { name: fr.gm.start.confirmTitle })
        .getByRole('button', { name: fr.gm.start.confirm, exact: true })
        .click();
    await expect.poll(async () => (await ambientOf(display)).src).toContain('round-intro');

    // The phones never play anything.
    for (const player of table.players) {
        await expect(player.page.locator('audio')).toHaveCount(0);
    }
});
