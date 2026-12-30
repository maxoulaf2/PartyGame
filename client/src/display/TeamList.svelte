<script lang="ts">
    import ConnectionIcon from '../shared/components/ConnectionIcon.svelte';
    import TeamTag from '../shared/components/TeamTag.svelte';
    import type { DisplayPlayer, TeamId, TeamInfo } from '../shared/contracts';
    import { fr } from '../shared/i18n/fr';
    import { teamSizeText } from '../shared/i18n/teamText';

    interface Props {
        teams: readonly TeamInfo[];
        /** In order of arrival, as the server sends them. */
        players: readonly DisplayPlayer[];
    }

    let { teams, players }: Props = $props();

    const membersOf = (teamId: TeamId | null) => players.filter((p) => p.teamId === teamId);
    const without = $derived(membersOf(null));
</script>

{#snippet names(members: readonly DisplayPlayer[])}
    <ul class="names">
        {#each members as player (player.id)}
            <li>
                <!-- Plain text interpolation: Svelte escapes it, so a nickname is never read as HTML. -->
                {player.nickname}
                {#if !player.isConnected}
                    <ConnectionIcon connected={false} />
                    <span class="visually-hidden">({fr.display.disconnected})</span>
                {/if}
            </li>
        {/each}
    </ul>
{/snippet}

<!-- Beyond 14 players, or 4 teams, smaller names so that everybody fits. -->
<div class="teams" class:dense={players.length > 14 || teams.length > 4}>
    <ul class="cards" aria-label={fr.teams.title}>
        {#each teams as team (team.id)}
            <li class="card">
                <p class="head">
                    <TeamTag name={team.name} color={team.color} />
                    <span class="size">{teamSizeText(team)}</span>
                </p>
                {@render names(membersOf(team.id))}
            </li>
        {/each}
    </ul>
    {#if without.length > 0}
        <div class="without">
            <p class="size">{fr.teams.without}</p>
            {@render names(without)}
        </div>
    {/if}
</div>

<style>
    .teams {
        display: flex;
        flex-direction: column;
        gap: 1.6vh;
        font-size: 3.2vh;
        line-height: 1.25;
    }

    .dense {
        font-size: 2.5vh;
    }

    p,
    ul {
        margin: 0;
        padding: 0;
        list-style: none;
    }

    .cards {
        display: grid;
        grid-template-columns: repeat(2, minmax(0, 1fr));
        gap: 1.4vh 1.2vw;
    }

    .card,
    .without {
        display: flex;
        flex-direction: column;
        gap: 0.8vh;
        min-width: 0;
        padding: 1.2vh 1vw;
        border: calc(2 * var(--u)) solid var(--color-line);
        border-radius: calc(14 * var(--u));
        background: var(--color-surface);
        color: var(--color-on-surface);
    }

    .without {
        border-style: dashed;
    }

    .head {
        display: flex;
        flex-wrap: wrap;
        align-items: center;
        gap: 0.2em 0.6em;
    }

    .size {
        color: var(--color-on-surface-muted);
        font-size: 0.85em;
        font-weight: 700;
    }

    .names {
        display: flex;
        flex-wrap: wrap;
        gap: 0 1em;
        font-weight: 700;
    }

    .names li {
        display: flex;
        align-items: center;
        gap: 0.3em;
        overflow-wrap: anywhere;
    }

    .visually-hidden {
        position: absolute;
        width: 1px;
        height: 1px;
        overflow: hidden;
        clip-path: inset(50%);
        white-space: nowrap;
    }
</style>
