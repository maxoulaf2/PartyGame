import { fileURLToPath } from 'node:url';
import type { Page } from '@playwright/test';
import { fill } from '../src/shared/i18n/fill.ts';
import { fr } from '../src/shared/i18n/fr.ts';
import { expect, test } from './fixtures/table.ts';

// A question with several images: the game master changes the one the TV screen shows, and sees
// the next one ahead of everybody.

/** A single pack, chosen at once: a buzzer question of three images, then a quiz one of two. */
const imagesPacks = fileURLToPath(new URL('./images-packs', import.meta.url));

test.use({ serverPacks: imagesPacks });

function illustration(display: Page) {
    return display.getByRole('img', { name: fr.modes.buzzer.display.imageLabel });
}

/** The TV screen shows the image at `url`, loaded. */
async function expectShown(display: Page, url: string): Promise<void> {
    await expect(illustration(display)).toHaveAttribute('src', url);
    await expect
        .poll(() =>
            illustration(display).evaluate((image: HTMLImageElement) =>
                image.complete ? image.naturalWidth : 0,
            ),
        )
        .toBeGreaterThan(0);
}

function position(number: number): string {
    return fill(fr.gm.illustration.position, { number, count: 3 });
}

test('the game master changes the image of the question on the TV screen', async ({ table }) => {
    const { display, gm } = table;
    const images = gm.getByRole('region', { name: fr.gm.illustration.label });
    const current = images.getByRole('img', { name: fr.gm.illustration.current });
    const next = images.getByRole('button', { name: fr.gm.illustration.showNext });
    const previous = images.getByRole('button', { name: fr.gm.illustration.showPrevious });
    const currentUrl = async () => (await current.getAttribute('src'))!;

    await gm.getByRole('button', { name: fr.gm.start.action, exact: true }).click();
    await gm
        .getByRole('dialog', { name: fr.gm.start.confirmTitle })
        .getByRole('button', { name: fr.gm.start.confirm, exact: true })
        .click();
    await gm.getByRole('button', { name: fr.gm.startRound.action }).click();

    // Announced: the console alone shows the first image, which cannot change yet.
    await expect(images.getByText(fr.gm.illustration.hiddenOnDisplay)).toBeVisible();
    await expect(images.getByText(position(1))).toBeVisible();
    await expect(next).toHaveCount(0);
    await expect(illustration(display)).toHaveCount(0);

    // Shown: the first image, with the question.
    await gm.getByRole('button', { name: fr.modes.buzzer.gm.askQuestion }).click();
    const first = await currentUrl();
    await expectShown(display, first);
    await expect(previous).toBeDisabled();

    // The next one, then back.
    await next.click();
    await expect(images.getByText(position(2))).toBeVisible();
    const second = await currentUrl();
    expect(second).not.toBe(first);
    await expectShown(display, second);
    await previous.click();
    await expectShown(display, first);

    // An image the TV screen cannot load leaves the question without any, and the next one shows.
    await display.route(`**${second}`, (route) => route.fulfill({ status: 404 }));
    await display.reload();
    await expectShown(display, first);
    await next.click();
    await expect(illustration(display)).toHaveCount(0);
    await expect(display.getByRole('heading', { name: 'Que montrent ces images ?' })).toBeVisible();
    await next.click();
    await expect(images.getByText(position(3))).toBeVisible();
    await expectShown(display, await currentUrl());
    await expect(next).toBeDisabled();
});

test('the game master fills the TV screen with the image until the answer is revealed', async ({
    table,
}) => {
    const { display, gm } = table;
    const images = gm.getByRole('region', { name: fr.gm.illustration.label });
    const fullScreen = images.getByRole('button', { name: fr.gm.illustration.showFullScreen });
    const reduce = images.getByRole('button', { name: fr.gm.illustration.reduce });
    const viewport = display.viewportSize()!;
    const width = async () => (await illustration(display).boundingBox())?.width;

    await gm.getByRole('button', { name: fr.gm.start.action, exact: true }).click();
    await gm
        .getByRole('dialog', { name: fr.gm.start.confirmTitle })
        .getByRole('button', { name: fr.gm.start.confirm, exact: true })
        .click();
    await gm.getByRole('button', { name: fr.gm.startRound.action }).click();
    await expect(images).toBeVisible();
    await expect(fullScreen).toHaveCount(0);
    await gm.getByRole('button', { name: fr.modes.buzzer.gm.askQuestion }).click();

    // The whole screen, still so once another image shows and the TV screen reloads.
    await fullScreen.click();
    await expect.poll(width).toBe(viewport.width);
    await images.getByRole('button', { name: fr.gm.illustration.showNext }).click();
    await expect(images.getByText(position(2))).toBeVisible();
    await display.reload();
    await expect.poll(width).toBe(viewport.width);

    // Beside the question again, then full screen until the reveal, which must be seen.
    await reduce.click();
    await expect.poll(width).toBeLessThan(viewport.width / 2);
    await fullScreen.click();
    await expect.poll(width).toBe(viewport.width);
    await gm.getByRole('button', { name: fr.modes.buzzer.gm.revealAnswer }).click();
    await expect.poll(width).toBeLessThan(viewport.width / 2);
    await expect(
        display.getByText(fill(fr.modes.buzzer.display.answer, { answer: 'Des formes' })),
    ).toBeVisible();
});

test('the preview shows each image of a quiz question, then its reveal', async ({ table }) => {
    const { display, gm } = table;
    await gm.getByRole('button', { name: fr.gm.preview.action, exact: true }).click();
    await gm
        .getByRole('dialog', { name: fr.gm.preview.confirmTitle })
        .getByRole('button', { name: fr.gm.preview.confirm, exact: true })
        .click();
    await gm.getByLabel(fr.gm.preview.roundLabel).selectOption('2');

    const step = (number: number) =>
        display.getByText(
            fill(fr.game.previewPosition, { number: 2, count: 2, step: number, steps: 3 }),
        );
    await expect(step(1)).toBeVisible();
    await expect(illustration(display)).toBeVisible();
    await gm.getByRole('button', { name: fr.gm.preview.next, exact: true }).click();
    await expect(step(2)).toBeVisible();
    await expect(illustration(display)).toBeVisible();
    await gm.getByRole('button', { name: fr.gm.preview.next, exact: true }).click();
    await expect(step(3)).toBeVisible();
    await expect(illustration(display)).toHaveCount(0);
});
