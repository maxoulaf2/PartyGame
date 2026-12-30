<script lang="ts">
    import type { PinpointArea, PinpointSpot } from '../../shared/contracts';
    import { fr } from '../../shared/i18n/fr';
    import PinpointImage from './PinpointImage.svelte';
    import { pinch, spotAt, wholeImage, type Point } from './zoom';

    // The image of a phone: one finger puts the marker, under a magnifying glass, two fingers zoom.
    interface Props {
        src: string;
        marker: PinpointSpot | null;
        target: PinpointArea | null;
        /** Whether a finger may put the marker: two still zoom otherwise. */
        enabled: boolean;
        /** Whether the marker is not confirmed. */
        tentative: boolean;
        onplace: (spot: PinpointSpot) => void;
    }

    let { src, marker, target, enabled, tentative, onplace }: Props = $props();

    const loupeSize = 132;
    const loupeScale = 2.5;

    let surface: HTMLElement | undefined = $state();
    let box: HTMLElement | undefined = $state();
    let zoom = $state.raw(wholeImage);

    // Where each finger on the surface is.
    const fingers: Record<number, Point> = {};
    // Set while one finger moves the marker. Two fingers give the marker back to where it was.
    let held = $state.raw<{ spot: PinpointSpot; loupe: Loupe } | null>(null);
    // A finger left over from a zoom moves nothing until every finger is lifted.
    let zooming = false;

    interface Loupe {
        readonly left: number;
        readonly top: number;
        readonly width: number;
        readonly height: number;
    }

    const shown = $derived(enabled && held ? held.spot : marker);

    function hold(finger: Point) {
        if (!surface || !box) {
            return;
        }
        const frame = surface.getBoundingClientRect();
        const image = box.getBoundingClientRect();
        // Over the finger, or beside it near the top edge, where it would be cut.
        const above = finger.y - frame.top - loupeSize - 40;
        const side = finger.x - frame.left > frame.width / 2 ? -1 : 1;
        const center = finger.x - frame.left + (above < 0 ? side * (loupeSize / 2 + 50) : 0);
        held = {
            spot: spotAt(finger, image),
            loupe: {
                left: Math.min(frame.width - loupeSize, Math.max(0, center - loupeSize / 2)),
                top: Math.max(0, above),
                width: image.width * loupeScale,
                height: image.height * loupeScale,
            },
        };
    }

    function ondown(event: PointerEvent) {
        if (event.pointerType === 'mouse' && event.button !== 0) {
            return;
        }
        event.preventDefault();
        surface?.setPointerCapture(event.pointerId);
        fingers[event.pointerId] = { x: event.clientX, y: event.clientY };
        if (Object.keys(fingers).length > 1) {
            zooming = true;
            held = null;
        } else if (enabled) {
            hold(fingers[event.pointerId]!);
        }
    }

    function onmove(event: PointerEvent) {
        if (!(event.pointerId in fingers)) {
            return;
        }
        const before = Object.values(fingers);
        fingers[event.pointerId] = { x: event.clientX, y: event.clientY };
        const after = Object.values(fingers);
        if (!zooming) {
            if (enabled && held) {
                hold(after[0]!);
            }
            return;
        }
        const [a, b] = before;
        const [c, d] = after;
        if (!a || !b || !c || !d || !surface || !box) {
            return;
        }
        const frame = surface.getBoundingClientRect();
        const middle = { x: (a.x + b.x) / 2, y: (a.y + b.y) / 2 };
        zoom = pinch(
            zoom,
            {
                factor:
                    Math.hypot(c.x - d.x, c.y - d.y) /
                    Math.max(1, Math.hypot(a.x - b.x, a.y - b.y)),
                focus: {
                    x: middle.x - frame.left - frame.width / 2,
                    y: middle.y - frame.top - frame.height / 2,
                },
                pan: { x: (c.x + d.x) / 2 - middle.x, y: (c.y + d.y) / 2 - middle.y },
            },
            frame,
            { width: box.offsetWidth, height: box.offsetHeight },
        );
    }

    function onlift(event: PointerEvent) {
        if (!(event.pointerId in fingers)) {
            return;
        }
        delete fingers[event.pointerId];
        const placed = held;
        held = null;
        // Canceled by the system, such as a call: the marker goes back to where it was.
        if (placed && enabled && event.type === 'pointerup') {
            onplace(placed.spot);
        }
        zooming = zooming && Object.keys(fingers).length > 0;
    }
</script>

<!-- Turned sideways, the phone gives another frame: the image is whole again. -->
<svelte:window onresize={() => (zoom = wholeImage)} />

<div class="wrapper">
    <div
        class="surface"
        role="application"
        aria-label={fr.modes.pinpoint.player.surfaceLabel}
        bind:this={surface}
        onpointerdown={ondown}
        onpointermove={onmove}
        onpointerup={onlift}
        onpointercancel={onlift}
    >
        <PinpointImage
            {src}
            {zoom}
            {target}
            markers={shown
                ? [{ id: 'own', spot: shown, label: '', highlighted: true, tentative }]
                : []}
            bind:box
        />
        {#if enabled && held}
            {@const { spot, loupe } = held}
            <div
                class="loupe"
                aria-hidden="true"
                style:left="{loupe.left}px"
                style:top="{loupe.top}px"
                style:width="{loupeSize}px"
                style:height="{loupeSize}px"
            >
                <img
                    {src}
                    alt=""
                    style:width="{loupe.width}px"
                    style:height="{loupe.height}px"
                    style:left="{loupeSize / 2 - (spot.x / 100) * loupe.width}px"
                    style:top="{loupeSize / 2 - (spot.y / 100) * loupe.height}px"
                />
                <svg viewBox="-12 -12 24 24"><path d="M0-6v4M0 2v4M-6 0h4M2 0h4" /></svg>
            </div>
        {/if}
    </div>
    {#if zoom.scale > 1}
        <button type="button" onclick={() => (zoom = wholeImage)}>
            {fr.modes.pinpoint.player.wholeImage}
        </button>
    {/if}
</div>

<style>
    .wrapper {
        position: relative;
        width: 100%;
        height: 100%;
    }

    /* Every gesture is ours: the browser neither scrolls, zooms nor selects. */
    .surface {
        position: relative;
        width: 100%;
        height: 100%;
        overflow: hidden;
        touch-action: none;
        user-select: none;
        -webkit-user-select: none;
        -webkit-touch-callout: none;
    }

    .loupe {
        position: absolute;
        z-index: 2;
        overflow: hidden;
        border: 3px solid var(--color-white);
        border-radius: 50%;
        background: var(--color-bg);
        box-shadow: 0 4px 16px rgb(0 0 0 / 60%);
        pointer-events: none;
    }

    .loupe img {
        position: absolute;
        max-width: none;
    }

    .loupe svg {
        position: absolute;
        inset: 0;
        fill: none;
        stroke: var(--color-white);
        stroke-width: 0.8;
        filter: drop-shadow(0 0 1px #000) drop-shadow(0 0 1px #000);
    }

    button {
        position: absolute;
        top: var(--space-s);
        right: var(--space-s);
        min-height: var(--touch-target-min);
        padding: 0 var(--space-m);
        border: var(--card-line) solid var(--color-line);
        border-radius: var(--radius);
        background: var(--color-surface);
        color: var(--color-on-surface);
        font: inherit;
        font-weight: 700;
        touch-action: manipulation;
    }
</style>
