<script lang="ts">
    import ConfirmDialog from '../../shared/components/ConfirmDialog.svelte';
    import Countdown from '../../shared/components/Countdown.svelte';
    import type {
        PinpointGameMasterView,
        PinpointNextQuestion,
        PinpointRevealTarget,
        PinpointShowClue,
        PinpointShowImage,
        PinpointSkipQuestion,
    } from '../../shared/contracts';
    import { fill } from '../../shared/i18n/fill';
    import { fr } from '../../shared/i18n/fr';
    import { formatNumber } from '../../shared/i18n/numberText';
    import type { GameMasterViewProps } from '../../shared/modeViews';
    import PinpointImage from './PinpointImage.svelte';

    type Intent =
        | PinpointShowImage
        | PinpointShowClue
        | PinpointRevealTarget
        | PinpointNextQuestion
        | PinpointSkipQuestion;

    let {
        view,
        round,
        clock,
        interactive,
        send,
    }: GameMasterViewProps<PinpointGameMasterView, Intent> = $props();

    const texts = fr.modes.pinpoint;

    let sending = $state(false);
    // The question the game master asked to skip, until they confirm or cancel. The dialog goes away
    // on its own once the round moves on, for instance by a second console.
    let skipping = $state<number | null>(null);
    const confirmingSkip = $derived(skipping === view.questionNumber && view.phase !== 'Revealed');

    const lastQuestion = $derived(view.questionNumber === view.questionCount);
    const confirmedCount = $derived(view.markers.filter((marker) => marker.confirmed).length);
    const allConfirmed = $derived(
        view.markers.length > 0 && confirmedCount === view.markers.length,
    );
    const best = $derived(Math.max(0, ...view.markers.map((marker) => marker.points ?? 0)));

    /** The step that follows each phase, or none while the players put their markers. */
    const nextStep = $derived.by((): { type: Intent['type']; label: string } | null => {
        switch (view.phase) {
            case 'Presentation':
                return { type: 'pinpoint.showImage', label: texts.gm.showImage };
            case 'Observing':
                return { type: 'pinpoint.showClue', label: texts.gm.showClue };
            case 'Locked':
                return { type: 'pinpoint.revealTarget', label: texts.gm.reveal };
            case 'Revealed':
                return {
                    type: 'pinpoint.nextQuestion',
                    label: lastQuestion ? texts.gm.endRound : texts.gm.nextQuestion,
                };
            default:
                return null;
        }
    });

    // Numbered as in the list below the image.
    const markers = $derived(
        view.markers.flatMap((marker, index) =>
            marker.spot
                ? [
                      {
                          id: marker.playerId,
                          spot: marker.spot,
                          label: `${index + 1}`,
                          tentative: !marker.confirmed,
                          highlighted: best > 0 && marker.points === best,
                      },
                  ]
                : [],
        ),
    );

    async function step(type: Intent['type'], questionNumber = view.questionNumber) {
        if (!interactive || sending) {
            return;
        }
        sending = true;
        // Each intent names its question: sent again, or by a second console, it changes nothing.
        await send({ type, roundId: round.roundId, questionNumber });
        sending = false;
    }

    async function skip(questionNumber: number) {
        await step('pinpoint.skipQuestion', questionNumber);
        skipping = null;
    }
</script>

