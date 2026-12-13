import { fileURLToPath } from 'node:url';
import type { Page } from '@playwright/test';
import { fill } from '../src/shared/i18n/fill.ts';
import { fr } from '../src/shared/i18n/fr.ts';
import { expect, test } from './fixtures/table.ts';

// A top round on a table of its own: the players buzz to give an answer of the hidden ranking, the
// game master reveals the one they gave, or blocks them for a while when it is not in the list.

/** A single pack, chosen at once: a round of two tops, the penalty 2 s long. */
const topPacks = fileURLToPath(new URL('./top-packs', import.meta.url));

const question = 'Les pays les plus peuplés du monde';

test.use({ serverPacks: topPacks });

async function startGame(gm: Page): Promise<void> {
    await gm.getByRole('button', { name: fr.gm.start.action, exact: true }).click();
    await gm
        .getByRole('dialog', { name: fr.gm.start.confirmTitle })
        .getByRole('button', { name: fr.gm.start.confirm, exact: true })
        .click();
    // The first round is announced first.
    await gm.getByRole('button', { name: fr.gm.startRound.action }).click();
}

function buzzer(phone: Page, state: keyof typeof fr.buzzer) {
    const labels: Readonly<Partial<Record<keyof typeof fr.buzzer, string>>> = fr.modes.top.buzzer;
    return phone.getByRole('button', { name: labels[state] ?? fr.buzzer[state], exact: true });
}

test('answers of the ranking are revealed as found, and a wrong one blocks for a while', async ({
    table,
}) => {
    const { display, gm } = table;
    const [zoe, max, lea] = table.players;
    await startGame(gm);

    // The question is announced: the console alone shows the ranking.
    await expect(gm.getByText('Chine')).toBeVisible();
    await expect(display.getByText('Chine')).toHaveCount(0);

    // The game master asks it: the TV screen shows it with three hidden answers.
    await gm.getByRole('button', { name: fr.modes.top.gm.askQuestion, exact: true }).click();
    await expect(display.getByRole('heading', { name: question })).toBeVisible();
    await expect(display.getByText(fr.modes.top.display.hidden, { exact: true })).toHaveCount(3);

    // Zoé buzzes and says « Chine »: it shows on the TV screen with its points and her nickname.
    await buzzer(zoe.page, 'open').tap();
    await expect(
        gm.getByText(fill(fr.modes.top.hasHand, { nickname: zoe.nickname })),
    ).toBeVisible();
    await gm.getByRole('button', { name: 'Chine' }).click();
    await expect(display.getByText('Chine', { exact: true })).toBeVisible();
    await expect(display.getByText(fill(fr.modes.top.points, { points: '350' }))).toBeVisible();
    await expect(display.getByText(zoe.nickname, { exact: true })).toBeVisible();

    // Max buzzes and says « Brésil »: not in the list, he is blocked 2 s, then may buzz again.
    await buzzer(max.page, 'open').tap();
    await expect(buzzer(max.page, 'won')).toBeVisible();
    await gm.getByRole('button', { name: fr.modes.top.gm.notInList, exact: true }).click();
    await expect(buzzer(max.page, 'blocked')).toBeDisabled();
    await expect(buzzer(lea.page, 'open')).toBeEnabled();
    await expect(buzzer(max.page, 'open')).toBeEnabled({ timeout: 5_000 });

    // The game master reveals the rest: every answer shows, the question may move on.
    await gm.getByRole('button', { name: fr.modes.top.gm.revealRest, exact: true }).click();
    for (const answer of ['Inde', 'Chine', 'États-Unis']) {
        await expect(display.getByText(answer, { exact: true })).toBeVisible();
    }
    await expect(buzzer(zoe.page, 'closed')).toBeDisabled();
    await gm.getByRole('button', { name: fr.modes.top.gm.nextQuestion, exact: true }).click();
    await expect(
        display.getByText(fill(fr.modes.top.display.upcoming, { number: 2 }), { exact: true }),
    ).toBeVisible();
});
