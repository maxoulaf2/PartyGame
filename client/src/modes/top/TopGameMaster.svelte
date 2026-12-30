<script lang="ts">
    import ConfirmDialog from '../../shared/components/ConfirmDialog.svelte';
    import IllustrationControl from '../../shared/components/IllustrationControl.svelte';
    import type {
        TopAskQuestion,
        TopGameMasterView,
        TopJudge,
        TopNextQuestion,
        TopRevealAnswers,
        TopShowImage,
        TopSkipQuestion,
    } from '../../shared/contracts';
    import { fill } from '../../shared/i18n/fill';
    import { fr } from '../../shared/i18n/fr';
    import { queueText } from '../../shared/i18n/queueText';
    import { formatNumber } from '../../shared/i18n/numberText';
    import type { GameMasterViewProps } from '../../shared/modeViews';

    type Intent =
        | TopAskQuestion
        | TopJudge
        | TopRevealAnswers
        | TopNextQuestion
        | TopSkipQuestion
        | TopShowImage;

    let { view, round, interactive, send }: GameMasterViewProps<TopGameMasterView, Intent> =
        $props();

    let sending = $state(false);

    // The question the game master asked to skip, until they confirm or cancel. The dialog goes away
    // by itself once the question is revealed or another console moved on.
    let skipping = $state<number | null>(null);
    const confirmingSkip = $derived(skipping === view.questionNumber && view.phase !== 'Revealed');

    const lastQuestion = $derived(view.questionNumber === view.questionCount);
    const judging = $derived(view.phase === 'Answering');

    async function act(intent: Intent) {
        if (!interactive || sending) {
            return;
        }
        sending = true;
        // Each intent names its question, and a judgment the opening it judges: sent again, or by
        // a second console, it changes nothing.
        await send(intent);
        sending = false;
    }

    function step(type: Exclude<Intent['type'], 'top.judge' | 'top.showImage'>) {
        void act({ type, roundId: round.roundId, questionNumber: view.questionNumber });
    }

    async function skip() {
        await act({
            type: 'top.skipQuestion',
            roundId: round.roundId,
            questionNumber: view.questionNumber,
        });
        skipping = null;
    }

    // Names the image rather than a direction: sent twice, it skips none.
    function showImage(imageNumber: number, fullScreen: boolean) {
        void act({
            type: 'top.showImage',
            roundId: round.roundId,
            questionNumber: view.questionNumber,
            imageNumber,
            fullScreen,
        });
    }

    function judge(rank: number | null) {
        void act({
            type: 'top.judge',
            roundId: round.roundId,
            questionNumber: view.questionNumber,
            opening: view.opening,
            rank,
        });
    }
</script>

