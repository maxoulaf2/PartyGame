<script lang="ts">
    import ConfirmDialog from '../shared/components/ConfirmDialog.svelte';
    import type { GameMasterSnapshot } from '../shared/contracts';
    import type { GameMasterSession } from '../shared/connection/gameMasterSession.svelte';
    import { countText } from '../shared/i18n/countText';
    import { fill } from '../shared/i18n/fill';
    import { fr } from '../shared/i18n/fr';

    interface Props {
        snapshot: GameMasterSnapshot;
        session: GameMasterSession;
        /** Whether the page is synchronized with the server: everything is disabled otherwise. */
        interactive: boolean;
    }

    let { snapshot, session, interactive }: Props = $props();

    let confirming = $state(false);
    let sending = $state(false);
    let failed = $state(false);

    const playerCount = $derived(snapshot.players.length);
    const enoughPlayers = $derived(playerCount >= snapshot.minimumPlayerCount);
    const packChosen = $derived(snapshot.selectedPackId !== null);
    // In the lobby, a slide is one of the introduction, which plays to its end first.
    const introOver = $derived(snapshot.slide === null);
    // Without any team, everyone plays alone.
    const playersWithoutTeam = $derived(
        snapshot.teams.length === 0 ? [] : snapshot.players.filter((p) => p.teamId === null),
    );
    const emptyTeams = $derived(snapshot.teams.filter((team) => team.members.length === 0));
    const teamHint = $derived(
        snapshot.teams.length === 1
            ? fr.gm.start.secondTeamRequired
            : playersWithoutTeam.length > 0
              ? fill(fr.gm.start.playersWithoutTeam, {
                    nicknames: playersWithoutTeam
                        .map((player) => player.nickname)
                        .join(fr.teams.separator),
                })
              : emptyTeams.length > 0
                ? fill(fr.gm.start.emptyTeams, {
                      teams: emptyTeams.map((team) => team.name).join(fr.teams.separator),
                  })
                : null,
    );
    const canStart = $derived(
        interactive && !sending && enoughPlayers && packChosen && introOver && teamHint === null,
    );
    // Every reason why the game cannot start yet, read with the button.
    const hints = $derived(
        [
            introOver ? null : 'start-intro-hint',
            packChosen ? null : 'start-pack-hint',
            enoughPlayers ? null : 'start-players-hint',
            teamHint === null ? null : 'start-teams-hint',
        ].filter((id) => id !== null),
    );

    async function start() {
        if (!canStart) {
            return;
        }
        sending = true;
        const outcome = await session.startGame();
        sending = false;
        confirming = false;
        // Too few players, no pack or already started: the snapshot shows it. A lost connection is for the
        // connection indicator to show.
        failed = outcome === 'StartFailed';
    }
</script>

<section class="start">
    <button
        type="button"
        disabled={!canStart}
        aria-describedby={hints.length > 0 ? hints.join(' ') : undefined}
        onclick={() => {
            failed = false;
            confirming = true;
        }}
    >
        {fr.gm.start.action}
    </button>
    {#if !introOver}
        <p id="start-intro-hint" class="hint">{fr.gm.intro.startHint}</p>
    {/if}
    {#if !packChosen}
        <p id="start-pack-hint" class="hint">{fr.gm.start.packRequired}</p>
    {/if}
    {#if !enoughPlayers}
        <p id="start-players-hint" class="hint">
            {countText(fr.gm.start.minimumPlayers, snapshot.minimumPlayerCount)}
        </p>
    {/if}
    {#if teamHint !== null}
        <p id="start-teams-hint" class="hint">{teamHint}</p>
    {/if}
    {#if failed && hints.length === 0}
        <p class="problem" role="alert">{fr.gm.start.failed}</p>
    {/if}
</section>
{#if confirming}
    <ConfirmDialog
        title={fr.gm.start.confirmTitle}
        message={countText(fr.gm.start.confirmMessage, playerCount)}
        confirmLabel={fr.gm.start.confirm}
        cancelLabel={fr.gm.start.cancel}
        confirmDisabled={!canStart}
        onconfirm={start}
        oncancel={() => (confirming = false)}
    />
{/if}

<style>
    .start {
        display: flex;
        flex-direction: column;
        gap: var(--space-s);
    }

    p {
        margin: 0;
    }

    button {
        min-height: var(--touch-target-min);
        padding: 0 var(--space-l);
        border: none;
        border-radius: var(--radius);
        background: var(--color-accent);
        color: var(--color-bg);
        font: inherit;
        font-size: 1.125rem;
        font-weight: 700;
        cursor: pointer;
        touch-action: manipulation;
    }

    button:disabled {
        opacity: 0.4;
        cursor: default;
    }

    .hint {
        color: var(--color-text-muted);
    }

    .problem {
        color: var(--color-accent);
        font-weight: 700;
    }
</style>
