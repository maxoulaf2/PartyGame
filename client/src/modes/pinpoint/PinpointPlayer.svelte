<script lang="ts">
    import Countdown from '../../shared/components/Countdown.svelte';
    import type {
        PinpointPlaceMarker,
        PinpointPlayerView,
        PinpointSpot,
    } from '../../shared/contracts';
    import { countText } from '../../shared/i18n/countText';
    import { fill } from '../../shared/i18n/fill';
    import { fr } from '../../shared/i18n/fr';
    import { formatNumber } from '../../shared/i18n/numberText';
    import type { PlayerViewProps } from '../../shared/modeViews';
    import PinpointSurface from './PinpointSurface.svelte';

    // The image and as little as possible around it: the clue is on the TV screen.
    let {
        view,
        round,
        score,
        clock,
        interactive,
        send,
        pending,
    }: PlayerViewProps<PinpointPlayerView, PinpointPlaceMarker> = $props();

    const texts = fr.modes.pinpoint;

    // The last marker sent and not acknowledged yet, shown at once. The snapshot wins once the
    // markers are locked.
    const sent = $derived(
        view.phase === 'Answering'
            ? pending.filter((intent) => intent.questionNumber === view.questionNumber).at(-1)
            : undefined,
    );
    const marker = $derived<PinpointSpot | null>(sent ? { x: sent.x, y: sent.y } : view.marker);
    const confirmed = $derived(view.confirmed || sent?.confirmed === true);
    const open = $derived(view.phase === 'Answering' && view.participating && !confirmed);

    const status = $derived.by(() => {
        if (!view.participating) {
            return texts.player.nextQuestion;
        }
        switch (view.phase) {
            case 'Observing':
                return texts.player.observe;
            case 'Answering':
                return view.confirmed ? texts.player.recorded : texts.player.pending;
            case 'Locked':
                return view.confirmed
                    ? texts.player.recorded
                    : view.marker
                      ? texts.player.kept
                      : texts.timeUp;
            default:
                return '';
        }
    });

    function place({ x, y }: PinpointSpot, confirm: boolean) {
        if (!interactive || !open) {
            return;
        }
        send({
            type: 'pinpoint.placeMarker',
            roundId: round.roundId,
            questionNumber: view.questionNumber,
            x,
            y,
            confirmed: confirm,
        });
    }
</script>

{#if view.imageUrl === null}
    <main class="waiting">
        <p>
            {fill(texts.question, { number: view.questionNumber, count: view.questionCount })}
        </p>
        <p class="look">{texts.player.lookAtDisplay}</p>
    </main>
{:else}
    <main>
        <div class="image">
            {#key view.questionNumber}
                <PinpointSurface
                    src={view.imageUrl}
                    {marker}
                    target={view.target}
                    enabled={interactive && open}
                    tentative={!confirmed && view.phase === 'Answering'}
                    onplace={(spot) => place(spot, false)}
                />
            {/key}
        </div>
        <div class="bar">
            {#if view.answersCloseAt !== null}
                <p class="countdown">
                    <Countdown closeAt={view.answersCloseAt} {clock} label={texts.timeLeft} />
                </p>
            {/if}
            {#if open}
                <button
                    type="button"
                    disabled={!interactive || marker === null}
                    onclick={() => marker && place(marker, true)}
                >
                    {marker === null ? texts.player.touchImage : texts.player.confirm}
                </button>
            {:else if view.phase === 'Revealed' && view.points !== null}
                <!-- Both computed by the server: the phone adds nothing up. -->
                <p class="earned">
                    {fill(texts.pointsEarned, { points: formatNumber(view.points) })}
                </p>
                <p class="score">{countText(texts.player.score, score)}</p>
            {:else}
                <p class="status" role="status">{status}</p>
            {/if}
        </div>
    </main>
{/if}

<style>
    /* Exactly the screen: the image takes all the bar leaves it, without scrolling. */
    main {
        display: flex;
        flex-direction: column;
        height: 100vh;
        height: 100dvh;
        padding: env(safe-area-inset-top) env(safe-area-inset-right) env(safe-area-inset-bottom)
            env(safe-area-inset-left);
        overflow: hidden;
    }

    .waiting {
        justify-content: center;
        gap: var(--space-m);
        padding: var(--space-m);
        text-align: center;
    }

    p {
        margin: 0;
        font-weight: 700;
    }

    .look {
        color: var(--color-text-muted);
        font-size: 1.5rem;
    }

    .image {
        flex: 1 1 0;
        min-width: 0;
        min-height: 0;
    }

    .bar {
        display: flex;
        flex: none;
        flex-wrap: wrap;
        justify-content: center;
        align-items: center;
        gap: var(--space-s) var(--space-m);
        min-height: calc(var(--touch-target-min) + 2 * var(--space-s));
        padding: var(--space-s) var(--space-m);
        text-align: center;
    }

    .countdown {
        min-width: 2ch;
        color: var(--color-accent);
        font-size: 1.75rem;
        line-height: 1;
    }

    .status {
        flex: 1 1 0;
    }

    .earned {
        font-size: 1.75rem;
        font-weight: 800;
        line-height: 1;
    }

    .score {
        color: var(--color-text-muted);
    }

    button {
        flex: 1 1 0;
        min-height: var(--touch-target-min);
        padding: 0 var(--space-m);
        border: var(--card-line) solid var(--color-line);
        border-radius: var(--radius);
        background: var(--gold);
        color: var(--color-ink);
        font: inherit;
        font-size: 1.25rem;
        font-weight: 700;
        touch-action: manipulation;
    }

    button:disabled {
        opacity: 0.5;
    }

    /* Lying down, the bar goes beside the image. */
    @media (orientation: landscape) {
        main:not(.waiting) {
            flex-direction: row;
        }

        .bar {
            flex-direction: column;
            flex-wrap: nowrap;
            width: 9.5rem;
        }

        .status,
        button {
            flex: none;
            width: 100%;
        }
    }
</style>
