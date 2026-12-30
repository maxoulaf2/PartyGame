<script lang="ts">
    import Glitter from '../shared/components/Glitter.svelte';
    import ConnectionIcon from '../shared/components/ConnectionIcon.svelte';
    import TeamTag from '../shared/components/TeamTag.svelte';
    import type { ServerClock } from '../shared/connection/clockSync.svelte';
    import type { DisplaySnapshot } from '../shared/contracts';
    import { countText } from '../shared/i18n/countText';
    import { fill } from '../shared/i18n/fill';
    import { fr } from '../shared/i18n/fr';
    import { rankText } from '../shared/i18n/rankText';
    import {
        isRevealed,
        podiumPosition,
        splitFinalRanking,
        untilNextReveal,
    } from '../shared/podium';
    import { playerListLayout, teamListLayout } from './playerListLayout';
    import { rankingEntries } from './rankingEntries';

    interface Props {
        snapshot: DisplaySnapshot;
        clock: Pick<ServerClock, 'serverNow'>;
    }

    let { snapshot, clock }: Props = $props();

    // Ranked by the server, ties in alphabetical order: shown as received, never sorted here.
    const ranking = $derived(rankingEntries(snapshot));
    // On the clock of the server: the podium is revealed from then on.
    const finishedAt = $derived(snapshot.finishedAt);

    // Read again at each step of the reveal, which the phones follow as well.
    let ticks = $state(0);
    const now = $derived.by(() => {
        void ticks;
        return clock.serverNow();
    });
    $effect(() => {
        const wait = untilNextReveal(finishedAt, now);
        if (wait === null) {
            return;
        }
        const timer = setTimeout(() => ticks++, wait);
        return () => clearTimeout(timer);
    });

    const final = $derived(splitFinalRanking(ranking));
    const inTeams = $derived(snapshot.teamRanking.length > 0);
    // Sized for every player, so that the podium and the rest read alike.
    const layout = $derived(
        inTeams ? teamListLayout(ranking.length) : playerListLayout(ranking.length),
    );
</script>

<!-- Beyond 12 players, or 4 teams with their members, the cards slim down so that all still fit. -->
<main
    style:--nickname-size={layout.fontSize}
    class:dense={ranking.length > 12 || (inTeams && ranking.length > 4)}
    class:in-teams={inTeams}