<div class="pinpoint">
    <div class="heading">
        <p class="progress">
            {fill(texts.question, { number: view.questionNumber, count: view.questionCount })}
        </p>
        {#if view.answersCloseAt !== null}
            <p class="countdown">
                <Countdown closeAt={view.answersCloseAt} {clock} label={texts.timeLeft} />
            </p>
        {:else if view.phase === 'Locked' && !allConfirmed}
            <p class="time-up">{texts.timeUp}</p>
        {/if}
    </div>
    <h3>{view.text}</h3>
    {#if view.phase === 'Presentation'}
        <p class="hidden-label">{texts.gm.nothingShown}</p>
    {:else if view.phase === 'Observing'}
        <p class="hidden-label">{texts.gm.clueHidden}</p>
    {/if}
    <!-- Before the image: the actions stay in sight. -->
    <div class="actions">
        {#if nextStep}
            {@const { type, label } = nextStep}
            <button type="button" disabled={!interactive || sending} onclick={() => step(type)}>
                {label}
            </button>
        {/if}
        {#if view.phase !== 'Revealed'}
            <button
                type="button"
                class="secondary"
                disabled={!interactive || sending}
                onclick={() => (skipping = view.questionNumber)}
            >
                {texts.gm.skipQuestion}
            </button>
        {/if}
    </div>
    <div class="image">
        {#key view.imageUrl}
            <PinpointImage src={view.imageUrl} target={view.target} {markers} />
        {/key}
    </div>
    {#if view.markers.length > 0}
        <p class="muted" role="status">
            {fill(texts.confirmed, {
                confirmed: confirmedCount,
                participants: view.markers.length,
            })}{#if allConfirmed}
                · <strong>{texts.allConfirmed}</strong>{/if}
        </p>
        <ol aria-label={texts.gm.markersLabel}>
            {#each view.markers as marker, index (marker.playerId)}
                <li>
                    <!-- Plain text interpolation: Svelte escapes nicknames. -->
                    <span class="nickname">{index + 1}. {marker.nickname}</span>
                    <span class="muted">
                        {#if marker.points !== null && marker.spot}
                            {fill(texts.pointsEarned, { points: formatNumber(marker.points) })}
                        {:else if marker.confirmed}
                            {texts.gm.markerConfirmed}
                        {:else if marker.spot}
                            {texts.gm.markerPlaced}
                        {:else}
                            {texts.gm.noMarker}
                        {/if}
                    </span>
                </li>
            {/each}
        </ol>
    {/if}
</div>
{#if confirmingSkip}
    <ConfirmDialog
        title={fill(texts.gm.skipConfirm.title, { number: view.questionNumber })}
        message={lastQuestion ? texts.gm.skipConfirm.lastMessage : texts.gm.skipConfirm.message}
        confirmLabel={texts.gm.skipConfirm.confirm}
        cancelLabel={texts.gm.skipConfirm.cancel}
        confirmDisabled={!interactive || sending}
        onconfirm={() => skip(view.questionNumber)}
        oncancel={() => (skipping = null)}
    />
{/if}

<style>
    .pinpoint {
        display: flex;
        flex-direction: column;
        gap: var(--space-s);
        --pin-size: 1.75rem;
    }

    h3,
    p {
        margin: 0;
    }

    .heading {
        display: flex;
        justify-content: space-between;
        align-items: center;
        gap: var(--space-m);
    }

    .progress {
        font-weight: 700;
    }

    .countdown {
        color: var(--color-accent);
        font-size: 1.75rem;
    }

    .time-up,
    strong {
        color: var(--color-accent);
        font-weight: 700;
    }

    h3 {
        font-size: 1.25rem;
        overflow-wrap: anywhere;
    }

    .hidden-label {
        color: var(--color-text-muted);
        font-size: 0.875rem;
        font-style: italic;
    }

    .muted {
        color: var(--color-text-muted);
    }

    .image {
        height: 45vh;
        min-height: 14rem;
    }

    ol {
        display: flex;
        flex-direction: column;
        gap: var(--space-s);
        margin: 0;
        padding: 0;
        list-style: none;
    }

    li {
        display: flex;
        justify-content: space-between;
        align-items: center;
        gap: var(--space-m);
        padding: var(--space-s) var(--space-m);
        border-radius: var(--radius);
        background: var(--color-surface);
    }

    .nickname {
        min-width: 0;
        font-weight: 700;
        overflow-wrap: anywhere;
    }

    .actions {
        display: flex;
        flex-wrap: wrap;
        gap: var(--space-s);
    }

    button {
        min-height: var(--touch-target-min);
        padding: 0 var(--space-l);
        border: 2px solid var(--color-accent);
        border-radius: var(--radius);
        background: var(--color-accent);
        color: var(--color-bg);
        font: inherit;
        font-size: 1.125rem;
        font-weight: 700;
        cursor: pointer;
        touch-action: manipulation;
    }

    button.secondary {
        background: transparent;
        color: var(--color-accent);
    }

    button:disabled {
        opacity: 0.4;
        cursor: default;
    }
</style>
