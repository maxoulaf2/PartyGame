import { cpSync, mkdtempSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join } from 'node:path';
import { gameMasterCodeKey } from '../src/shared/connection/codeStorage.ts';
import { fill } from '../src/shared/i18n/fill.ts';
import { fr } from '../src/shared/i18n/fr.ts';
import { expect, test } from './fixtures/table.ts';
import { advertisedAddress, gameMasterCode, packDirectory } from './gameServer.ts';
import { joinOnNewPhone } from './players.ts';

// The slides of global.json: on the TV screen from the start of the server, before the lobby.

const introPacks = mkdtempSync(join(tmpdir(), 'partygame-e2e-intro-'));
cpSync(packDirectory, introPacks, { recursive: true });
writeFileSync(
    join(introPacks, 'global.json'),
    JSON.stringify({
        formatVersion: 1,
        intro: [{ text: 'Bienvenue à la soirée' }, { text: 'Rangez vos téléphones' }],
    }),
);

test.use({
    serverPacks: introPacks,
    // As on the kiosk of the Pi, whose TV screen alone shows the address and the code.
    serverSettings: ['--GameMaster:ShowCodeOnLocalDisplay=true'],
});

test('the TV shows the introduction before the lobby, and again when the game master asks', async ({
    dedicatedServer,
    browser,
    page: display,
}) => {
    await display.goto('/display/');
    const qrCode = display.getByRole('img', { name: fr.display.qrCodeLabel });
    await expect(display.getByText('Bienvenue à la soirée')).toBeVisible();
    await expect(qrCode).toHaveCount(0);
    await expect(display.getByText(advertisedAddress)).toBeVisible();
    await expect(
        display.getByText(fill(fr.display.gameMasterCode, { code: gameMasterCode })),
    ).toBeVisible();

    const gm = await (await browser.newContext({ baseURL: dedicatedServer.url })).newPage();
    await gm.addInitScript(
        ([key, code]) => {
            localStorage.setItem(key, code);
        },
        [gameMasterCodeKey, gameMasterCode] as const,
    );
    await gm.goto('/gm/');

    // A phone registers meanwhile, and sees the lobby; the game waits for the end.
    const zoe = await joinOnNewPhone(browser, dedicatedServer.url, 'Zoé');
    await expect(zoe.getByText(fr.player.waiting)).toBeVisible();
    await gm.getByRole('radio').first().check();
    await expect(gm.getByText(fr.gm.intro.startHint)).toBeVisible();
    const start = gm.getByRole('button', { name: fr.gm.start.action, exact: true });
    await expect(start).toBeDisabled();

    await gm.getByRole('button', { name: fr.gm.slide.next, exact: true }).click();
    await expect(display.getByText('Rangez vos téléphones')).toBeVisible();
    await gm.getByRole('button', { name: fr.gm.intro.finish, exact: true }).click();
    await expect(qrCode).toBeVisible();
    await expect(start).toBeEnabled();

    await gm.getByRole('button', { name: fr.gm.intro.replay, exact: true }).click();
    await expect(display.getByText('Bienvenue à la soirée')).toBeVisible();
    await gm.getByRole('button', { name: fr.gm.intro.skip, exact: true }).click();
    await expect(qrCode).toBeVisible();
    await gm.context().close();
    await zoe.context().close();
});
