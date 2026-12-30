<script lang="ts">
    import type { SlideView } from '../shared/contracts';
    import type { GameMasterSession } from '../shared/connection/gameMasterSession.svelte';
    import { fr } from '../shared/i18n/fr';
    import SlideControl from './SlideControl.svelte';

    interface Props {
        /** The slide of the introduction on the TV screen, or null once the lobby shows. */
        slide: SlideView | null;
        session: GameMasterSession;
        /** Whether the page is synchronized with the server: everything is disabled otherwise. */
        interactive: boolean;
    }

    let { slide, session, interactive }: Props = $props();
</script>

{#if slide !== null}
    <section>
        <SlideControl
            {slide}
            title={fr.gm.intro.title}
            texts={fr.gm.intro}
            {interactive}
            next={(slideNumber, skipRest) => session.nextIntroSlide(slideNumber, skipRest)}
        />
    </section>
{:else}
    <!-- The server ignores a second request while the introduction plays. -->
    <button type="button" disabled={!interactive} onclick={() => session.replayIntro()}>
        {fr.gm.intro.replay}
    </button>
{/if}

<style>
    section {
        display: flex;
        flex-direction: column;
        gap: var(--space-s);
        padding: var(--space-m);
        border: 2px solid var(--color-accent);
        border-radius: var(--radius);
    }

    button {
        align-self: flex-start;
        min-height: var(--touch-target-min);
        padding: 0 var(--space-m);
        border: 2px solid var(--color-accent);
        border-radius: var(--radius);
        background: transparent;
        color: var(--color-accent);
        font: inherit;
        font-weight: 700;
        cursor: pointer;
        touch-action: manipulation;
    }

    button:disabled {
        opacity: 0.4;
        cursor: default;
    }
</style>
