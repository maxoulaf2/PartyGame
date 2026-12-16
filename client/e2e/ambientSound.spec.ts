import { fileURLToPath } from 'node:url';
import type { Page } from '@playwright/test';
import { fr } from '../src/shared/i18n/fr.ts';
import { expect, test } from './fixtures/table.ts';

// The music of the lobby, the jingles and the sounds of the play of the TV screen: the game master
// turns them off from the console, the TV screen stays silent even reloaded, then plays again once
// they are back on.

/** A single pack, chosen at once, without sounds of its own: the TV screen plays those of the build. */
const introPacks = fileURLToPath(new URL('./intro-packs', import.meta.url));

/** A single pack, chosen at once: a round of buzzer questions. */
const buzzerPacks = fileURLToPath(new URL('./buzzer-packs', import.meta.url));

test.use({ serverPacks: introPacks });

/** Clicks « Démarrer » if the browser locks the audio of the TV screen. */
async function unlockAudio(display: Page): Promise<void> {
    await display
        .getByRole('button', { name: fr.display.startAudio })
        .click({ timeout: 2_000 })
        .catch(() => undefined);
}

/**
 * What an element of the TV screen does: `loop` plays the music of the lobby, `effect` the jingles
 * and the sounds of the play.
 */
function soundOf(display: Page, channel: 'loop' | 'effect') {
    return display
        .locator(`audio[data-audio="${channel}"]`)
        .evaluate((audio: HTMLAudioElement) => ({ src: audio.src, paused: audio.paused }));
}

async function startGame(gm: Page): Promise<void> {
    await gm.getByRole('button', { name: fr.gm.start.action, exact: true }).click();
    await gm
        .getByRole('dialog', { name: fr.gm.start.confirmTitle })
        .getByRole('button', { name: fr.gm.start.confirm, exact: true })
        .click();
}

test('the game master turns the sounds of the tv screen off and on', async ({ table }) => {
    const { display, gm } = table;
    const ambientSound = gm.getByRole('checkbox', { name: fr.gm.ambientSound });
    await unlockAudio(display);

    // In the lobby, the music of the build plays in a loop.
    await expect.poll(async () => (await soundOf(display, 'loop')).paused).toBe(false);
    expect((await soundOf(display, 'loop')).src).toContain('lobby');
    await expect(ambientSound).toBeChecked();

    // Off: the TV screen falls silent, and stays so once reloaded.
    await ambientSound.uncheck();
    await expect.poll(async () => (await soundOf(display, 'loop')).paused).toBe(true);
    await display.reload();
    await unlockAudio(display);
    await expect(display.getByRole('img', { name: fr.display.qrCodeLabel })).toBeVisible();
    await expect(
        display.locator('audio[data-audio="loop"], audio[data-audio="effect"]'),
    ).toHaveCount(0);
    await expect(ambientSound).not.toBeChecked();

    // On again: the music is back, until the introduction of the first round, which is silent.
    await ambientSound.check();
    await expect.poll(async () => (await soundOf(display, 'loop')).paused).toBe(false);
    await startGame(gm);
    await expect.poll(async () => (await soundOf(display, 'loop')).paused).toBe(true);
    await expect(display.locator('audio[data-audio="effect"]')).toHaveCount(0);

    // The phones never play anything.
    for (const player of table.players) {
        await expect(player.page.locator('audio')).toHaveCount(0);
    }
});

test.describe('sounds of the play', () => {
    test.use({ serverPacks: buzzerPacks });

    test('the tv screen rings the buzzer won', async ({ table }) => {
        const { display, gm } = table;
        await unlockAudio(display);
        await startGame(gm);
        await gm.getByRole('button', { name: fr.gm.startRound.action }).click();
        await gm.getByRole('button', { name: fr.modes.buzzer.gm.askQuestion }).click();

        const [, max] = table.players;
        await max.page.getByRole('button', { name: fr.buzzer.open, exact: true }).tap();
        await expect.poll(async () => (await soundOf(display, 'effect')).src).toContain('buzz');
        await expect(max.page.locator('audio')).toHaveCount(0);
    });
});
