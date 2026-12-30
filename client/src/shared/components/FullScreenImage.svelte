<script lang="ts">
    import type { Snippet } from 'svelte';

    interface Props {
        src: string;
        alt: string;
        onerror: () => void;
        /** What the room must still know while the image hides the question, if anything. */
        children?: Snippet | undefined;
    }

    let { src, alt, onerror, children }: Props = $props();
</script>

<!-- Over the view of the question, which stays as it was underneath. -->
<div class="full-screen">
    <img {src} {alt} {onerror} />
    {#if children}
        <p>{@render children()}</p>
    {/if}
</div>

<style>
    /* The whole TV screen, black bars around an image of another shape, as the slides: nothing of it
       is cropped. */
    .full-screen {
        position: fixed;
        inset: 0;
        background: #000;
    }

    img {
        width: 100%;
        height: 100%;
        object-fit: contain;
    }

    /* Within the 5% margin TVs may crop, on a band dark enough for 7:1. */
    p {
        position: absolute;
        right: 5vw;
        bottom: 5vh;
        max-width: 90vw;
        margin: 0;
        padding: 0.2em 0.6em;
        border-radius: var(--radius);
        background: rgb(0 0 0 / 85%);
        color: #fff;
        font-size: 3.5rem;
        font-weight: 800;
        line-height: 1.2;
        overflow-wrap: anywhere;
    }
</style>
