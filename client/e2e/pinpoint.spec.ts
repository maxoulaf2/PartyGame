import { fileURLToPath } from 'node:url';
import type { Page } from '@playwright/test';
import { fill } from '../src/shared/i18n/fill.ts';
import { fr } from '../src/shared/i18n/fr.ts';
import { formatNumber } from '../src/shared/i18n/numberText.ts';
import { expect, test } from './fixtures/table.ts';

// A pinpoint round on a table of its own: each player puts their marker on the image of their phone,
// Zoé on an iPhone under WebKit, Max and Léa on Pixels under Chromium.

test.use({ serverPacks: fileURLToPath(new URL('./pinpoint-packs', import.meta.url)) });

const texts = fr.modes.pinpoint;

async function startGame(gm: Page): Promise<void> {
    await gm.getByRole('button', { name: fr.gm.start.action, exact: true }).click();
    await gm
        .getByRole('dialog', { name: fr.gm.start.confirmTitle })
        .getByRole('button', { name: fr.gm.start.confirm, exact: true })
        .click();
    await gm.getByRole('button', { name: fr.gm.startRound.action }).click();
}

function image(page: Page) {
    return page.getByRole('img', { name: texts.imageLabel });
}

/** Where a spot of the image is on the page, in percent of the image. */
async function pointOf(phone: Page, x: number, y: number) {
    const box = (await image(phone).boundingBox())!;
    return { x: box.x + (box.width * x) / 100, y: box.y + (box.height * y) / 100 };
}

/** One finger down at `from`, dragged to `to`, both in percent of the image, then lifted. */
async function drag(phone: Page, from: [number, number], to: [number, number]): Promise<void> {
    const start = await pointOf(phone, ...from);
    const end = await pointOf(phone, ...to);
    await phone.mouse.move(start.x, start.y);
    await phone.mouse.down();
    await phone.mouse.move(end.x, end.y, { steps: 3 });
    await phone.mouse.up();
}

function points(value: number): string {
    return fill(texts.pointsEarned, { points: formatNumber(value) });
}

/** Where the marker drawn on the phone points at, in percent of the image. */
async function markerSpot(phone: Page): Promise<{ x: number; y: number }> {
    const box = (await image(phone).boundingBox())!;
    const marker = (await phone.locator('[data-marker="own"]').boundingBox())!;
    return {
        x: ((marker.x + marker.width / 2 - box.x) / box.width) * 100,
        y: ((marker.y + marker.height - box.y) / box.height) * 100,
    };
}