>
    <Glitter tv />
    <header>
        <p class="progress">{fr.game.finished}</p>
        <h1 class="gold-title">{fr.game.finalRanking}</h1>
    </header>
    {#if final.steps.length > 0}
        <!-- In the order of the ranking for screen readers, laid out as a podium. -->
        <ol class="podium" aria-label={fr.game.podiumLabel}>
            {#each final.steps as step (step.rank)}
                {@const rank = rankText(fr.game.rank, step.rank)}
                <!-- Ex aequo share their step, which widens with them. -->
                <!-- Hidden until revealed, its place kept so that the podium never moves. -->
                <li
                    class="step"
                    class:hidden={!isRevealed(step.rank, finishedAt, now)}
                    style:order={podiumPosition(step.rank)}
                >
                    <ul aria-label={fill(fr.game.podiumStepLabel, { rank })}>
                        {#each step.players as entry (entry.id)}
                            <li class:disconnected={!entry.isConnected}>
                                <!-- Plain text interpolation: Svelte escapes it, so a nickname is never read as HTML. -->
                                <span class="nickname"
                                    >{#if entry.team}
                                        <TeamTag name={entry.name} color={entry.team.color} />
                                        <span class="detail">{entry.team.detail}</span>
                                    {:else}{entry.name}{/if}</span
                                >
                                {#if !entry.isConnected}
                                    <!-- Muted and marked with an icon: never told apart by colour alone. -->
                                    <ConnectionIcon connected={false} />
                                    <span class="visually-hidden">({fr.display.disconnected})</span>
                                {/if}
                            </li>
                        {/each}
                    </ul>
                    <!-- Told apart by its written rank and its height, never by colour alone. Ex aequo
                         have the same score: the step shows it once. -->
                    <div class="block" data-rank={step.rank}>
                        <span class="rank">{rank}</span>
                        <span class="score">
                            {countText(fr.game.points, step.players[0]?.score ?? 0)}
                        </span>
                    </div>
                </li>
            {/each}
        </ol>
    {/if}
    {#if final.rest.length > 0}
        <ol
            class="rest"
            aria-label={fr.game.restLabel}
            style:--columns={layout.columns}
            style:--rows={Math.ceil(final.rest.length / layout.columns)}
        >
            {#each final.rest as entry (entry.id)}
                <li class:disconnected={!entry.isConnected}>
                    <span class="rank">{rankText(fr.game.rank, entry.rank)}</span>
                    <span class="nickname"
                        >{#if entry.team}
                            <TeamTag name={entry.name} color={entry.team.color} />
                            <span class="detail">{entry.team.detail}</span>
                        {:else}{entry.name}{/if}</span
                    >
                    {#if !entry.isConnected}
                        <ConnectionIcon connected={false} />
                        <span class="visually-hidden">({fr.display.disconnected})</span>
                    {/if}
                    <span class="score">{countText(fr.game.points, entry.score)}</span>
                </li>
            {/each}
        </ol>
    {/if}
    {#if snapshot.bestPlayers.length > 0}
        <!-- Once the podium is revealed, its place kept meanwhile. -->
        <p class="best" class:hidden={untilNextReveal(finishedAt, now) !== null}>
            {fill(fr.teams.bestPlayers, {
                nicknames: snapshot.bestPlayers.map((p) => p.nickname).join(fr.teams.separator),
                points: countText(fr.game.points, snapshot.bestPlayers[0]?.score ?? 0),
            })}
        </p>
    {/if}
</main>

<style>
    /* TVs may crop their edges (overscan): nothing essential within 5% of any border. */
    main {
        position: relative;
        isolation: isolate;
        display: flex;
        flex-direction: column;
        gap: calc(14 * var(--u));
        height: 100vh;
        padding: 5vh 5vw;
        overflow: hidden;
    }

    header {
        display: flex;
        flex-direction: column;
        align-items: center;
        gap: calc(6 * var(--u));
        text-align: center;
    }

    h1,
    p {
        margin: 0;
    }

    .progress {
        padding: calc(4 * var(--u)) calc(14 * var(--u));
        border-radius: 999px;
        background: var(--color-night);
        color: var(--color-text);
        font-size: calc(16 * var(--u));
        font-weight: 700;
    }

    h1 {
        font-size: calc(42 * var(--u));
        line-height: 1.05;
    }

    ol,
    ul {
        margin: 0;
        padding: 0;
        list-style: none;
    }

    .podium {
        display: flex;
        flex: 0 0 auto;
        align-items: flex-end;
        justify-content: center;
        gap: calc(16 * var(--u));
        font-size: var(--nickname-size);
        font-weight: 800;
        line-height: 1.25;
    }

    /* Its names side by side when the screen is wide enough, else on several rows: the step with
       the most ex aequo gives up the most width, but never below its longest nickname. */
    .step {
        display: flex;
        flex: 0 1 auto;
        flex-direction: column;
        gap: calc(8 * var(--u));
    }

    .step.hidden {
        visibility: hidden;
        opacity: 0;
        transform: translateY(4vh);
    }

    @media (prefers-reduced-motion: no-preference) {
        .step {
            transition:
                opacity 0.8s ease-out,
                transform 0.8s ease-out,
                visibility 0.8s;
        }
    }

    .step ul {
        display: flex;
        flex-wrap: wrap;
        align-content: flex-end;
        justify-content: center;
        gap: calc(6 * var(--u));
    }

    .step li {
        display: flex;
        align-items: center;
        gap: 0.4em;
        padding: 0.1em 0.5em;
        border: var(--card-line) solid var(--color-line);
        border-radius: calc(12 * var(--u));
        background: var(--color-surface);
        box-shadow: var(--shadow-raised);
    }

    .step .nickname {
        /* A nickname stays whole: its step widens to hold it. */
        white-space: nowrap;
    }

    /* The members of a team, under its name: they wrap, never widening its step. */
    .detail {
        display: block;
        font-size: 0.6em;
        font-weight: 700;
        white-space: normal;
    }

    .step .detail {
        max-width: 26vw;
    }

    .in-teams .step .nickname {
        text-align: center;
    }

    .in-teams .rest {
        max-width: none;
    }

    .best {
        align-self: center;
        font-size: calc(22 * var(--u));
        font-weight: 800;
        text-align: center;
    }

    .best.hidden {
        visibility: hidden;
    }

    .block {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        min-width: calc(200 * var(--u));
        border: var(--card-line) solid var(--color-line);
        border-bottom: none;
        border-radius: calc(18 * var(--u)) calc(18 * var(--u)) 0 0;
        background: var(--gold);
        color: var(--color-ink);
        line-height: 1.05;
        text-align: center;
    }

    /* The higher the rank, the higher the step. */
    .block[data-rank='1'] {
        height: calc(124 * var(--u));
    }

    .block[data-rank='2'] {
        height: calc(92 * var(--u));
        background: var(--color-silver);
    }

    .block[data-rank='3'] {
        height: calc(66 * var(--u));
        background: var(--color-bronze);
    }

    .block .rank {
        font-size: calc(40 * var(--u));
        font-family: var(--font-family-title);
        font-weight: 400;
    }

    .block .score {
        font-size: calc(17 * var(--u));
        font-weight: 700;
    }

    /* Filled column by column, so that the ranks read top to bottom. */
    .rest {
        display: grid;
        grid-template-rows: repeat(var(--rows), auto);
        grid-template-columns: repeat(var(--columns), minmax(0, 1fr));
        grid-auto-flow: column;
        align-content: start;
        gap: calc(8 * var(--u)) calc(14 * var(--u));
        /* A score stays close to its nickname, even in a single column. */
        width: 100%;
        max-width: calc(var(--columns) * 45vw);
        margin: 0 auto;
        font-size: var(--nickname-size);
        font-weight: 800;
        line-height: 1.25;
    }

    .rest li {
        display: flex;
        align-items: center;
        gap: 0.5em;
        min-width: 0;
        padding: 0.1em 0.6em;
        border: calc(2.5 * var(--u)) solid var(--color-line);
        border-radius: calc(12 * var(--u));
        background: var(--color-surface);
    }

    .rest .rank {
        flex: 0 0 2.6em;
        color: var(--color-accent);
    }

    .rest .nickname {
        flex: 1;
        min-width: 0;
        /* A nickname too wide for its column wraps rather than being cut. */
        overflow-wrap: anywhere;
    }

    .rest .score {
        flex: 0 0 auto;
        font-weight: 700;
        white-space: nowrap;
    }

    /* Muted rather than faded, which would fall short of 7:1. */
    .disconnected .nickname {
        color: var(--color-on-surface-muted);
    }

    .dense {
        --card-line: calc(2 * var(--u));
        gap: 1.5vh;
    }

    .dense .block[data-rank='1'] {
        height: 14vh;
    }

    .dense .block[data-rank='2'] {
        height: 11vh;
    }

    .dense .block[data-rank='3'] {
        height: 8vh;
    }

    .dense .rest {
        gap: 0.6vh 2vw;
    }

    .dense .rest li {
        padding: 0 0.5em;
        border-width: calc(2 * var(--u));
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
