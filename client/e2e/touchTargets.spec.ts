import { fileURLToPath } from 'node:url';
import { devices, type Page } from '@playwright/test';
import { fill } from '../src/shared/i18n/fill.ts';
import { fr } from '../src/shared/i18n/fr.ts';
import { expect, test } from './fixtures/table.ts';

// Every zone a finger can hit on the player page is 48 px on each side at least, on the iPhone
// under WebKit as on the Pixels under Chromium: the forms, then each mode as its players answer.

const minimum = 48;

/** The visible interactive elements of the page smaller than `minimum` on a side. */
async function smallTargets(phone: Page): Promise<string[]> {
    return phone.locator('button, a[href], input, select, textarea, [role="button"]').evaluateAll(
        (elements, min) =>
            elements.flatMap((element) => {
                const { width, height } = element.getBoundingClientRect();
                const hidden = getComputedStyle(element).visibility === 'hidden';
                if (hidden || width === 0 || height === 0 || (width >= min && height >= min)) {
                    return [];
                }
                const name = element.getAttribute('aria-label') ?? element.textContent?.trim();
                return [`${element.tagName} « ${name} » ${width}×${height}`];
            }),
        minimum,
    );
}

async function expectTouchTargets(phones: readonly Page[]): Promise<void> {
    for (const phone of phones) {
        expect(await smallTargets(phone)).toEqual([]);
    }
}

async function startGame(gm: Page): Promise<void> {
    await gm.getByRole('button', { name: fr.gm.start.action, exact: true }).click();
    await gm
        .getByRole('dialog', { name: fr.gm.start.confirmTitle })
        .getByRole('button', { name: fr.gm.start.confirm, exact: true })
        .click();
    await gm.getByRole('button', { name: fr.gm.startRound.action }).click();
}

function packs(folder: string): string {
    return fileURLToPath(new URL(`./${folder}`, import.meta.url));
}

test('the join and recovery forms', async ({ browser, baseURL }) => {
    for (const device of [devices['iPhone 15'], devices['Pixel 7']]) {
        const context = await browser.newContext({ ...device, baseURL });
        const phone = await context.newPage();
        await phone.goto('/');
        await phone.getByLabel(fr.player.join.label).fill('Zoé');
        await expectTouchTargets([phone]);
        await phone.getByRole('button', { name: fr.player.recover.action }).click();
        await phone.getByLabel(fr.player.recover.label).fill('ABC123');
        await expectTouchTargets([phone]);
        await context.close();
    }
});

test.describe('the quiz', () => {
    test.use({ serverPacks: packs('ranking-packs') });

    test('its choices', async ({ table }) => {
        const { gm } = table;
        await startGame(gm);
        await gm.getByRole('button', { name: fr.modes.quiz.gm.showQuestion }).click();
        for (const letter of ['A', 'B']) {
            await gm
                .getByRole('button', { name: fill(fr.modes.quiz.gm.showChoice, { letter }) })
                .click();
        }
        const phones = table.players.map((player) => player.page);
        for (const phone of phones) {
            const last = fill(fr.modes.quiz.player.choiceLabel, { letter: 'B' });
            await expect(phone.getByRole('button', { name: last })).toBeEnabled();
        }
        await expectTouchTargets(phones);
    });
});

test.describe('the buzzer', () => {
    test.use({ serverPacks: packs('buzzer-packs') });

    test('its buzzer', async ({ table }) => {
        await startGame(table.gm);
        await table.gm.getByRole('button', { name: fr.modes.buzzer.gm.askQuestion }).click();
        const phones = table.players.map((player) => player.page);
        for (const phone of phones) {
            await expect(phone.getByRole('button', { name: fr.buzzer.open })).toBeEnabled();
        }
        await expectTouchTargets(phones);
    });
});

test.describe('the blind test', () => {
    test.use({ serverPacks: packs('blindtest-packs') });

    test('its buzzer', async ({ table }) => {
        await table.display
            .getByRole('button', { name: fr.display.startAudio })
            .click({ timeout: 2_000 })
            .catch(() => undefined);
        await startGame(table.gm);
        await table.gm.getByRole('button', { name: fr.modes.blindtest.gm.play }).click();
        const phones = table.players.map((player) => player.page);
        const open = { ...fr.buzzer, ...fr.modes.blindtest.buzzer }.open;
        for (const phone of phones) {
            await expect(phone.getByRole('button', { name: open, exact: true })).toBeEnabled();
        }
        await expectTouchTargets(phones);
    });
});

test.describe('the open question', () => {
    test.use({ serverPacks: packs('openquestion-packs') });

    test('its answer field', async ({ table }) => {
        await startGame(table.gm);
        const phones = table.players.map((player) => player.page);
        for (const phone of phones) {
            await phone.getByLabel(fr.modes.openquestion.player.answerLabel).fill('Léonard');
        }
        await expectTouchTargets(phones);
    });
});

test.describe('the pinpoint', () => {
    test.use({ serverPacks: packs('pinpoint-packs') });

    test('its confirmation', async ({ table }) => {
        const { gm } = table;
        await startGame(gm);
        await gm.getByRole('button', { name: fr.modes.pinpoint.gm.showImage }).click();
        await gm.getByRole('button', { name: fr.modes.pinpoint.gm.showClue }).click();
        const phones = table.players.map((player) => player.page);
        for (const phone of phones) {
            const { touchImage } = fr.modes.pinpoint.player;
            await expect(phone.getByRole('button', { name: touchImage })).toBeVisible();
        }
        await expectTouchTargets(phones);
    });
});
