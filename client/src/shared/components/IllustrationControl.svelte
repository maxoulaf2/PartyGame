<script lang="ts">
    import type { QuestionIllustration } from '../contracts';
    import { fill } from '../i18n/fill';
    import { fr } from '../i18n/fr';

    interface Props {
        /** The images of the question in progress, or `null` when the TV screen has none to show. */
        illustration: QuestionIllustration | null;
        disabled: boolean;
        /** Asks the TV screen to show the image of this number, from 1, over the whole screen or not. */
        onshow: (imageNumber: number, fullScreen: boolean) => void;
    }

    let { illustration, disabled, onshow }: Props = $props();
</script>

{#if illustration !== null}
    {@const { number, count, url, nextUrl, shown, fullScreen } = illustration}
    <section aria-label={fr.gm.illustration.label}>
        <div class="thumbnails">
            <img class="current" class:hidden={!shown} src={url} alt={fr.gm.illustration.current} />
            {#if nextUrl !== null}
                <figure>
                    <img src={nextUrl} alt="" />
                    <figcaption>{fr.gm.illustration.next}</figcaption>
                </figure>
            {/if}
        </div>
        {#if count > 1}
            <p class="position" role="status">
                {fill(fr.gm.illustration.position, { number, count })}
            </p>
        {/if}
        {#if !shown}
            <p class="hidden-label">{fr.gm.illustration.hiddenOnDisplay}</p>
        {:else}
            <div class="actions">
                {#if count > 1}
                    <button
                        type="button"
                        disabled={disabled || number === 1}
                        onclick={() => onshow(number - 1, fullScreen)}
                    >
                        {fr.gm.illustration.showPrevious}
                    </button>
                    <button
                        type="button"
                        disabled={disabled || number === count}
                        onclick={() => onshow(number + 1, fullScreen)}
                    >
                        {fr.gm.illustration.showNext}
                    </button>
                {/if}
                <button type="button" {disabled} onclick={() => onshow(number, !fullScreen)}>
                    {fullScreen ? fr.gm.illustration.reduce : fr.gm.illustration.showFullScreen}
                </button>
            </div>
        {/if}
    </section>
{/if}

<style>
    section {
        display: flex;
        flex-direction: column;
        gap: var(--space-s);
    }

    p,
    figure {
        margin: 0;
    }

    .thumbnails {
        display: flex;
        align-items: flex-end;
        gap: var(--space-m);
    }

    /* Heights set from the start, so that nothing moves as an image loads. */
    img {
        display: block;
        max-width: 100%;
        height: 5rem;
        border-radius: var(--radius);
        object-fit: contain;
    }

    img.current {
        height: 8rem;
        min-width: 0;
    }

    /* Not on the TV screen yet, like the text of the question. */
    img.hidden {
        outline: 2px dashed var(--color-text-muted);
        outline-offset: 2px;
    }

    figcaption,
    .hidden-label {
        color: var(--color-text-muted);
        font-size: 0.875rem;
    }

    .hidden-label {
        font-style: italic;
    }

    .position {
        font-weight: 700;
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
        background: transparent;
        color: var(--color-accent);
        font: inherit;
        font-size: 1.125rem;
        font-weight: 700;
        cursor: pointer;
        touch-action: manipulation;
    }

    button:disabled {
        opacity: 0.4;
        cursor: default;
    }
</style>
