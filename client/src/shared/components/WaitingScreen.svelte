<script lang="ts">
    interface Props {
        title: string;
        message: string;
        /** A second line under the message, if any. */
        detail?: string | null;
    }

    let { title, message, detail = null }: Props = $props();
</script>

<main>
    <h1>{title}</h1>
    <p>{message}</p>
    {#if detail !== null}
        <p>{detail}</p>
    {/if}
</main>

<style>
    main {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        gap: var(--space-m);
        min-height: 100vh;
        min-height: 100dvh;
        padding: var(--space-l);
        text-align: center;
    }

    /* On an ink pill: yellow on the violet ground of the TV screen falls short of 7:1. */
    h1 {
        margin: 0;
        padding: 0.1em 0.5em;
        border-radius: 999px;
        background: var(--color-ink);
        color: var(--color-accent);
        font-size: var(--font-size-title);
    }

    p {
        margin: 0;
        color: var(--color-text-muted);
    }
</style>
