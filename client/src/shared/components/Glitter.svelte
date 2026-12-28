<script lang="ts">
    interface Props {
        /** Placed and sized for a TV screen, in pixels of its mockups (`--u`), else for a phone. */
        tv?: boolean;
    }

    let { tv = false }: Props = $props();

    // Left and top in %, and size: fixed, so that the pieces never move from one screen to the next.
    type Piece = readonly [left: number, top: number, size: number];
    const phone: readonly Piece[] = [
        [7, 6, 18],
        [84, 4, 22],
        [92, 22, 10],
        [4, 38, 10],
        [90, 56, 16],
        [6, 78, 20],
        [80, 90, 14],
        [46, 95, 10],
        [58, 2, 8],
        [20, 14, 6],
        [72, 12, 6],
        [14, 90, 7],
    ];
    const screen: readonly Piece[] = [
        [2, 8, 14],
        [35, 4, 10],
        [96, 10, 18],
        [95, 88, 14],
        [2, 89, 16],
        [41, 94, 9],
        [12, 3, 6],
        [62, 3, 7],
        [82, 5, 6],
        [98, 45, 8],
        [1, 48, 8],
        [70, 95, 7],
        [18, 95, 6],
        [88, 95, 6],
    ];
    const colors = ['var(--color-accent)', 'var(--color-gold-light)', 'var(--color-silver)'];
    const pieces = $derived(tv ? screen : phone);
</script>

<!-- Behind the content of a screen, which sets `position` and `isolation` for it. -->
<div class="glitter" aria-hidden="true">
    {#each pieces as [left, top, size], index (index)}
        <!-- Every third piece is a round sequin, the others are stars. -->
        <span
            class:sequin={index % 3 === 2}
            style:left="{left}%"
            style:top="{top}%"
            style:--size={tv ? `calc(${size} * var(--u))` : `${size}px`}
            style:background={colors[index % colors.length]}
            style:animation-duration="{2.4 + (index % 5) * 0.7}s"
            style:animation-delay="{index * -0.9}s"
        ></span>
    {/each}
</div>

<style>
    .glitter {
        position: absolute;
        inset: 0;
        z-index: -1;
        overflow: hidden;
        pointer-events: none;
    }

    span {
        position: absolute;
        width: var(--size);
        height: var(--size);
        clip-path: polygon(50% 0, 58% 42%, 100% 50%, 58% 58%, 50% 100%, 42% 58%, 0 50%, 42% 42%);
    }

    .sequin {
        width: calc(var(--size) / 2);
        height: calc(var(--size) / 2);
        border-radius: 50%;
        clip-path: none;
    }

    @media (prefers-reduced-motion: no-preference) {
        span {
            animation: twinkle 3s ease-in-out infinite;
        }
    }
</style>
