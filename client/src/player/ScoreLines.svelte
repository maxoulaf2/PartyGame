<script lang="ts">
    import { countText } from '../shared/i18n/countText';
    import { fill } from '../shared/i18n/fill';
    import { fr } from '../shared/i18n/fr';

    interface Props {
        /** The points of the player. */
        score: number;
        /** The team of the player and its points, shown first, or null when everyone plays alone. */
        team: { readonly name: string; readonly score: number } | null;
    }

    let { score, team }: Props = $props();
</script>

{#if team}
    <p class="score">
        {fill(fr.player.teamScore, {
            team: team.name,
            points: countText(fr.game.points, team.score),
        })}
    </p>
    <p class="own">
        {fill(fr.player.ownScore, { points: countText(fr.game.points, score) })}
    </p>
{:else}
    <p class="score">{countText(fr.game.points, score)}</p>
{/if}

<style>
    p {
        margin: 0;
        font-weight: 800;
        overflow-wrap: anywhere;
    }

    .score {
        padding: 10px 20px;
        border-radius: 999px;
        background: var(--color-night);
        color: var(--color-text);
        font-size: 22px;
    }

    .own {
        font-size: 19px;
    }
</style>
