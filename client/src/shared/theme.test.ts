import { describe, expect, it } from 'vitest';
import galaSource from './gala.css?raw';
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
const gala = tokens(themeSource, galaSource);

const teams: Pair[] = [
    ['color-ink', 'team-1-color', 'team 1'],
    ['color-ink', 'team-2-color', 'team 2'],
    ['color-ink', 'team-3-color', 'team 3'],
    ['color-ink', 'team-4-color', 'team 4'],
    ['color-ink', 'team-5-color', 'team 5'],
    ['color-ink', 'team-6-color', 'team 6'],
];

// Every couple the components use. A new one goes here. A gold gradient reads at its worst at one of
// its ends: the deep one under ink, and as the letters of a title.
const tv: Pair[] = [
    ...teams,
    ['color-text', 'color-bg', 'questions and answers on the ground'],
    ['color-text-muted', 'color-bg', 'progress, hints, players yet to answer'],
    ['color-gold-deep', 'color-bg', 'gold titles'],
    ['color-accent', 'color-night', 'round titles, countdowns, answers on their pill'],
    ['color-ink', 'color-gold-deep', 'banners, who has the hand, correct answers, first rank'],
    ['color-on-surface', 'color-surface', 'cards'],
    ['color-on-surface-muted', 'color-surface', 'authors, rank moves, disconnected players'],
    ['color-text', 'color-night', 'progress, answered count, wrong choices of a reveal'],
    ['color-text-muted', 'color-night', 'answers of a top yet to be found'],
    ['color-accent', 'color-surface', 'ranks off the podium'],
    ['color-ink', 'color-champagne', 'ranks off the podium, answers found, names of the lobby'],
    ['color-ink', 'color-silver', 'second rank, names of the lobby'],
    ['color-ink', 'color-bronze', 'third rank, names of the lobby'],
    ['color-ink', 'color-rose', 'names of the lobby'],
    ['color-ink', 'choice-a-color', 'quiz choice A'],
    ['color-ink', 'choice-b-color', 'quiz choice B'],
    ['color-ink', 'choice-c-color', 'quiz choice C'],
    ['color-ink', 'choice-d-color', 'quiz choice D'],
    ['color-ink', 'color-white', 'nicknames under a choice'],
];

const player: Pair[] = [
    ...teams,
    ['color-text', 'color-bg', 'texts on the ground'],
    ['color-text-muted', 'color-bg', 'progress, labels, score'],
    ['color-accent', 'color-bg', 'countdown, points, correct verdict'],
    ['color-gold-deep', 'color-bg', 'gold titles'],
    ['color-ink', 'color-gold-deep', 'buttons, buzzer, medal'],
    ['color-on-surface', 'color-surface', 'cards'],
    ['color-on-surface-muted', 'color-surface', 'labels, secondary buttons, closed buzzer'],
    ['color-accent', 'color-surface', 'nickname'],
    ['color-text', 'color-night', 'score, heading of the nickname'],
    ['color-ink', 'color-white', 'inputs'],
    ['color-ink', 'color-green', 'recorded answer, won buzzer'],
    ['color-ink', 'color-pink', 'problems'],
    ['color-text', 'color-correct-flood', 'correct verdict'],
    ['color-gold-deep', 'color-correct-flood', 'points of a correct verdict'],
    ['color-text', 'color-wrong-flood', 'wrong verdict'],
    ['color-ink', 'choice-a-color', 'quiz choice A'],
    ['color-ink', 'choice-b-color', 'quiz choice B'],
    ['color-ink', 'choice-c-color', 'quiz choice C'],
    ['color-ink', 'choice-d-color', 'quiz choice D'],
];

// The game master console and the diagnostic page.
const consolePairs: Pair[] = [
    ...teams,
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
    { page: 'TV screen', theme: gala, pairs: tv, minimum: 7 },
    { page: 'player page', theme: gala, pairs: player, minimum: 4.5 },
    { page: 'game master console', theme: plain, pairs: consolePairs, minimum: 4.5 },
])('the theme of the $page', ({ theme, pairs, minimum }) => {
    it.each(pairs)(`reads --%s on --%s at ${minimum}:1 at least (%s)`, (text, background) => {
        expect(contrast(color(theme, text), color(theme, background))).toBeGreaterThanOrEqual(
            minimum,
        );
    });
});
