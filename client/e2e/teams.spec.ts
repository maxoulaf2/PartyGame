import { fileURLToPath } from 'node:url';
import type { Page } from '@playwright/test';
import { countText } from '../src/shared/i18n/countText.ts';
import { fill } from '../src/shared/i18n/fill.ts';
import { fr } from '../src/shared/i18n/fr.ts';
import { rankText, standingText } from '../src/shared/i18n/rankText.ts';
import { expect, test } from './fixtures/table.ts';
import { joinOnNewPhone } from './players.ts';

// A game in teams on a table of its own: the game master creates the teams, the players join them
// from their phones, a wrong answer blocks a whole team, and the ranking is the one of the teams.

/** A single pack, chosen at once: a round of two buzzer questions. */
const buzzerPacks = fileURLToPath(new URL('./buzzer-packs', import.meta.url));

/** The whole reveal of the podium lasts 7.5 s: room for it, and for a slow browser. */
const revealTimeout = 15_000;

test.use({ serverPacks: buzzerPacks });

async function createTeam(gm: Page, name: string): Promise<void> {
    await gm.getByRole('button', { name: fr.gm.teams.create, exact: true }).click();
    await gm.getByLabel(fr.gm.teams.createLabel).fill(name);
    await gm.getByRole('button', { name: fr.gm.rename.submit, exact: true }).click();
    await expect(gm.getByLabel(fr.gm.teams.createLabel)).toHaveCount(0);
}

function teamChoice(phone: Page, name: string) {
    return phone
        .getByRole('list', { name: fr.teams.title })
        .getByRole('button', { name: new RegExp(`^${name}`) });
}

test('two teams play from the lobby to the podium', async ({ table, browser, baseURL }) => {
    const { display, gm } = table;
    const [zoe, max, lea] = table.players;
    const start = gm.getByRole('button', { name: fr.gm.start.action, exact: true });

    // The teams reach the phones as soon as they are created, and a taken name is refused.
    await createTeam(gm, 'Rennes');
    await expect(start).toBeDisabled();
    await expect(gm.getByText(fr.gm.start.secondTeamRequired)).toBeVisible();
    await gm.getByRole('button', { name: fr.gm.teams.create, exact: true }).click();
    await gm.getByLabel(fr.gm.teams.createLabel).fill('rennes');
    await gm.getByRole('button', { name: fr.gm.rename.submit, exact: true }).click();
    await expect(gm.getByText(fr.gm.teams.problems.taken)).toBeVisible();
    await gm.getByLabel(fr.gm.teams.createLabel).fill('Lutins');
    await gm.getByRole('button', { name: fr.gm.rename.submit, exact: true }).click();

    // Zoé changes her mind, Max follows her, and the console places the last one.
    await teamChoice(zoe.page, 'Lutins').tap();
    await expect(teamChoice(zoe.page, 'Lutins')).toHaveAttribute('aria-pressed', 'true');
    await teamChoice(zoe.page, 'Rennes').tap();
    await expect(teamChoice(zoe.page, 'Rennes')).toHaveAttribute('aria-pressed', 'true');
    await teamChoice(max.page, 'Rennes').tap();
    await expect(
        gm.getByText(fill(fr.gm.start.playersWithoutTeam, { nicknames: lea.nickname })),
    ).toBeVisible();
    await expect(start).toBeDisabled();
    await gm.getByRole('button', { name: fr.gm.teams.distribute, exact: true }).click();
    await expect(teamChoice(lea.page, 'Lutins')).toHaveAttribute('aria-pressed', 'true');
    await expect(display.getByText('1 joueur, ×2', { exact: true })).toBeVisible();

    await start.click();
    await gm
        .getByRole('dialog', { name: fr.gm.start.confirmTitle })
        .getByRole('button', { name: fr.gm.start.confirm, exact: true })
        .click();
    await gm.getByRole('button', { name: fr.gm.startRound.action }).click();
    await gm.getByRole('button', { name: fr.modes.buzzer.gm.askQuestion }).click();

    // Zoé has the hand, named with her team on the TV screen, and answers wrong: Max is blocked too.
    const buzzer = (page: Page, name: string) => page.getByRole('button', { name, exact: true });
    await buzzer(zoe.page, fr.buzzer.open).tap();
    await expect(
        display.getByText(fill(fr.modes.buzzer.hasHand, { nickname: 'Zoé (Rennes)' })),
    ).toBeVisible();
    await gm.getByRole('button', { name: fr.modes.buzzer.gm.wrong, exact: true }).click();
    for (const phone of [zoe.page, max.page]) {
        await expect(buzzer(phone, fr.modes.buzzer.teamBuzzer.blocked)).toBeDisabled();
    }

    // Léa finds it.
    await buzzer(lea.page, fr.buzzer.open).tap();
    await expect(buzzer(lea.page, fr.buzzer.won)).toBeVisible();
    await gm.getByRole('button', { name: fr.modes.buzzer.gm.correct, exact: true }).click();
    await gm.getByRole('button', { name: fr.modes.buzzer.gm.nextQuestion, exact: true }).click();

    // A late arrival chooses a team once, then plays in it.
    const tom = await joinOnNewPhone(browser, baseURL, 'Tom');
    await expect(tom.getByText(fr.player.team.chooseLate)).toBeVisible();
    await teamChoice(tom, 'Lutins').click();
    await expect(buzzer(tom, fr.buzzer.closed)).toBeVisible();

    // Moved during the game, Max takes his points along: the console asks first.
    await gm
        .getByLabel(fill(fr.gm.teams.selectFor, { nickname: max.nickname }))
        .selectOption('Lutins');
    await gm
        .getByRole('dialog')
        .getByRole('button', { name: fr.gm.teams.move, exact: true })
        .click();
    await expect(gm.getByText('3 joueurs', { exact: true })).toBeVisible();

    // The last question found by nobody ends the game: the teams stand on the podium.
    await gm.getByRole('button', { name: fr.modes.buzzer.gm.askQuestion }).click();
    await gm.getByRole('button', { name: fr.modes.buzzer.gm.revealAnswer }).click();
    await gm.getByRole('button', { name: fr.modes.buzzer.gm.endRound }).click();
    const firstStep = display.getByRole('list', {
        name: fill(fr.game.podiumStepLabel, { rank: rankText(fr.game.rank, 1) }),
    });
    await expect(firstStep.getByText('Lutins', { exact: true })).toBeVisible({
        timeout: revealTimeout,
    });
    await expect(
        display.getByText(
            fill(fr.teams.bestPlayers, {
                nicknames: lea.nickname,
                points: countText(fr.game.points, 1000),
            }),
        ),
    ).toBeVisible();

    // Zoé reads the rank and the points of her team, then her own.
    const standing = standingText(fr.game.standing, fr.game.rank, { rank: 2, isTied: false }, 2);
    await expect(zoe.page.getByRole('img', { name: standing, exact: true })).toBeVisible();
    await expect(
        zoe.page.getByText(
            fill(fr.player.teamScore, { team: 'Rennes', points: countText(fr.game.points, 0) }),
        ),
    ).toBeVisible();
    await expect(
        max.page.getByText(
            fill(fr.player.teamScore, { team: 'Lutins', points: countText(fr.game.points, 1000) }),
        ),
    ).toBeVisible();
    await tom.context().close();
});