<div class="top">
    <p class="progress">
        {fill(fr.modes.top.question, { number: view.questionNumber, count: view.questionCount })}
    </p>
    <h3>{view.text}</h3>
    <IllustrationControl
        illustration={view.illustration}
        disabled={!interactive || sending}
        onshow={showImage}
    />
    {#if judging && view.winner !== null}
        <p class="winner" role="status">{fill(fr.modes.top.hasHand, { nickname: view.winner })}</p>
        {#if view.queue.length > 0}
            <p class="waiting">{queueText(view.queue)}</p>
        {/if}
        <p class="hint">{fr.modes.top.gm.pickAnswer}</p>
    {:else if view.phase === 'Open'}
        <p class="waiting" role="status">{fr.modes.top.gm.waitingBuzz}</p>
    {/if}
    <!-- The whole ranking from the start; while a player has the hand, each hidden answer is the
         button that reveals it. -->
    <ol class="ranking">
        {#each view.answers as answer (answer.rank)}
            <li>
                <button
                    type="button"
                    class="answer"
                    class:revealed={answer.revealed}
                    disabled={!judging || answer.revealed || !interactive || sending}
                    onclick={() => judge(answer.rank)}
                >
                    <span class="rank">{answer.rank}</span>
                    <span class="text">{answer.text}</span>
                    <span class="points">
                        {fill(fr.modes.top.points, { points: formatNumber(answer.points) })}
                    </span>
                    {#if answer.revealed}
                        <span class="state">
                            {answer.foundBy !== null
                                ? fill(fr.modes.top.gm.foundBy, { nickname: answer.foundBy })
                                : fr.modes.top.gm.revealedRest}
                        </span>
                    {/if}
                </button>
            </li>
        {/each}
    </ol>
    <div class="actions">
        {#if view.phase === 'Ready'}
            <button
                type="button"
                disabled={!interactive || sending}
                onclick={() => step('top.askQuestion')}
            >
                {fr.modes.top.gm.askQuestion}
            </button>
        {:else if view.phase === 'Revealed'}
            <button
                type="button"
                disabled={!interactive || sending}
                onclick={() => step('top.nextQuestion')}
            >
                {lastQuestion ? fr.modes.top.gm.endRound : fr.modes.top.gm.nextQuestion}
            </button>
        {:else}
            {#if judging}
                <button
                    type="button"
                    class="wrong"
                    disabled={!interactive || sending}
                    onclick={() => judge(null)}
                >
                    {fr.modes.top.gm.notInList}
                </button>
            {/if}
            <button
                type="button"
                class="secondary"
                disabled={!interactive || sending}
                onclick={() => step('top.revealAnswers')}
            >
                {fr.modes.top.gm.revealRest}
            </button>
        {/if}
        {#if view.phase !== 'Revealed'}
            <button
                type="button"
                class="secondary"
                disabled={!interactive || sending}
                onclick={() => (skipping = view.questionNumber)}
            >
                {fr.modes.top.gm.skipQuestion}
            </button>
        {/if}
    </div>
</div>
{#if confirmingSkip}
    <ConfirmDialog
        title={fill(fr.modes.top.gm.skipConfirm.title, { number: view.questionNumber })}
        message={lastQuestion
            ? fr.modes.top.gm.skipConfirm.lastMessage
            : fr.modes.top.gm.skipConfirm.message}
        confirmLabel={fr.modes.top.gm.skipConfirm.confirm}
        cancelLabel={fr.modes.top.gm.skipConfirm.cancel}
        confirmDisabled={!interactive || sending}
        onconfirm={skip}
        oncancel={() => (skipping = null)}
    />
{/if}

<style>
    .top {
        display: flex;
        flex-direction: column;
        gap: var(--space-s);
    }

    h3,
    p,
    ol {
        margin: 0;
    }

    .progress {
        font-weight: 700;
    }

    h3 {
        font-size: 1.25rem;
        overflow-wrap: anywhere;
    }

    .winner {
        font-size: 1.5rem;
        font-weight: 800;
        overflow-wrap: anywhere;
    }

    .waiting,
    .hint {
        color: var(--color-text-muted);
    }

    .ranking {
        display: flex;
        flex-direction: column;
        gap: var(--space-s);
        padding: 0;
        list-style: none;
    }

    .answer {
        display: flex;
        flex-wrap: wrap;
        align-items: center;
        gap: var(--space-s);
        width: 100%;
        min-height: var(--touch-target-min);
        padding: var(--space-s) var(--space-m);
        border: 2px solid var(--color-accent);
        border-radius: var(--radius);
        background: transparent;
        color: var(--color-text);
        font: inherit;
        text-align: left;
        cursor: pointer;
        touch-action: manipulation;
    }

    .answer:disabled {
        cursor: default;
    }

    /* Hidden answers stay plain to read out; revealed ones are dashed and say why, never told
       apart by their color alone. */
    .answer.revealed {
        border-style: dashed;
        color: var(--color-text-muted);
    }

    .rank {
        min-width: 1.5em;
        font-weight: 800;
    }

    .text {
        flex: 1 1 auto;
        font-weight: 700;
        overflow-wrap: anywhere;
    }

    .points,
    .state {
        font-size: 0.875rem;
    }

    .state {
        width: 100%;
        font-style: italic;
    }

    .actions {
        display: flex;
        flex-wrap: wrap;
        gap: var(--space-s);
        margin-top: var(--space-s);
    }

    .actions button {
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

    /* Told apart by their text, and by their look rather than by a color alone. */
    .actions button.wrong {
        border-style: dashed;
        background: transparent;
        color: var(--color-text);
    }

    .actions button.secondary {
        background: transparent;
        color: var(--color-accent);
    }

    .actions button:disabled {
        opacity: 0.4;
        cursor: default;
    }
</style>
