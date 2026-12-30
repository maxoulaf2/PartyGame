<script lang="ts">
    import type { SlideView } from '../shared/contracts';
    import { fill } from '../shared/i18n/fill';
    import { fr } from '../shared/i18n/fr';

    interface Props {
        /** What the TV screen shows full screen, for the game master to time the joke. */
        slide: SlideView;
        title: string;
        texts: {
            /** Where the slide stands, with `{number}` and `{count}`. */
            readonly position: string;
            /** The next step, on the last slide. */
            readonly finish: string;
            readonly skip: string;
            readonly hint: string;
        };
        /** Whether the page is synchronized with the server: everything is disabled otherwise. */
        interactive: boolean;
        /** Moves on from a slide, or skips the rest: safe to repeat. */
        next: (slideNumber: number, skipRest: boolean) => Promise<unknown>;
    }

    let { slide, title, texts, interactive, next }: Props = $props();

    let sending = $state(false);

    // Answered once the server handled it: the next step is in the snapshot by then.
    async function advance(skipRest: boolean) {
        if (!interactive || sending) {
            return;
        }
        sending = true;
        await next(slide.number, skipRest);
        sending = false;
    }
</script>

<p class="progress">{fill(texts.position, { number: slide.number, count: slide.count })}</p>
<h2>{title}</h2>
{#if slide.videoUrl !== null}
    <!-- Silent and still until the game master plays it: the TV plays it with its sound. -->
    <video
        class="thumbnail"
        src={slide.videoUrl}
        muted
        controls
        playsinline
        preload="metadata"
        aria-label={fr.gm.slide.video}
    ></video>
{:else if slide.imageUrl !== null}
    <img class="thumbnail" src={slide.imageUrl} alt={fr.gm.slide.image} />
{/if}
{#if slide.text !== null}
    <p class="slide-text">{slide.text}</p>
{/if}
<button
    type="button"
    disabled={!interactive || sending}
    aria-describedby="slide-hint"
    onclick={() => advance(false)}
>
    {slide.number === slide.count ? texts.finish : fr.gm.slide.next}
</button>
{#if slide.number < slide.count}
    <button
        type="button"
        class="secondary"
        disabled={!interactive || sending}
        onclick={() => advance(true)}
    >
        {texts.skip}
    </button>
{/if}
<p id="slide-hint" class="hint">{texts.hint}</p>

<style>
    h2,
    p {
        margin: 0;
    }

    h2 {
        color: var(--color-accent);
        overflow-wrap: anywhere;
    }

    .progress {
        font-weight: 700;
    }

    .hint {
        color: var(--color-text-muted);
    }

    .thumbnail {
        width: 100%;
        max-height: 40vh;
        border-radius: var(--radius);
        background: #000;
        object-fit: contain;
    }

    .slide-text {
        overflow-wrap: anywhere;
        white-space: pre-line;
    }

    button {
        min-height: var(--touch-target-min);
        padding: 0 var(--space-l);
        border: none;
        border-radius: var(--radius);
        background: var(--color-accent);
        color: var(--color-bg);
        font: inherit;
        font-size: 1.125rem;
        font-weight: 700;
        cursor: pointer;
        touch-action: manipulation;
    }

    button.secondary {
        border: 2px solid var(--color-accent);
        background: transparent;
        color: var(--color-accent);
    }

    button:disabled {
        opacity: 0.4;
        cursor: default;
    }
</style>
