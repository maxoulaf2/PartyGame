import { describe, expect, it } from 'vitest';
import popSource from './pop.css?raw';
import themeSource from './theme.css?raw';

/** The custom properties of the `:root` rules of the sources, a later one overriding an earlier one. */
function tokens(...sources: string[]): Map<string, string> {
    const map = new Map<string, string>();
    for (const source of sources) {
        const css = source.replace(/\/\*[\s\S]*?\*\//g, '');
        for (const [, body] of css.matchAll(/:root\s*\{([^}]*)\}/g)) {
            for (const [, name, value] of (body ?? '').matchAll(/--([\w-]+)\s*:\s*([^;]+);/g)) {
                map.set(name ?? '', (value ?? '').trim());
            }
        }
    }
    return map;
}

/** The `#rrggbb` color a token resolves to, through its `var()` references. */
function color(theme: Map<string, string>, name: string): string {
    const value = theme.get(name);
    if (value === undefined) {
        throw new Error(`--${name} is not defined`);
    }
    const reference = /^var\(--([\w-]+)\)$/.exec(value);
    if (reference) {
        return color(theme, reference[1] ?? '');
    }
    if (/^#[0-9a-f]{3}$/i.test(value)) {
        return value.replace(/[0-9a-f]/gi, '$&$&');
    }
    if (!/^#[0-9a-f]{6}$/i.test(value)) {
        throw new Error(`--${name} is ${value}, not a #rgb or #rrggbb color`);
    }
    return value;
}

/** The relative luminance of WCAG 2. */
function luminance(hex: string): number {
    const [r = 0, g = 0, b = 0] = [1, 3, 5].map((i) => {
        const channel = parseInt(hex.slice(i, i + 2), 16) / 255;
        return channel <= 0.03928 ? channel / 12.92 : ((channel + 0.055) / 1.055) ** 2.4;
    });
    return 0.2126 * r + 0.7152 * g + 0.0722 * b;
}

function contrast(a: string, b: string): number {
    const [light, dark] = [luminance(a), luminance(b)].sort((x, y) => y - x);
    return ((light ?? 0) + 0.05) / ((dark ?? 0) + 0.05);
}

/** A text token, the background token it is read on, and where, for the message of a failure. */
type Pair = [text: string, background: string, where: string];

const plain = tokens(themeSource);
const pop = tokens(themeSource, popSource);

// Every couple the components use. A new one goes here: outlined texts (text-stroke in ink) are
// read against their outline and stay out.
const tv: Pair[] = [
    ['color-text', 'color-bg', 'questions and answers on the ground'],
    ['color-text-muted', 'color-bg', 'progress, hints, players yet to answer'],
    ['color-accent', 'color-ink', 'round titles, countdowns, answers on their ink pill'],
    ['color-ink', 'color-accent', 'banners, who has the hand, correct answers, first rank'],
    ['color-on-surface', 'color-surface', 'cream stickers'],
    [
        'color-on-surface-muted',
        'color-surface',
        'authors, counts, rank moves, disconnected players',
    ],
    ['color-surface', 'color-ink', 'progress and answered count'],
    ['color-bg', 'color-surface', 'ranks off the podium'],
    ['color-ink', 'color-sand', 'ranks off the podium of the ranking'],
    ['color-ink', 'color-blue', 'second rank, lobby stickers'],
    ['color-ink', 'color-pink', 'third rank, lobby stickers'],
    ['color-ink', 'color-green', 'lobby stickers'],
    ['color-ink', 'color-orange', 'lobby stickers'],
    ['color-ink', 'color-lilac', 'lobby stickers'],
    ['color-ink', 'color-rose', 'lobby stickers'],
    ['color-ink', 'choice-a-color', 'quiz choice A'],
    ['color-ink', 'choice-b-color', 'quiz choice B'],
    ['color-ink', 'choice-c-color', 'quiz choice C'],
    ['color-ink', 'choice-d-color', 'quiz choice D'],
    ['color-ink', 'color-violet-light', 'wrong choices of a reveal'],
    ['color-correct-text', 'color-surface', 'mark of the correct choice'],
    ['color-ink', 'color-white', 'nicknames under a choice'],
    ['color-text', 'color-night', 'nicknames without an answer'],
];

const player: Pair[] = [
    ['color-text', 'color-bg', 'texts on the ground'],
    ['color-text-muted', 'color-bg', 'progress, labels, score'],
    ['color-accent', 'color-bg', 'countdown, points, correct verdict'],
    ['color-accent', 'color-ink', 'waiting screen title'],
    ['color-ink', 'color-accent', 'buttons, buzzer'],
    ['color-on-surface', 'color-surface', 'cards'],
    ['color-on-surface-muted', 'color-surface', 'labels, secondary buttons, closed buzzer'],
    ['color-surface', 'color-ink', 'score'],
    ['color-ink', 'color-white', 'inputs'],
    ['color-ink', 'color-green', 'correct verdict, recorded answer, won buzzer'],
    ['color-ink', 'color-pink', 'wrong verdict, problems'],
    ['color-ink', 'choice-a-color', 'quiz choice A'],
    ['color-ink', 'choice-b-color', 'quiz choice B'],
    ['color-ink', 'choice-c-color', 'quiz choice C'],
    ['color-ink', 'choice-d-color', 'quiz choice D'],
];

// The game master console and the diagnostic page.
const consolePairs: Pair[] = [
    ['color-text', 'color-bg', 'texts'],
    ['color-text-muted', 'color-bg', 'hints, labels'],
    ['color-accent', 'color-bg', 'titles, problems, buttons'],
    ['color-text', 'color-surface', 'cards'],
    ['color-text-muted', 'color-surface', 'hints in cards'],
    ['color-accent', 'color-surface', 'buttons in cards'],
    ['color-bg', 'color-accent', 'main buttons, banners'],
    ['choice-a-color', 'color-bg', 'diagnostic problem verdict'],
    ['choice-d-color', 'color-bg', 'diagnostic good verdict'],
];

describe.each([
    { page: 'TV screen', theme: pop, pairs: tv, minimum: 7 },
    { page: 'player page', theme: pop, pairs: player, minimum: 4.5 },
    { page: 'game master console', theme: plain, pairs: consolePairs, minimum: 4.5 },
])('the theme of the $page', ({ theme, pairs, minimum }) => {
    it.each(pairs)(`reads --%s on --%s at ${minimum}:1 at least (%s)`, (text, background) => {
        expect(contrast(color(theme, text), color(theme, background))).toBeGreaterThanOrEqual(
            minimum,
        );
    });
});
