<script lang="ts">
    interface Props {
        /** Sized for a TV screen, in pixels of its mockups (`--u`), else for a phone. */
        tv?: boolean;
    }

    let { tv = false }: Props = $props();

    /** A number in [0, 1) spread evenly over the flakes: the same snow at every load. */
    const spread = (index: number, step: number) => (index * step) % 1;

    // The larger a flake, the closer: faster and brighter.
    const flakes = $derived(
        Array.from({ length: tv ? 40 : 24 }, (_, index) => {
            const depth = spread(index, 0.7548);
            const duration = 24 - depth * 12;
            return {
                left: spread(index, 0.618) * 100,
                rest: spread(index, 0.5698) * 100,
                size: 3 + depth * 5,
                opacity: 0.25 + depth * 0.45,
                drift: (spread(index, 0.382) - 0.5) * 12,
                duration,
                delay: -spread(index, 0.8191) * duration,
            };
        }),
    );
</script>

<!-- The night and its snow, behind every screen: it goes on from one to the next. -->
<div class="backdrop" aria-hidden="true">
    {#each flakes as flake, index (index)}
        <span
            style:left="{flake.left}%"
            style:--size={tv ? `calc(${flake.size} * var(--u))` : `${flake.size}px`}
            style:--rest="{flake.rest}vh"
            style:--drift="{flake.drift}vw"
            style:opacity={flake.opacity}
            style:animation-duration="{flake.duration}s"
            style:animation-delay="{flake.delay}s"
        ></span>
    {/each}
</div>

<style>
    .backdrop {
        position: fixed;
        inset: 0;
        z-index: -1;
        overflow: hidden;
        background:
            radial-gradient(ellipse 90% 45% at 50% 108%, rgb(201 154 69 / 14%), transparent),
            radial-gradient(ellipse 80% 60% at 50% -10%, #1d2862, transparent), var(--color-bg);
        pointer-events: none;
    }

    /* Still where the reader wants no motion: a starry night. */
    span {
        position: absolute;
        top: 0;
        width: var(--size);
        height: var(--size);
        /* Soft edges, as a flake out of focus. */
        background: radial-gradient(closest-side, var(--color-white) 35%, transparent);
        transform: translateY(var(--rest));
    }

    /* Transforms only, left to the compositor: smooth even on a Raspberry Pi. */
    @media (prefers-reduced-motion: no-preference) {
        span {
            animation: snowfall 20s linear infinite;
        }
    }

    /* Half the snow on the Pi of the kiosk. */
    :global(:root.kiosk) span:nth-child(even) {
        display: none;
    }

    @keyframes snowfall {
        from {
            transform: translate(0, -5vh);
        }
        50% {
            transform: translate(var(--drift), 50vh);
        }
        to {
            transform: translate(0, 105vh);
        }
    }
</style>
