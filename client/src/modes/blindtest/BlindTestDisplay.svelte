<script lang="ts">
    import { onDestroy } from 'svelte';
    import { excerptPlayer } from '../../shared/audio/excerptPlayer';
    import type { BlindTestDisplayView } from '../../shared/contracts';
    import { fill } from '../../shared/i18n/fill';
    import { fr } from '../../shared/i18n/fr';
    import { queueText } from '../../shared/i18n/queueText';
    import type { DisplayViewProps } from '../../shared/modeViews';

    let {
        view,
        round,
        clock,
        playerName,
        reportMediaFailure,
    }: DisplayViewProps<BlindTestDisplayView> = $props();

    // At every snapshot, and at every clock synchronization, which the player reads: preloaded
    // while announced, played on time, paused while a player answers.
    const player = excerptPlayer();
    $effect(() => {
        player.play(view.playback, clock, reportMediaFailure);
    });
    onDestroy(() => player.stop());

    // An image that cannot be loaded leaves the reveal without it: never a broken image on the
    // TV, and the game master hears of it.
    let failedImage = $state<string | null>(null);
    const image = $derived(view.imageUrl !== failedImage ? view.imageUrl : null);

    function imageFailed(url: string) {
        failedImage = url;
        reportMediaFailure(url);
    }
</script>

<main>
    <header>
        <p class="round">{round.title}</p>
    </header>
    <div class="track">
        {#if view.title !== null}
            <!-- The reveal: the track, then who found what below. -->
            {#if image}
                {@const src = image}
                <img
                    {src}
                    alt={fr.modes.blindtest.display.imageLabel}
                    onerror={() => imageFailed(src)}
                />
            {/if}
            <h1 class="title gold-title">{view.title}</h1>
            {#if view.artist !== null}
                <p class="artist">
                    {fill(fr.modes.blindtest.display.artist, { artist: view.artist })}
                </p>
            {/if}
        {:else}
            <h1 class="gold-title">
                {fill(fr.modes.blindtest.track, {
                    number: view.trackNumber,
                    count: view.trackCount,
                })}
            </h1>
        {/if}
        {#if view.phase === 'Revealed' && view.titleFoundBy === null && view.artistFoundBy === null}
            <p class="hint">{fr.modes.blindtest.nobodyFound}</p>
        {:else if view.phase === 'Ready'}
            <p class="hint">{fr.modes.blindtest.display.ready}</p>
        {:else if view.phase === 'Listening'}
            <p class="hint listen">{fr.modes.blindtest.display.listen}</p>
        {/if}
    </div>
    {#if view.titleFoundBy !== null || view.artistFoundBy !== null}
        <ul class="found">
            {#if view.titleFoundBy !== null}
                <li>{fill(fr.modes.blindtest.titleFoundBy, { nickname: view.titleFoundBy })}</li>
            {/if}
            {#if view.artistFoundBy !== null}
                <li>{fill(fr.modes.blindtest.artistFoundBy, { nickname: view.artistFoundBy })}</li>
            {/if}
        </ul>
    {/if}
    {#if view.winner !== null}
        <!-- Plain text interpolation: Svelte escapes it, so a nickname is never read as HTML. -->
        <p class="winner" role="status">
            {fill(fr.modes.blindtest.hasHand, { nickname: playerName(view.winner) })}
        </p>
        {#if view.queue.length > 0}
            <p class="queue">{queueText(view.queue.map(playerName))}</p>
        {/if}
    {/if}
</main>

<style>
    /* Read from 3 m on a 1080p TV. TVs may crop their edges (overscan): nothing essential within
       5% of any border. */
    main {
        display: flex;
        flex-direction: column;
        gap: 3vh;
        height: 100vh;
        padding: 6vh 6vw;
        overflow: hidden;
    }

    header {
        font-weight: 700;
    }

    h1,
    p {
        margin: 0;
    }

    .round,
    .listen {
        padding: 0.1em 0.5em;
        border-radius: 999px;
        background: var(--color-night);
    }

    .round {
        width: fit-content;
        color: var(--color-accent);
        overflow-wrap: anywhere;
    }

    .track {
        display: flex;
        flex: 1 1 auto;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        gap: 3vh;
        text-align: center;
    }

    h1 {
        font-size: 6rem;
        line-height: 1.1;
    }

    .title {
        font-size: 5rem;
        overflow-wrap: anywhere;
    }

    /* The title, the moment it is revealed. */
    @media (prefers-reduced-motion: no-preference) {
        .title {
            animation:
                reveal-highlight 0.6s ease-out,
                gold-glint 7s ease-in-out 0.6s infinite;
        }
    }

    .artist {
        font-size: 3.5rem;
        font-weight: 700;
        overflow-wrap: anywhere;
    }

    img {
        max-width: 50vw;
        max-height: 35vh;
        object-fit: contain;
        border-radius: var(--radius);
    }

    .hint {
        color: var(--color-text-muted);
        font-size: 3rem;
        font-weight: 700;
    }

    .listen {
        color: var(--color-accent);
    }

    .found {
        display: flex;
        flex-wrap: wrap;
        justify-content: center;
        gap: 1vh 4vw;
        margin: 0;
        padding: 0;
        list-style: none;
        font-size: 3rem;
        font-weight: 700;
        text-align: center;
        overflow-wrap: anywhere;
    }

    /* Who answers, readable from the back of the room. */
    .winner {
        padding: 2vh 2vw;
        border: var(--card-line) solid var(--color-line);
        border-radius: calc(26 * var(--u));
        background: var(--gold);
        box-shadow: var(--shadow-raised);
        color: var(--color-ink);
        font-size: 5rem;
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
