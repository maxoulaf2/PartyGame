<script lang="ts">
    import { fr } from '../i18n/fr';

    interface Props {
        /** Side by side on the TV screen, else stacked as on a phone. */
        tv?: boolean;
    }

    let { tv = false }: Props = $props();
</script>

<!-- One word in gold letters, read as the name of the game. -->
<h1 class="gold-title" class:tv aria-label={fr.app.name}>
    <span aria-hidden="true">{fr.app.logo.first}</span><span class="second" aria-hidden="true"
        >{fr.app.logo.second}</span
    >
</h1>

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