test('the players put, move and confirm their marker, and the closest earns the most', async ({
    table,
}) => {
    const { display, gm } = table;
    const [zoe, max, lea] = table.players;
    const confirmed = (count: number) =>
        fill(texts.confirmed, { confirmed: count, participants: 3 });
    await startGame(gm);

    // Nothing shows but on the console.
    await expect(
        display.getByText(fill(texts.display.upcoming, { number: 1 }), { exact: true }),
    ).toBeVisible();
    await expect(zoe.page.getByText(texts.player.lookAtDisplay)).toBeVisible();
    await expect(image(gm)).toBeVisible();
    await expect(image(display)).toHaveCount(0);

    // The image, everywhere, without the clue: a touch puts nothing yet.
    await gm.getByRole('button', { name: texts.gm.showImage }).click();
    await expect(image(display)).toBeVisible();
    await expect(display.getByText('Où est le centre')).toHaveCount(0);
    for (const { page } of table.players) {
        await expect(image(page)).toBeVisible();
    }
    await drag(max.page, [20, 20], [30, 30]);
    await expect(max.page.locator('[data-marker]')).toHaveCount(0);

    // The clue on the TV screen only, and the countdown.
    await gm.getByRole('button', { name: texts.gm.showClue }).click();
    await expect(display.getByRole('heading', { name: 'Où est le centre' })).toBeVisible();
    for (const { page } of table.players) {
        await expect(page.getByRole('timer')).toBeVisible();
        await expect(page.getByRole('button', { name: texts.player.touchImage })).toBeDisabled();
        await expect(page.getByText('Où est le centre')).toHaveCount(0);
    }

    // Max puts his marker, moves it, and finds it again after a reload, before he confirms it.
    await drag(max.page, [10, 10], [20, 30]);
    await drag(max.page, [40, 40], [60, 50]);
    await expect(gm.getByText(texts.gm.markerPlaced)).toHaveCount(1);
    await max.page.reload();
    await expect(max.page.locator('[data-marker="own"]')).toBeVisible();
    const spot = await markerSpot(max.page);
    expect(spot.x).toBeCloseTo(60, 0);
    expect(spot.y).toBeCloseTo(50, 0);
    await expect(display.getByText(confirmed(0))).toBeVisible();
    await expect(display.locator('[data-marker]')).toHaveCount(0);
    await max.page.getByRole('button', { name: texts.player.confirm }).tap();
    await expect(max.page.getByText(texts.player.recorded)).toBeVisible();
    await expect(display.getByText(confirmed(1))).toBeVisible();

    // Zoé is right on it, Léa far away: once every one confirmed, the markers lock.
    await drag(zoe.page, [45, 45], [50, 50]);
    await zoe.page.getByRole('button', { name: texts.player.confirm }).tap();
    await drag(lea.page, [2, 2], [1, 1]);
    await lea.page.getByRole('button', { name: texts.player.confirm }).tap();
    await expect(display.getByText(texts.allConfirmed)).toBeVisible();
    await expect(display.locator('[data-marker]')).toHaveCount(0);

    // The reveal ranks them, and each phone knows its own points only.
    await gm.getByRole('button', { name: texts.gm.reveal }).click();
    const results = display
        .getByRole('list', { name: texts.display.resultsLabel })
        .getByRole('listitem');
    await expect(results).toHaveCount(3);
    await expect(results.nth(0)).toContainText('Zoé');
    await expect(results.nth(0)).toContainText(points(1000));
    // A tenth of the width farther than Zoé, give or take the pixel.
    await expect(results.nth(1)).toContainText(/Max\s*\+(5[89]\d|6[012]\d)/);
    await expect(results.nth(2)).toContainText('Léa');
    await expect(results.nth(2)).toContainText(points(0));
    await expect(display.getByRole('img', { name: texts.targetLabel })).toBeVisible();
    await expect(display.locator('[data-marker]')).toHaveCount(3);
    await expect(zoe.page.getByText(points(1000))).toBeVisible();
    await expect(zoe.page.getByRole('img', { name: texts.targetLabel })).toBeVisible();
    await expect(zoe.page.locator('[data-marker]')).toHaveCount(1);
    await expect(lea.page.getByText(points(0))).toBeVisible();

    // The next question ends with its countdown: the marker Max did not confirm counts.
    await gm.getByRole('button', { name: texts.gm.nextQuestion }).click();
    await gm.getByRole('button', { name: texts.gm.showImage }).click();
    await expect(image(max.page)).toBeVisible();
    await gm.getByRole('button', { name: texts.gm.showClue }).click();
    await expect(max.page.getByRole('button', { name: texts.player.touchImage })).toBeVisible();
    await drag(max.page, [70, 70], [80, 20]);
    await expect(max.page.getByText(texts.player.kept)).toBeVisible({ timeout: 10_000 });
    await expect(zoe.page.getByText(texts.timeUp)).toBeVisible();
    await gm.getByRole('button', { name: texts.gm.reveal }).click();
    await expect(max.page.getByText(points(1000))).toBeVisible();
    await expect(display.getByText('Zoé, Léa')).toBeVisible();
    await gm.getByRole('button', { name: texts.gm.endRound }).click();
    await expect(display.getByText(fr.game.finished)).toBeVisible();
});

test('two fingers zoom the image without moving the marker', async ({ table }) => {
    const { gm } = table;
    const max = table.players[1].page;
    await startGame(gm);
    await gm.getByRole('button', { name: texts.gm.showImage }).click();
    await gm.getByRole('button', { name: texts.gm.showClue }).click();
    await expect(max.getByRole('button', { name: texts.player.touchImage })).toBeVisible();
    await drag(max, [40, 40], [25, 75]);
    const whole = (await image(max).boundingBox())!;

    // Real touches, which Playwright only gives one finger of: Chromium takes them from its protocol.
    const devtools = await max.context().newCDPSession(max);
    const center = await pointOf(max, 50, 50);
    const touch = (type: 'touchStart' | 'touchMove' | 'touchEnd', gaps: readonly number[]) =>
        devtools.send('Input.dispatchTouchEvent', {
            type,
            touchPoints: gaps.map((gap, id) => ({ x: center.x + gap, y: center.y, id })),
        });
    await touch('touchStart', [-40]);
    // The magnifying glass follows a single finger.
    await expect(max.locator('.loupe')).toBeVisible();
    await touch('touchStart', [-40, 40]);
    await expect(max.locator('.loupe')).toHaveCount(0);
    await touch('touchMove', [-60, 60]);
    await touch('touchMove', [-80, 80]);
    await touch('touchEnd', []);

    const reset = max.getByRole('button', { name: texts.player.wholeImage });
    await expect(reset).toBeVisible();
    expect((await image(max).boundingBox())!.width / whole.width).toBeCloseTo(2, 1);
    const zoomed = await markerSpot(max);
    expect(zoomed.x).toBeCloseTo(25, 0);
    expect(zoomed.y).toBeCloseTo(75, 0);

    // Zoomed, a finger still puts the marker where it points.
    await drag(max, [50, 50], [55, 60]);
    await reset.tap();
    await expect(reset).toHaveCount(0);
    const moved = await markerSpot(max);
    expect(moved.x).toBeCloseTo(55, 0);
    expect(moved.y).toBeCloseTo(60, 0);
});
