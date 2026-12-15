// Synthesizes the sounds of the play the TV screen plays by default (US-E20-04): a few notes with harmonics and an
// exponential envelope, written as 16-bit PCM mono WAV at 22,050 Hz. CC0, see client/src/assets/sounds/LICENSES.md.
// Usage, from the root of the repository: node scripts/sounds/generate.mjs
import { writeFileSync } from 'node:fs';

const rate = 22_050;
const output = new URL('../../client/src/assets/sounds/', import.meta.url);

/** A silent track of `seconds`, to mix notes into. */
const track = (seconds) => new Float64Array(Math.round(seconds * rate));

/**
 * Adds a note to `samples`: `frequency` (or a sweep from it to `to`) from `start` for `duration` seconds, with the
 * relative amplitudes of its `harmonics`, fading out by `decay` per second, with a 5 ms attack against clicks.
 */
function note(samples, { frequency, to = frequency, start = 0, duration, harmonics = [1], decay = 6, volume = 1 }) {
    const first = Math.round(start * rate);
    const count = Math.min(Math.round(duration * rate), samples.length - first);
    let phase = 0;
    for (let i = 0; i < count; i++) {
        const t = i / rate;
        phase += (2 * Math.PI * (frequency + ((to - frequency) * t) / duration)) / rate;
        const fade = Math.min(1, t / 0.005, (duration - t) / 0.005);
        const envelope = volume * Math.exp(-decay * t) * fade;
        let value = 0;
        harmonics.forEach((amplitude, h) => (value += amplitude * Math.sin(phase * (h + 1))));
        samples[first + i] += envelope * value;
    }
}

/** Writes `samples`, peaking at `peak`, as `name`. */
function write(name, samples, peak = 0.8) {
    const max = samples.reduce((m, v) => Math.max(m, Math.abs(v)), 0) || 1;
    const data = Buffer.alloc(samples.length * 2);
    samples.forEach((v, i) => data.writeInt16LE(Math.round((v / max) * peak * 32_767), i * 2));
    const header = Buffer.alloc(44);
    header.write('RIFF', 0);
    header.writeUInt32LE(36 + data.length, 4);
    header.write('WAVEfmt ', 8);
    header.writeUInt32LE(16, 16);
    header.writeUInt16LE(1, 20); // PCM
    header.writeUInt16LE(1, 22); // mono
    header.writeUInt32LE(rate, 24);
    header.writeUInt32LE(rate * 2, 28);
    header.writeUInt16LE(2, 32);
    header.writeUInt16LE(16, 34);
    header.write('data', 36);
    header.writeUInt32LE(data.length, 40);
    writeFileSync(new URL(name, output), Buffer.concat([header, data]));
}

const bell = [1, 0.5, 0.25, 0.12];
const reed = [1, 0.7, 0.5, 0.35, 0.25, 0.15];

// One second, tick then tock, silent at both ends: it loops without a seam.
const tick = track(1);
note(tick, { frequency: 1_800, duration: 0.04, harmonics: [1, 0.3], decay: 90 });
note(tick, { frequency: 1_250, start: 0.5, duration: 0.04, harmonics: [1, 0.3], decay: 90 });
write('tick.wav', tick, 0.6);

// Three beeps, one a second, the last one higher: the countdown ends with the question.
const finalCountdown = track(3);
note(finalCountdown, { frequency: 880, duration: 0.18, harmonics: bell, decay: 4 });
note(finalCountdown, { frequency: 880, start: 1, duration: 0.18, harmonics: bell, decay: 4 });
note(finalCountdown, { frequency: 1_175, start: 2, duration: 0.5, harmonics: bell, decay: 4 });
write('final-countdown.wav', finalCountdown);

// A low, rough horn: time is up.
const timeUp = track(0.9);
note(timeUp, { frequency: 147, duration: 0.85, harmonics: reed, decay: 2 });
note(timeUp, { frequency: 151, duration: 0.85, harmonics: reed, decay: 2, volume: 0.6 });
write('time-up.wav', timeUp);

// Two bright rising notes: everybody answered.
const allAnswered = track(0.8);
note(allAnswered, { frequency: 1_047, duration: 0.3, harmonics: bell, decay: 7 });
note(allAnswered, { frequency: 1_568, start: 0.12, duration: 0.65, harmonics: bell, decay: 5 });
write('all-answered.wav', allAnswered);

// A quick climbing arpeggio: someone has the hand.
const buzz = track(0.5);
[784, 1_047, 1_319, 1_568].forEach((frequency, i) =>
    note(buzz, { frequency, start: i * 0.05, duration: 0.3 - i * 0.03, harmonics: [1, 0.6, 0.3], decay: 9 }),
);
write('buzz.wav', buzz);

// A major chord broken upwards: right answer.
const correct = track(1);
[523, 659, 784, 1_047].forEach((frequency, i) =>
    note(correct, { frequency, start: i * 0.08, duration: 0.9 - i * 0.08, harmonics: bell, decay: 4 }),
);
write('correct.wav', correct);

// Two falling notes, low and nasal: wrong answer.
const wrong = track(0.9);
note(wrong, { frequency: 330, duration: 0.3, harmonics: reed, decay: 3 });
note(wrong, { frequency: 262, to: 247, start: 0.3, duration: 0.6, harmonics: reed, decay: 3 });
write('wrong.wav', wrong);

// A bubble that pops upwards: someone joined.
const playerJoined = track(0.2);
note(playerJoined, { frequency: 420, to: 950, duration: 0.15, harmonics: [1, 0.2], decay: 18 });
write('player-joined.wav', playerJoined);
