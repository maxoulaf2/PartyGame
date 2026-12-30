<script lang="ts">
    import TeamTag from '../shared/components/TeamTag.svelte';
    import type { GameMasterSnapshot, TeamId } from '../shared/contracts';
    import type {
        GameMasterSession,
        NameTeamOutcome,
    } from '../shared/connection/gameMasterSession.svelte';
    import { fill } from '../shared/i18n/fill';
    import { fr } from '../shared/i18n/fr';
    import { teamSizeText } from '../shared/i18n/teamText';
    import NameForm from './NameForm.svelte';

    interface Props {
        snapshot: GameMasterSnapshot;
        session: GameMasterSession;
        /** Whether the page is synchronized with the server: everything is disabled otherwise. */
        interactive: boolean;
    }

    let { snapshot, session, interactive }: Props = $props();

    // One form at a time: a new team, or the team renamed.
    let naming = $state<TeamId | 'new' | null>(null);

    // The teams are fixed once the game starts, but for their names.
    const inLobby = $derived(snapshot.phase === 'Lobby');
    const someWithout = $derived(snapshot.players.some((player) => player.teamId === null));

    const texts = fr.gm.teams;
    const problems: Readonly<Record<Exclude<NameTeamOutcome, 'named'>, string>> = {
        NameInvalid: texts.problems.invalid,
        NameTaken: texts.problems.taken,
        TooManyTeams: texts.problems.tooMany,
        TeamUnknown: texts.problems.unknown,
        Failed: texts.problems.failed,
        MessageInvalid: texts.problems.failed,
        // For the connection indicator to show.
        unreachable: '',
    };

    async function name(sending: Promise<NameTeamOutcome>): Promise<string | null> {
        const outcome = await sending;
        return outcome === 'named' ? null : problems[outcome];
    }
</script>

{#if inLobby || snapshot.teams.length > 0}
    <section aria-labelledby="teams-title">
        <h2 id="teams-title">{fr.teams.title}</h2>
        {#if snapshot.teams.length === 0}
            <p class="hint">{texts.hint}</p>
        {:else}
            <ul aria-label={fr.teams.title}>
                {#each snapshot.teams as team (team.id)}
                    <li>
                        <div class="team">
                            <span class="name"><TeamTag name={team.name} color={team.color} /></span
                            >
                            <span class="size">{teamSizeText(team)}</span>
                            {#if naming !== team.id}
                                <button
                                    type="button"
                                    disabled={!interactive}
                                    aria-label={fill(texts.renameFor, { team: team.name })}
                                    onclick={() => (naming = team.id)}
                                >
                                    {fr.gm.rename.action}
                                </button>
                            {/if}
                            {#if inLobby}
                                <button
                                    type="button"
                                    disabled={!interactive}
                                    aria-label={fill(texts.deleteFor, { team: team.name })}
                                    onclick={() => session.deleteTeam(team.id)}
                                >
                                    {texts.delete}
                                </button>
                            {/if}
                        </div>
                        {#if team.members.length > 0}
                            <p class="members">{team.members.join(fr.teams.separator)}</p>
                        {/if}
                        {#if naming === team.id}
                            <NameForm
                                id="team-{team.id}"
                                label={fill(texts.renameLabel, { team: team.name })}
                                name={team.name}
                                problems={texts.problems}
                                send={(typed) => name(session.renameTeam(team.id, typed))}
                                {interactive}
                                onclose={() => (naming = null)}
                            />
                        {/if}
                    </li>
                {/each}
            </ul>
        {/if}
        {#if inLobby}
            {#if naming === 'new'}
                <NameForm
                    id="team-new"
                    label={texts.createLabel}
                    name=""
                    problems={texts.problems}
                    send={(typed) => name(session.createTeam(typed))}
                    {interactive}
                    onclose={() => (naming = null)}
                />
            {:else}
                <button type="button" disabled={!interactive} onclick={() => (naming = 'new')}>
                    {texts.create}
                </button>
            {/if}
            {#if snapshot.teams.length > 0 && someWithout}
                <button
                    type="button"
                    disabled={!interactive}
                    onclick={() => session.distributePlayers()}
                >
                    {texts.distribute}
                </button>
            {/if}
        {/if}
    </section>
{/if}

<style>
    section,
    ul,
    li {
        display: flex;
        flex-direction: column;
        gap: var(--space-s);
    }

    h2,
    p,
    ul {
        margin: 0;
        padding: 0;
    }

    h2 {
        font-size: 1.25rem;
    }

    li {
        padding: var(--space-s) var(--space-m);
        border-radius: var(--radius);
        background: var(--color-surface);
    }

    .team {
        display: flex;
        flex-wrap: wrap;
        align-items: center;
        gap: var(--space-s) var(--space-m);
        min-height: var(--touch-target-min);
    }

    .name {
        flex: 1 1 8rem;
        min-width: 0;
        font-size: 1.125rem;
    }

    .size {
        font-weight: 700;
    }

    .hint,
    .members {
        color: var(--color-text-muted);
        overflow-wrap: anywhere;
    }

    button {
        min-height: var(--touch-target-min);
        padding: 0 var(--space-m);
        border: 2px solid var(--color-text-muted);
        border-radius: var(--radius);
        background: transparent;
        color: var(--color-text);
        font: inherit;
        font-weight: 700;
        cursor: pointer;
        touch-action: manipulation;
    }

    button:disabled {
        opacity: 0.4;
        cursor: default;
    }
</style>
