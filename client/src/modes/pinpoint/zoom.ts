/** A point or a move on the screen, in CSS pixels. */
export interface Point {
    readonly x: number;
    readonly y: number;
}

export interface Size {
    readonly width: number;
    readonly height: number;
}

/** How the image of the phone is zoomed, and how far its center is from the one of its frame. */
export interface Zoom extends Point {
    readonly scale: number;
}

export const wholeImage: Zoom = { scale: 1, x: 0, y: 0 };

const maxScale = 8;

/**
 * The zoom after two fingers moved apart by `factor` and dragged the image by `pan`: what was
 * between them, at `focus` from the center of the frame, stays between them. The image never
 * leaves an empty band in the frame it could fill.
 */
export function pinch(
    zoom: Zoom,
    { factor, focus, pan }: { factor: number; focus: Point; pan: Point },
    frame: Size,
    image: Size,
): Zoom {
    const scale = clamp(zoom.scale * factor, 1, maxScale);
    const ratio = scale / zoom.scale;
    const roomX = Math.max(0, (image.width * scale - frame.width) / 2);
    const roomY = Math.max(0, (image.height * scale - frame.height) / 2);
    return {
        scale,
        x: clamp(focus.x + pan.x - (focus.x - zoom.x) * ratio, -roomX, roomX),
        y: clamp(focus.y + pan.y - (focus.y - zoom.y) * ratio, -roomY, roomY),
    };
}

/** Where a point of the screen falls on the image, in percent of it, brought back to its edges. */
export function spotAt(point: Point, box: Size & { left: number; top: number }): Point {
    return {
        x: clamp(((point.x - box.left) / box.width) * 100, 0, 100),
        y: clamp(((point.y - box.top) / box.height) * 100, 0, 100),
    };
}

function clamp(value: number, min: number, max: number): number {
    // Never -0, which a snapshot would not tell from 0.
    return Math.min(max, Math.max(min, value)) + 0;
}
