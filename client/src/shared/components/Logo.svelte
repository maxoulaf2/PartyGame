<script lang="ts">
    import { gameTitle } from '../connection/gameTitle.svelte';
    import { fr } from '../i18n/fr';

    interface Props {
        /** Side by side on the TV screen, else stacked as on a phone. */
        tv?: boolean;
    }

    let { tv = false }: Props = $props();
</script>

<!-- One word in gold letters, read as the name of the game; the name of global.json as written. -->
{#if gameTitle.isCustom}
    <h1 class="gold-title custom" class:tv>{gameTitle.current}</h1>
{:else}
    <h1 class="gold-title" class:tv aria-label={fr.app.name}>
        <span aria-hidden="true">{fr.app.logo.first}</span><span class="second" aria-hidden="true"
            >{fr.app.logo.second}</span
        >
    </h1>
{/if}

<style>
    h1 {
        align-self: flex-start;
        margin: 0 0 0 0.1em;
        /* Within the screen, even with the text of the phone enlarged. */
        font-size: min(88px, 21vw);
        line-height: 0.95;
    }

    span {
        display: block;
    }

    /* A name of any length: smaller than the two words of the build, and wrapped where it must. */
    .custom {
        font-size: min(56px, 13vw);
        line-height: 1.05;
        overflow-wrap: anywhere;
    }

    .second {
        margin-left: 0.6em;
    }

    .tv {
        font-size: calc(66 * var(--u));
    }

    .tv span {
        display: inline;
        margin: 0;
    }
</style>
