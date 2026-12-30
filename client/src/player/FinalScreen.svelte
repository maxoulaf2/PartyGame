<script lang="ts">
    import Glitter from '../shared/components/Glitter.svelte';
    import type { ServerClock } from '../shared/connection/clockSync.svelte';
    import type { PlayerStanding } from '../shared/contracts';
    import { fr } from '../shared/i18n/fr';
    import { isOnPodium, isRevealed, untilNextReveal } from '../shared/podium';
    import ScoreLines from './ScoreLines.svelte';
    import StandingBadge from './StandingBadge.svelte';

    interface Props {
        /**
         * The final rank of the player, or of their team, computed by the server, or null for a phone that joined
         * once the game was finished.
         */
        standing: PlayerStanding | null;
        score: number;
        /** The team of the player and its points, or null when everyone plays alone. */
        team: { readonly name: string; readonly score: number } | null;
        /** When the game finished, on the clock of the server: the TV screen reveals the ranks from then on. */
        finishedAt: number | null;
        clock: Pick<ServerClock, 'serverNow'>;
    }

    let { standing, score, team, finishedAt, clock }: Props = $props();

    // The rank shows once the TV screen reveals it, not to spoil the podium.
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
    const revealed = $derived(standing !== null && isRevealed(standing.rank, finishedAt, now));
</script>

<main>
    <Glitter />
    <h1 class="gold-title">{fr.game.finished}</h1>
    {#if standing && !revealed}
        <p class="message" role="status">{fr.player.revealing}</p>
    {:else if standing}
        <StandingBadge {standing} medal={isOnPodium(standing.rank)} />
        <ScoreLines {score} {team} />
        <p class="message">
            {!isOnPodium(standing.rank)
                ? fr.player.finished
                : team
                  ? fr.player.teamPodium
                  : fr.player.podium}
        </p>
    {:else}
        <p class="message">{fr.player.joinedAfterEnd}</p>
    {/if}
</main>

<style>
    main {
        position: relative;
        isolation: isolate;
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        gap: 26px;
        min-height: 100vh;
        min-height: 100dvh;
        padding: 40px 24px;
        overflow: hidden;
        text-align: center;
    }

    h1,
    p {
        margin: 0;
    }

    h1 {
        font-size: min(40px, 11vw);
        line-height: 1.1;
    }

    .message {
        font-size: 26px;
        font-weight: 800;
        line-height: 1.15;
        text-wrap: pretty;
    }
</style>
