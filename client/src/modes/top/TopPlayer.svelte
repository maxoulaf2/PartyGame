<script lang="ts">
    import BuzzerButton from '../../shared/components/BuzzerButton.svelte';
    import Countdown from '../../shared/components/Countdown.svelte';
    import type { BuzzerState } from '../../shared/buzzer.svelte';
    import type { BuzzerButtonState, TopBuzz, TopPlayerView } from '../../shared/contracts';
    import { fill } from '../../shared/i18n/fill';
    import { fr } from '../../shared/i18n/fr';
    import { queueRankText } from '../../shared/i18n/queueText';
    import type { PlayerViewProps } from '../../shared/modeViews';

    // A buzzer only: the question and its ranking are read on the TV screen, the answer given out
    // loud.
    let {
        view,
        round,
        inTeam,
        clock,
        interactive,
        send,
        pending,
    }: PlayerViewProps<TopPlayerView, TopBuzz> = $props();

    const states: Readonly<Record<BuzzerButtonState, BuzzerState>> = {
        Closed: 'closed',
        Open: 'open',
        Buzzed: 'sent',
        Won: 'won',
        Lost: 'lost',
        Queued: 'queued',
        Blocked: 'blocked',
    };

    // The server sends when the penalty ends, not whether it is over: no snapshot comes when it
    // ends. Read again at that time, a little after, so that the buzz never arrives before it.
    const margin = 50;
    let now = $state(0);
    $effect(() => {
        const until = view.blockedUntil;
        const current = clock.serverNow();
        now = current;
        if (until === null || until + margin <= current) {
            return;
        }
        const timer = setTimeout(() => (now = clock.serverNow()), until + margin - current);
        return () => clearTimeout(timer);
    });
    const blockedUntil = $derived(
        view.blockedUntil !== null && now < view.blockedUntil + margin ? view.blockedUntil : null,
    );

    // A buzz sent and not acknowledged yet shows as sent, even after a reload: the snapshot wins
    // once it tells otherwise.
    const buttonState = $derived.by((): BuzzerState => {
        if (view.buzzer !== 'Open') {
            return states[view.buzzer];
        }
        if (blockedUntil !== null) {
            return 'blocked';
        }
        const buzzed = pending.some(
            (intent) =>
                intent.questionNumber === view.questionNumber && intent.opening === view.opening,
        );
        return buzzed ? 'sent' : 'open';
    });

    function buzz(pressedAt: number) {
        send({
            type: 'top.buzz',
            roundId: round.roundId,
            questionNumber: view.questionNumber,
            opening: view.opening,
            pressedAt: Math.round(pressedAt),
        });
    }
</script>

<main>
    <p class="progress">
        {fill(fr.modes.top.question, { number: view.questionNumber, count: view.questionCount })}
    </p>
    <BuzzerButton
        state={buttonState}
        opening={`${view.questionNumber}:${view.opening}`}
        {clock}
        {interactive}
        onbuzz={buzz}
        labels={inTeam ? fr.modes.top.teamBuzzer : fr.modes.top.buzzer}
    />
    <p class="status" role="status">
        {#if buttonState === 'blocked' && blockedUntil !== null}
            <Countdown closeAt={blockedUntil} {clock} label={fr.modes.top.player.blockedLeft} />
        {:else if view.buzzer === 'Queued' && view.winner !== null && view.queueRank !== null}
            {queueRankText(view.queueRank, view.winner)}
        {:else if view.buzzer === 'Lost' && view.winner !== null}
            {fill(fr.modes.top.hasHand, { nickname: view.winner })}
        {/if}
    </p>
</main>

<style>
    main {
        display: flex;
        flex-direction: column;
        gap: var(--space-m);
        min-height: 100vh;
        min-height: 100dvh;
        padding: var(--space-l) var(--space-m);
    }

    p {
        margin: 0;
        text-align: center;
    }

    .progress {
        color: var(--color-text-muted);
        font-weight: 700;
    }

    .status {
        min-height: 1.5em;
        font-size: 1.5rem;
        font-weight: 800;
        overflow-wrap: anywhere;
    }
</style>
