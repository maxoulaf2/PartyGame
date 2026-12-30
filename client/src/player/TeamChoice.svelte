<script lang="ts">
    import TeamTag from '../shared/components/TeamTag.svelte';
    import type { TeamId, TeamInfo } from '../shared/contracts';
    import { fr } from '../shared/i18n/fr';
    import { teamSizeText } from '../shared/i18n/teamText';

    interface Props {
        teams: readonly TeamInfo[];
        /** The team of the player, or null until they choose one. */
        teamId: TeamId | null;
        /** Whether the page shows the state of the server. */
        interactive: boolean;
        onchoose: (teamId: TeamId) => void;
    }

    let { teams, teamId, interactive, onchoose }: Props = $props();
</script>

<ul aria-label={fr.teams.title}>
    {#each teams as team (team.id)}
        {@const mine = team.id === teamId}
        <li>
            <button
                type="button"
                class:mine
                aria-pressed={mine}
                disabled={!interactive}
                onclick={() => {
                    if (!mine) {
                        onchoose(team.id);
                    }
                }}
            >
                <span class="head">
                    <TeamTag name={team.name} color={team.color} />
                    {#if mine}
                        <!-- Written, never told by the outline alone. -->
                        <span class="mark">✓ {fr.player.team.mine}</span>
                    {/if}
                </span>
                <span class="size">{teamSizeText(team)}</span>
                {#if team.members.length > 0}
                    <span class="members">{team.members.join(fr.teams.separator)}</span>
                {/if}
            </button>
        </li>
    {/each}
</ul>

<style>
    ul {
        display: flex;
        flex-direction: column;
        gap: 12px;
        width: 100%;
        max-width: 26rem;
        margin: 0;
        padding: 0;
        list-style: none;
    }

    button {
        display: flex;
        flex-direction: column;
        gap: 4px;
        width: 100%;
        min-height: var(--touch-target-min);
        padding: 12px 16px;
        border: var(--card-line) solid var(--color-night);
        border-radius: 18px;
        background: var(--color-surface);
        color: var(--color-on-surface);
        font: inherit;
        text-align: left;
        cursor: pointer;
        touch-action: manipulation;
    }

    .mine {
        border-color: var(--color-accent);
    }

    .head {
        display: flex;
        flex-wrap: wrap;
        align-items: center;
        justify-content: space-between;
        gap: 4px 12px;
        font-size: 1.25rem;
    }

    .mark {
        color: var(--color-accent);
        font-size: 1rem;
        font-weight: 800;
    }

    .size {
        font-weight: 700;
    }

    .members {
        color: var(--color-on-surface-muted);
        overflow-wrap: anywhere;
    }
</style>
