<script module lang="ts">
    /** A marker to draw on the image, its tip on the spot. */
    export interface ImageMarker {
        readonly id: string;
        readonly spot: PinpointSpot;
        /** Written in the marker, or empty. */
        readonly label: string;
        /** Drawn over the others, in gold. */
        readonly highlighted?: boolean;
        /** May still move: dashed. */
        readonly tentative?: boolean;
    }
</script>

<script lang="ts">
    import type { PinpointArea, PinpointSpot } from '../../shared/contracts';
    import { fr } from '../../shared/i18n/fr';
    import { wholeImage, type Zoom } from './zoom';

    interface Props {
        src: string;
        target?: PinpointArea | null;
        markers?: readonly ImageMarker[];
        zoom?: Zoom;
        /** The box of the image, zoomed: what its spots are measured in. */
        box?: HTMLElement | undefined;
        /** Told when the image cannot be loaded; without it, the image is asked for again. */
        onfailure?: (() => void) | undefined;
    }

    let {
        src,
        target = null,
        markers = [],
        zoom = wholeImage,
        box = $bindable(),
        onfailure,
    }: Props = $props();

    const retryDelay = 2000;

    // The width divided by the height, known once the image is loaded.
    let ratio = $state<number | null>(null);
    let attempt = $state(0);
    let retry: ReturnType<typeof setTimeout> | undefined;
    $effect(() => () => clearTimeout(retry));

    function loaded(event: Event & { currentTarget: EventTarget & Element }) {
        const image = event.currentTarget as HTMLImageElement;
        ratio = image.naturalWidth / image.naturalHeight;
    }

    function failed() {
        if (onfailure) {
            onfailure();
        } else {
            clearTimeout(retry);
            retry = setTimeout(() => attempt++, retryDelay);
        }
    }
</script>

<!-- As large as its parent allows, whole: everything on it is placed in percent of it. -->
<div class="frame">
    {#if ratio === null}
        <p role="status">{fr.modes.pinpoint.loading}</p>
    {/if}
    <div
        class="box"
        class:loading={ratio === null}
        bind:this={box}
        style:--ratio={ratio ?? 1}
        style:--zoom={zoom.scale}
        style:transform="translate({zoom.x}px, {zoom.y}px) scale({zoom.scale})"
    >
        <!-- Another URL at each attempt: a browser may remember that the first one failed. -->
        <img
            src={attempt === 0 ? src : `${src}?attempt=${attempt}`}
            alt={fr.modes.pinpoint.imageLabel}
            draggable="false"
            onload={loaded}
            onerror={failed}
        />
        {#if target && ratio !== null}
            <!-- Its radius is in percent of the longest side. -->
            <div
                class="target"
                role="img"
                aria-label={fr.modes.pinpoint.targetLabel}
                style:left="{target.x}%"
                style:top="{target.y}%"
            >
                <svg viewBox="-12 -12 24 24" aria-hidden="true">
                    <circle r="8" />
                    <path d="M0-11.5v7M0 4.5v7M-11.5 0h7M4.5 0h7" />
                </svg>
            </div>
            {#if target.radius > 0}
                <div
                    class="tolerance"
                    style:left="{target.x}%"
                    style:top="{target.y}%"
                    style:width="{2 * target.radius * Math.max(1, 1 / ratio)}%"
                ></div>
            {/if}
        {/if}
        {#each markers as { id, spot, label, highlighted, tentative } (id)}
            <div
                class="marker"
                class:highlighted
                class:tentative
                data-marker={id}
                style:left="{spot.x}%"
                style:top="{spot.y}%"
            >
                <svg viewBox="0 0 24 32" aria-hidden="true">
                    <path d="M12 31C5 21 2 17 2 11.5a10 10 0 0 1 20 0C22 17 19 21 12 31z" />
                </svg>
                <span>{label}</span>
            </div>
        {/each}
    </div>
</div>

<style>
    .frame {
        position: relative;
        display: grid;
        place-items: center;
        width: 100%;
        height: 100%;
        container-type: size;
    }

    p {
        position: absolute;
        margin: 0;
        color: var(--color-text-muted);
        text-align: center;
    }

    .box {
        position: relative;
        width: min(100cqw, 100cqh * var(--ratio));
        aspect-ratio: var(--ratio);
    }

    .loading {
        visibility: hidden;
    }

    img {
        display: block;
        width: 100%;
        height: 100%;
        user-select: none;
        -webkit-touch-callout: none;
    }

    .target,
    .tolerance,
    .marker {
        position: absolute;
        pointer-events: none;
    }

    /* The same size on the screen however zoomed the image is. */
    .target {
        width: var(--pin-size, 2rem);
        transform: translate(-50%, -50%) scale(calc(1 / var(--zoom)));
    }

    .target svg {
        display: block;
        overflow: visible;
        fill: none;
        stroke: #d6004b;
        stroke-width: 2.5;
        /* Seen on a light image as on a dark one. */
        filter: drop-shadow(0 0 1px #fff) drop-shadow(0 0 2px #fff);
    }

    .tolerance {
        aspect-ratio: 1;
        border: calc(3px / var(--zoom)) dashed #d6004b;
        border-radius: 50%;
        outline: calc(2px / var(--zoom)) solid #fff;
        transform: translate(-50%, -50%);
    }

    /* The tip of the pin, at the middle of its bottom edge, is what counts. */
    .marker {
        width: var(--pin-size, 2rem);
        color: #14121f;
        font-weight: 800;
        line-height: 1;
        transform: translate(-50%, -100%) scale(calc(1 / var(--zoom)));
        transform-origin: 50% 100%;
    }

    .marker svg {
        display: block;
        overflow: visible;
        fill: #f6ead0;
        stroke: #14121f;
        stroke-width: 1.5;
    }

    .marker.highlighted {
        z-index: 1;
    }

    .marker.highlighted svg {
        fill: var(--color-accent);
        stroke-width: 2.5;
    }

    .marker.tentative svg {
        stroke-dasharray: 3 2;
    }

    .marker span {
        position: absolute;
        top: 36%;
        left: 50%;
        font-size: calc(var(--pin-size, 2rem) * 0.45);
        transform: translate(-50%, -50%);
    }
</style>
