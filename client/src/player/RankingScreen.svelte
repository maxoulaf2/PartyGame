<script lang="ts">
    import Glitter from '../shared/components/Glitter.svelte';
    import type { PlayerStanding, RoundInfo } from '../shared/contracts';
    import { roundText } from '../shared/i18n/fill';
    import { fr } from '../shared/i18n/fr';
    import ScoreLines from './ScoreLines.svelte';
    import StandingBadge from './StandingBadge.svelte';

    interface Props {
        /** The round that just finished. */
        round: RoundInfo;
        /** The rank of the player, or of their team, computed by the server. */
        standing: PlayerStanding;
        score: number;
        /** The team of the player and its points, or null when everyone plays alone. */
        team: { readonly name: string; readonly score: number } | null;
    }

    let { round, standing, score, team }: Props = $props();
</script>

<main>
    <Glitter />
    <h1 class="gold-title">{roundText(fr.game.roundEnded, round)}</h1>
    <StandingBadge {standing} />
    <ScoreLines {score} {team} />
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

    .status {
        font-size: 19px;
        font-weight: 700;
        line-height: 1.3;
        text-wrap: pretty;
    }
</style>
