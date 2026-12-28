<script lang="ts">
    import Glitter from '../shared/components/Glitter.svelte';
    import type { PlayerStanding, RoundInfo } from '../shared/contracts';
    import { countText } from '../shared/i18n/countText';
    import { roundText } from '../shared/i18n/fill';
    import { fr } from '../shared/i18n/fr';
    import StandingBadge from './StandingBadge.svelte';

    interface Props {
        /** The round that just finished. */
        round: RoundInfo;
        /** The rank of the player, computed by the server. */
        standing: PlayerStanding;
        score: number;
    }

    let { round, standing, score }: Props = $props();
</script>

<main>
    <Glitter />
    <h1 class="gold-title">{roundText(fr.game.roundEnded, round)}</h1>
    <StandingBadge {standing} />
    <p class="score">{countText(fr.game.points, score)}</p>
    <p class="status">{fr.player.betweenRounds}</p>
</main>

<style>
    main {
        position: relative;
        isolation: isolate;
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        gap: 28px;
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
        font-size: min(34px, 10vw);
        line-height: 1.1;
    }

    .score {
        padding: 10px 20px;
        border-radius: 999px;
        background: var(--color-night);
        color: var(--color-text);
        font-size: 22px;
        font-weight: 800;
    }

    .status {
        font-size: 19px;
        font-weight: 700;
        line-height: 1.3;
        text-wrap: pretty;
    }
</style>
