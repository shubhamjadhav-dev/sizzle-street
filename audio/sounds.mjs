// Original Sizzle Street sounds and music, made with maths. Run `node audio/build.mjs` to turn them into WAV files.
// Every sound is a list of samples between -1 and 1; build.mjs sets the final loudness.
export const RATE = 44100;
const TAU = Math.PI * 2;

// The same "random" numbers every time, so building again gives identical files.
const randomFrom = (seed) => () => { seed = (seed + 0x6d2b79f5) | 0; let t = Math.imul(seed ^ (seed >>> 15), 1 | seed); t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t; return ((t ^ (t >>> 14)) >>> 0) / 4294967296; };
const silence = (seconds) => new Float64Array(Math.round(seconds * RATE));
const note = (name) => { const m = /^([A-G])(#?)(\d)$/.exec(name); return 440 * 2 ** (({ C: 0, D: 2, E: 4, F: 5, G: 7, A: 9, B: 11 }[m[1]] + (m[2] ? 1 : 0) + (m[3] - 4) * 12 - 9) / 12); };

/** Adds a sound to a track. With wrap, whatever runs past the end continues at the start (for loops). */
function add(track, at, seconds, volume, wave, { wrap = false, attack = 0.004, release = 0.01 } = {}) {
  const start = Math.round(at * RATE), count = Math.round(seconds * RATE);
  for (let i = 0; i < count; i++) {
    const t = i / RATE, p = start + i;
    if (!wrap && p >= track.length) break;
    track[p % track.length] += volume * Math.min(1, t / attack, (seconds - t) / release) * wave(t);
  }
}
// Instruments: each returns a function of time.
const partials = (f, list) => (t) => list.reduce((s, [ratio, vol, fade]) => s + vol * Math.exp(-t * fade) * Math.sin(TAU * f * ratio * t), 0);
const marimba = (f) => partials(f, [[1, 1, 6], [3.93, 0.28, 18], [9.2, 0.08, 40]]);
const bell = (f) => partials(f, [[1, 0.7, 4], [2.01, 0.35, 6], [2.76, 0.28, 8], [5.4, 0.15, 14]]);
const bass = (f) => partials(f, [[1, 1, 4], [2, 0.35, 7], [3, 0.1, 10]]);
const slide = (from, to, seconds, fade = 0) => (t) => { const k = Math.min(1, t / seconds); return Math.exp(-t * fade) * Math.sin(TAU * (from * t + ((to - from) * k * t) / 2)); };
/** Noise between two pitches: low cuts rumble, high cuts hiss. */
function noise(seconds, low, high, seed) {
  const random = randomFrom(seed), out = silence(seconds), a = 1 - Math.exp((-TAU * high) / RATE), b = 1 - Math.exp((-TAU * low) / RATE);
  let x = 0, y = 0;
  for (let i = 0; i < out.length; i++) { x += a * (random() * 2 - 1 - x); y += b * (x - y); out[i] = x - y; }
  return out;
}
const play = (samples) => (t) => samples[Math.min(samples.length - 1, Math.round(t * RATE))];
const make = (seconds, build) => { const track = silence(seconds); build(track); return track; };

const sizzle = () => {
  const length = 3, fade = 0.4, raw = noise(length + fade, 2200, 9000, 11), out = silence(length), random = randomFrom(12);
  for (let i = 0; i < raw.length; i++) raw[i] *= 0.75 + 0.25 * Math.sin((TAU * 2 * i) / (RATE * 3)) ;
  for (let k = 0; k < 60; k++) { const at = Math.floor(random() * (raw.length - 900)), v = 0.15 + random() * 0.35; for (let i = 0; i < 800; i++) raw[at + i] += v * Math.exp(-i / 90) * (random() * 2 - 1); }
  // Blend the extra tail into the beginning, so the loop has no audible seam.
  for (let i = 0; i < out.length; i++) { const k = Math.min(1, i / (fade * RATE)); out[i] = k < 1 ? raw[i] * Math.sqrt(k) + raw[out.length + i] * Math.sqrt(1 - k) : raw[i]; }
  return out;
};

function music() {
  const beat = 60 / 108, chords = ['C', 'Am', 'F', 'G', 'C', 'Am', 'Dm', 'G', 'F', 'G', 'Em', 'Am', 'F', 'G', 'C', 'C'];
  const tones = { C: ['C3', 'E4', 'G4', 'C5'], Am: ['A2', 'E4', 'A4', 'C5'], F: ['F2', 'F4', 'A4', 'C5'], G: ['G2', 'D4', 'G4', 'B4'], Dm: ['D3', 'F4', 'A4', 'D5'], Em: ['E3', 'E4', 'G4', 'B4'] };
  // One bar each: [beat, note, loudness]
  const tune = [
    [[0, 'E5', 1], [0.75, 'G5', 0.8], [1.5, 'E5', 0.8], [2.5, 'D5', 0.8], [3, 'C5', 0.9]], [[0, 'C5', 1], [1, 'E5', 0.8], [1.5, 'A5', 0.9], [3, 'G5', 0.8]],
    [[0, 'A5', 1], [0.75, 'G5', 0.7], [1.5, 'F5', 0.9], [2.5, 'C5', 0.7], [3, 'F5', 0.8]], [[0, 'G5', 1], [1.5, 'D5', 0.8], [2, 'E5', 0.7], [3, 'D5', 0.8]],
    [[0, 'E5', 1], [0.75, 'G5', 0.8], [1.5, 'C6', 0.9], [3, 'G5', 0.8]], [[0, 'A5', 1], [1, 'G5', 0.7], [1.5, 'E5', 0.9], [3, 'C5', 0.8]],
    [[0, 'D5', 1], [0.75, 'F5', 0.8], [1.5, 'A5', 0.9], [2.5, 'F5', 0.7], [3, 'D5', 0.8]], [[0, 'B4', 1], [1, 'D5', 0.8], [2, 'G5', 0.9]],
    [[0, 'A5', 1], [1.5, 'C6', 0.8], [2.5, 'A5', 0.7], [3, 'F5', 0.8]], [[0, 'B5', 1], [1.5, 'G5', 0.8], [3, 'D5', 0.8]],
    [[0, 'G5', 1], [0.75, 'B5', 0.8], [1.5, 'G5', 0.8], [3, 'E5', 0.8]], [[0, 'C6', 1], [1, 'A5', 0.8], [2, 'E5', 0.9]],
    [[0, 'F5', 1], [0.5, 'G5', 0.7], [1, 'A5', 0.8], [2.5, 'C5', 0.8], [3, 'F5', 0.8]], [[0, 'G5', 1], [1, 'F5', 0.8], [2, 'D5', 0.8], [3, 'B4', 0.8]],
    [[0, 'C5', 1], [0.75, 'E5', 0.8], [1.5, 'G5', 0.8], [2.5, 'E5', 0.7], [3, 'G5', 0.8]], [[0, 'C6', 1], [2, 'G4', 0.6]],
  ];
  const shaker = noise(0.09, 5000, 12000, 21);
  return make(chords.length * 4 * beat, (track) => chords.forEach((chord, bar) => {
    const at = (b) => (bar * 4 + b) * beat, [low, ...high] = tones[chord], loop = { wrap: true };
    for (const b of [0, 1.5, 2, 3.5]) add(track, at(b), 0.7, b === 0 ? 0.42 : 0.28, bass(note(low)), loop);
    for (const b of [1, 3]) high.forEach((n, i) => add(track, at(b) + i * 0.012, 0.5, 0.11, marimba(note(n)), loop));
    for (let b = 0; b < 4; b += 0.5) add(track, at(b), 0.085, b % 1 ? 0.3 : 0.14, play(shaker), loop);
    for (const [b, n, v] of tune[bar]) add(track, at(b), 0.9, 0.34 * v, marimba(note(n)), loop);
  }));
}

/** name: [samples, loudest peak from 0 to 1] */
export const sounds = {
  tap: [make(0.09, (s) => add(s, 0, 0.08, 1, slide(620, 420, 0.08, 45))), 0.45],
  place: [make(0.16, (s) => { add(s, 0, 0.14, 1, slide(230, 110, 0.1, 22)); add(s, 0, 0.05, 0.5, play(noise(0.06, 800, 5000, 3))); }), 0.6],
  take: [make(0.12, (s) => add(s, 0, 0.1, 1, slide(340, 980, 0.09, 14))), 0.5],
  sizzle: [sizzle(), 0.5],
  ready: [make(0.9, (s) => { add(s, 0, 0.85, 1, bell(note('E6'))); add(s, 0.11, 0.75, 0.7, bell(note('E6'))); }), 0.6],
  burnt: [make(0.8, (s) => { const n = noise(0.8, 600, 6000, 5); add(s, 0, 0.78, 1, (t) => Math.exp(-t * 4) * play(n)(t) * 2.2); add(s, 0, 0.5, 0.5, slide(190, 90, 0.45, 4)); }), 0.6],
  arrive: [make(0.5, (s) => { add(s, 0, 0.35, 1, marimba(note('G4'))); add(s, 0.12, 0.36, 1, marimba(note('D5'))); }), 0.5],
  leave: [make(0.75, (s) => { add(s, 0, 0.3, 1, slide(note('A4'), note('F4'), 0.28, 2)); add(s, 0.3, 0.42, 1, slide(note('F4'), note('C4'), 0.4, 3)); }), 0.5],
  coins: [make(0.85, (s) => ['G5', 'C6', 'E6', 'G6'].forEach((n, i) => add(s, i * 0.06, 0.6, 0.8, bell(note(n))))), 0.6],
  wrong: [make(0.42, (s) => [[0, 'D#3'], [0.18, 'C3']].forEach(([at, n]) => add(s, at, 0.2, 1, partials(note(n), [[1, 1, 3], [2, 0.5, 3], [3, 0.35, 3], [5, 0.18, 4]])))), 0.6],
  buy: [make(0.95, (s) => { add(s, 0, 0.07, 1.4, play(noise(0.08, 1500, 8000, 7))); add(s, 0.09, 0.07, 1.1, play(noise(0.08, 1500, 8000, 8))); ['C6', 'G6'].forEach((n, i) => add(s, 0.17 + i * 0.08, 0.65, 0.8, bell(note(n)))); }), 0.6],
  tick: [make(0.07, (s) => add(s, 0, 0.06, 1, slide(1500, 1100, 0.05, 80))), 0.4],
  win: [make(1.9, (s) => { ['C5', 'E5', 'G5', 'C6'].forEach((n, i) => add(s, i * 0.13, 0.7, 0.8, marimba(note(n)))); ['C5', 'E5', 'G5', 'C6', 'E6'].forEach((n) => add(s, 0.58, 1.3, 0.45, bell(note(n)))); }), 0.7],
  lose: [make(1.35, (s) => ['G4', 'F4', 'D4', 'C4'].forEach((n, i) => add(s, i * 0.22, 0.65, 0.9, marimba(note(n))))), 0.6],
  music: [music(), 0.7],
};
