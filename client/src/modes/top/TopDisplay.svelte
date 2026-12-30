<script lang="ts">
    import FullScreenImage from '../../shared/components/FullScreenImage.svelte';
    import type { TopDisplayView } from '../../shared/contracts';
    import { fill } from '../../shared/i18n/fill';
    import { fr } from '../../shared/i18n/fr';
    import { queueText } from '../../shared/i18n/queueText';
    import { formatNumber } from '../../shared/i18n/numberText';
    import type { DisplayViewProps } from '../../shared/modeViews';

    let { view, round, playerName, reportMediaFailure }: DisplayViewProps<TopDisplayView> =
        $props();

    // An image that cannot be loaded leaves the question on screen without it: never a broken
    // image on the TV, and the game master hears of it.
    let failedImage = $state<string | null>(null);
    const image = $derived(view.imageUrl !== failedImage ? view.imageUrl : null);

    const fullScreen = $derived(view.imageFullScreen && image !== null);

    function imageFailed(url: string) {
        failedImage = url;
        reportMediaFailure(url);
    }

    // Two columns past five answers: ten still read from the back of the room.
    const columns = $derived(view.answers.length > 5 ? 2 : 1);
</script>

<main inert={fullScreen}>
    <header>
        <p class="round">{round.title}</p>
        <p class="progress">
            {fill(fr.modes.top.question, {
                number: view.questionNumber,
                count: view.questionCount,
            })}
        </p>
    </header>
    <div class="question">
        {#if view.text === null}
            <p class="upcoming">
                {fill(fr.modes.top.display.upcoming, { number: view.questionNumber })}
            </p>
        {:else}
            {#if image && !fullScreen}
                {@const src = image}
                <img {src} alt={fr.modes.top.display.imageLabel} onerror={() => imageFailed(src)} />
            {/if}
            <h1>{view.text}</h1>
        {/if}
    </div>
    <!-- Filled down each column, in the order of the ranking. -->
    <ol
        class="ranking"
        aria-label={fr.modes.top.display.rankingLabel}
        style:--rows={Math.ceil(view.answers.length / columns)}
        style:--columns={columns}
    >
        {#each view.answers as answer (answer.rank)}
            <!-- Told apart by their text and their outline, never by a color alone: found
                 answers are solid with their points and finder, revealed ones dashed. -->
            <li
                class:found={answer.foundBy !== null}
                class:revealed={answer.text !== null && answer.foundBy === null}
            >
                <span class="rank">{answer.rank}</span>
                <span class="text">{answer.text ?? fr.modes.top.display.hidden}</span>
                {#if answer.foundBy !== null}
                    <span class="points">
                        {fill(fr.modes.top.points, { points: formatNumber(answer.points) })}
                    </span>
                    <span class="finder">{answer.foundBy}</span>
                {/if}
            </li>
        {/each}
    </ol>
    {#if view.winner !== null}
        <!-- Plain text interpolation: Svelte escapes it, so a nickname is never read as HTML. -->
        <p class="winner" role="status">
            {fill(fr.modes.top.hasHand, { nickname: playerName(view.winner) })}
        </p>
        {#if view.queue.length > 0}
            <p class="queue">{queueText(view.queue.map(playerName))}</p>
        {/if}
    {/if}
</main>

<!-- Over the question, which is out of reach meanwhile. -->
{#if fullScreen && image}
    {@const src = image}
    <FullScreenImage
        {src}
        alt={fr.modes.top.display.imageLabel}
        onerror={() => imageFailed(src)}
        children={view.winner !== null ? vital : undefined}
    />
{/if}

{#snippet vital()}
    <!-- Plain text interpolation: Svelte escapes it, so a nickname is never read as HTML. -->
    {#if view.winner !== null}{fill(fr.modes.top.hasHand, {
            nickname: playerName(view.winner),
        })}{/if}
{/snippet}

<style>
    /* Read from 3 m on a 1080p TV. TVs may crop their edges (overscan): nothing essential within
       5% of any border. */
    main {
        display: flex;
        flex-direction: column;
        gap: 2.5vh;
        height: 100vh;
        padding: 6vh 6vw;
        overflow: hidden;
    }

    header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        gap: 4vw;
        font-weight: 700;
    }

    h1,
    p,
    ol {
        margin: 0;
    }

    .round {
        padding: 0.1em 0.5em;
        border-radius: 999px;
        background: var(--color-night);
        color: var(--color-accent);
        overflow-wrap: anywhere;
    }

    .progress {
        color: var(--color-text-muted);
    }

    .question {
        display: flex;
        flex: none;
        align-items: center;
        gap: 3vw;
    }

    .upcoming {
        flex: 1 1 0;
        color: var(--color-text-muted);
        font-size: 4rem;
        font-weight: 800;
        text-align: center;
    }

    img {
        flex: none;
        max-width: 20vw;
        max-height: 18vh;
        border-radius: var(--radius);
        object-fit: contain;
    }

    h1 {
        flex: 1 1 0;
        font-size: 3rem;
        line-height: 1.2;
        overflow-wrap: anywhere;
    }

    .ranking {
        display: grid;
        flex: 1 1 auto;
        grid-auto-flow: column;
        grid-template-rows: repeat(var(--rows), minmax(0, 1fr));
        grid-template-columns: repeat(var(--columns), minmax(0, 1fr));
        gap: 1.5vh 2vw;
        min-height: 0;
        padding: 0;
        list-style: none;
    }

    li {
        display: flex;
        align-items: center;
        gap: 1.5vw;
        min-height: 0;
        padding: 0 1.5vw;
        border: var(--card-line) solid var(--color-line);
        border-radius: calc(20 * var(--u));
        background: var(--color-night);
        color: var(--color-text-muted);
        font-size: 2.5rem;
        font-weight: 800;
    }

    .rank {
        flex: none;
        min-width: 1.6em;
        text-align: center;
    }

    .text {
        flex: 1 1 auto;
        min-width: 0;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    .found {
        background: var(--color-champagne);
        box-shadow: var(--shadow-raised);
        color: var(--color-ink);
    }

    .revealed {
        border-style: dashed;
        color: var(--color-text);
    }

    .points,
    .finder {
        flex: none;
        font-size: 2rem;
    }

    .points {
        padding: 0.05em 0.4em;
        border-radius: 999px;
        background: var(--color-night);
        color: var(--color-accent);
    }

    .finder {
        max-width: 25%;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    /* Who answers, readable from the back of the room. */
    .winner {
        padding: 1.5vh 2vw;
        border: var(--card-line) solid var(--color-line);
        border-radius: calc(26 * var(--u));
        background: var(--gold);
        box-shadow: var(--shadow-raised);
        color: var(--color-ink);
        font-size: 3.5rem;
        font-weight: 800;
        text-align: center;
        overflow-wrap: anywhere;
    }

    /* Who answers next, under who has the hand. */
    .queue {
        font-size: 3rem;
        font-weight: 700;
        text-align: center;
        overflow-wrap: anywhere;
    }
</style>
