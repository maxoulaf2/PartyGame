<script lang="ts">
    interface Props {
        name: string;
        /** The color of the team, from 0, always shown with its name. */
        color: number;
    }

    let { name, color }: Props = $props();
</script>

<!-- Plain text interpolation: Svelte escapes it, so a name is never read as HTML. -->
<span style:background="var(--team-{color + 1}-color)">{name}</span>

<style>
    span {
        display: inline-block;
        min-width: 0;
        max-width: 100%;
        padding: 0.05em 0.5em;
        border-radius: 0.4em;
        color: var(--color-ink);
        font-weight: 800;
        overflow-wrap: anywhere;
    }
</style>
