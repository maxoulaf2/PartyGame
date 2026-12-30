<script lang="ts">
    import Countdown from '../../shared/components/Countdown.svelte';
    import type { PinpointDisplayView } from '../../shared/contracts';
    import { fill } from '../../shared/i18n/fill';
    import { fr } from '../../shared/i18n/fr';
    import { formatNumber } from '../../shared/i18n/numberText';
    import type { DisplayViewProps } from '../../shared/modeViews';
    import PinpointImage from './PinpointImage.svelte';

    let { view, round, clock, reportMediaFailure }: DisplayViewProps<PinpointDisplayView> =
        $props();

    const texts = fr.modes.pinpoint;

    // An image that cannot be loaded leaves the rest on screen without it, and the game master
    // hears of it: the phones show the image too.
    let failedImage = $state<string | null>(null);
    const image = $derived(view.imageUrl !== failedImage ? view.imageUrl : null);

    const markers = $derived(
        (view.reveal?.markers ?? []).map((marker, index) => ({
            id: `${index}`,
            spot: marker.spot,
            label: `${marker.rank}`,
            highlighted: marker.rank === 1,
        })),
    );

    function imageFailed(url: string) {
        failedImage = url;
        reportMediaFailure(url);
    }
</script>

<main>
    <header>
        <p class="round">{round.title}</p>
        <div class="status">
            <p class="muted">
                {fill(texts.question, { number: view.questionNumber, count: view.questionCount })}
            </p>
            {#if view.participantCount > 0}
                <!-- How many confirmed, never where. -->
                <p class="muted">
                    {fill(texts.confirmed, {
                        confirmed: view.answeredCount,
                        participants: view.participantCount,
                    })}
                </p>
            {/if}
            {#if view.answersCloseAt !== null}
                <p class="countdown">
                    <Countdown closeAt={view.answersCloseAt} {clock} label={texts.timeLeft} />
                </p>
            {:else if view.phase === 'Locked'}
                <p class="time-up">
                    {view.answeredCount === view.participantCount
                        ? texts.allConfirmed
                        : texts.timeUp}
                </p>
            {/if}
        </div>
    </header>
    {#if view.phase === 'Presentation'}
        <p class="upcoming">{fill(texts.display.upcoming, { number: view.questionNumber })}</p>
    {:else}
        <!-- The line of the clue is there from the start: the image never moves. -->
        {#if view.text === null}
            <p class="clue muted">{texts.display.observe}</p>
        {:else}
            <h1 class="clue" class:short={view.text.length <= 40}>{view.text}</h1>
        {/if}
        <div class="scene">
            <div class="image">
                {#if image}
                    {@const src = image}
                    {#key src}
                        <PinpointImage
                            {src}
                            target={view.reveal?.target ?? null}
                            {markers}
                            onfailure={() => imageFailed(src)}
                        />
                    {/key}
                {/if}
            </div>
            {#if view.reveal && (view.reveal.markers.length > 0 || view.reveal.withoutMarker.length > 0)}
                <section class="results" class:many={view.reveal.markers.length > 10}>
                    <ol aria-label={texts.display.resultsLabel}>
                        {#each view.reveal.markers as marker, index (index)}
                            <li class:best={marker.rank === 1}>
                                <span class="rank">{marker.rank}</span>
                                <!-- Plain text interpolation: Svelte escapes nicknames. -->
                                <span class="nickname">{marker.nickname}</span>
                                <span class="points">
                                    {fill(texts.pointsEarned, {
                                        points: formatNumber(marker.points),
                                    })}
                                </span>
                            </li>
                        {/each}
                    </ol>
                    {#if view.reveal.withoutMarker.length > 0}
                        <p class="without">
                            <span class="muted">{texts.display.withoutMarker}</span>
                            {view.reveal.withoutMarker.join(', ')}
                        </p>
                    {/if}
                </section>
            {/if}
        </div>
    {/if}
</main>

<style>
    /* Read from 3 m on a 1080p TV, without scrolling. TVs may crop their edges (overscan):
       nothing essential within 5% of any border. */
    main {
        display: flex;
        flex-direction: column;
        gap: 2vh;
        height: 100vh;
        padding: 5vh 5vw;
        overflow: hidden;
        --pin-size: 3.5rem;
    }

    header {
        display: flex;
        justify-content: space-between;
        align-items: center;
        gap: 4vw;
        font-weight: 700;
    }

    h1,
    p {
        margin: 0;
    }

    .round,
    .countdown,
    .time-up {
        padding: 0.1em 0.5em;
        border-radius: 999px;
        background: var(--color-night);
        color: var(--color-accent);
    }

    .round {
        overflow-wrap: anywhere;
    }

    .status {
        display: flex;
        flex: none;
        align-items: center;
        gap: 3vw;
        /* The height of the countdown, there or not. */
        min-height: 4.2rem;
    }

    .muted {
        color: var(--color-text-muted);
    }

    .countdown {
        min-width: 2.5ch;
        font-size: 3.5rem;
        line-height: 1;
        text-align: right;
    }

    .time-up {
        font-size: 2rem;
    }

    .upcoming {
        margin: auto;
        color: var(--color-text-muted);
        font-size: 5rem;
        font-weight: 800;
    }

    /* 200 characters fit in two lines. */
    .clue {
        flex: none;
        min-height: 5.4rem;
        display: grid;
        place-content: center;
        font-size: 2.25rem;
        font-weight: 800;
        line-height: 1.2;
        overflow-wrap: anywhere;
        text-align: center;
    }

    .clue.short {
        font-size: 3.5rem;
    }

    .scene {
        display: flex;
        flex: 1 1 0;
        gap: 2vw;
        min-height: 0;
    }

    .image {
        flex: 1 1 0;
        min-width: 0;
    }

    .results {
        display: flex;
        flex: none;
        flex-direction: column;
        justify-content: center;
        gap: 1.5vh;
        width: 26vw;
        font-size: 1.75rem;
    }

    /* Up to 20 players without scrolling. */
    .results.many {
        gap: 0.8vh;
        font-size: 1.25rem;
    }

    ol {
        display: flex;
        flex-direction: column;
        gap: 0.2em;
        margin: 0;
        padding: 0;
        list-style: none;
    }

    li {
        display: flex;
        align-items: center;
        gap: 0.6em;
        padding: 0.1em 0.5em;
        border-radius: 0.5em;
        background: var(--color-surface);
        color: var(--color-on-surface);
        font-weight: 700;
        line-height: 1.35;
    }

    /* Told by its rank as well, never by its color alone. */
    li.best {
        background: var(--gold);
        color: var(--color-ink);
    }

    .rank {
        flex: none;
        min-width: 1.4em;
        font-weight: 800;
        text-align: center;
    }

    .nickname {
        flex: 1 1 0;
        min-width: 0;
        overflow: hidden;
        text-overflow: ellipsis;
        white-space: nowrap;
    }

    .points {
        flex: none;
        font-variant-numeric: tabular-nums;
    }

    .without {
        font-size: 0.85em;
        overflow-wrap: anywhere;
    }

    @media (prefers-reduced-motion: no-preference) {
        .clue,
        .image,
        .results {
            animation: appear 0.4s ease-out;
        }
    }

    @keyframes appear {
        from {
            opacity: 0;
        }
    }
</style>
