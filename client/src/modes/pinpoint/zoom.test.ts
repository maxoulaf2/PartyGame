import { describe, expect, it } from 'vitest';
import { pinch, spotAt, wholeImage } from './zoom';

const frame = { width: 400, height: 600 };
const image = { width: 400, height: 200 };
const still = { x: 0, y: 0 };

describe('pinch', () => {
    it('keeps what is between the fingers between them', () => {
        // 100 px right of the center, twice as large: the center moves 100 px left.
        const zoom = pinch(
            wholeImage,
            { factor: 2, focus: { x: 100, y: 0 }, pan: still },
            frame,
            image,
        );
        expect(zoom).toEqual({ scale: 2, x: -100, y: 0 });
    });

    it('drags the image up to its edges only', () => {
        const zoomed = { scale: 2, x: 0, y: 0 };
        const move = { factor: 1, focus: still, pan: { x: 150, y: 50 } };
        expect(pinch(zoomed, move, frame, image)).toEqual({ scale: 2, x: 150, y: 0 });
        expect(pinch(pinch(zoomed, move, frame, image), move, frame, image).x).toBe(200);
    });

    it('never shrinks the image below its frame, nor grows it without end', () => {
        const focus = { x: 50, y: 50 };
        expect(
            pinch({ scale: 2, x: 80, y: 0 }, { factor: 0.1, focus, pan: still }, frame, image),
        ).toEqual(wholeImage);
        expect(pinch(wholeImage, { factor: 100, focus, pan: still }, frame, image).scale).toBe(8);
    });
});

describe('spotAt', () => {
    const box = { left: 10, top: 100, width: 200, height: 50 };

    it('tells a point in percent of the image', () => {
        expect(spotAt({ x: 60, y: 125 }, box)).toEqual({ x: 25, y: 50 });
    });

    it('brings a finger out of the image back to its edge', () => {
        expect(spotAt({ x: 0, y: 500 }, box)).toEqual({ x: 0, y: 100 });
    });
});
