// Writes every sound in sounds.mjs to unity/Assets/Resources/Sounds/<name>.wav (16-bit mono). Nothing to `npm install`.
import { mkdirSync, writeFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';
import { RATE, sounds } from './sounds.mjs';

const out = join(dirname(fileURLToPath(import.meta.url)), '../unity/Assets/Resources/Sounds');
mkdirSync(out, { recursive: true });
for (const [name, [samples, peak]] of Object.entries(sounds)) {
  const loudest = samples.reduce((m, v) => Math.max(m, Math.abs(v)), 0);
  if (!(loudest > 0) || !Number.isFinite(loudest)) throw new Error(`${name} is silent or broken`);
  const data = Buffer.alloc(44 + samples.length * 2);
  data.write('RIFF', 0); data.writeUInt32LE(36 + samples.length * 2, 4); data.write('WAVEfmt ', 8);
  data.writeUInt32LE(16, 16); data.writeUInt16LE(1, 20); data.writeUInt16LE(1, 22); data.writeUInt32LE(RATE, 24);
  data.writeUInt32LE(RATE * 2, 28); data.writeUInt16LE(2, 32); data.writeUInt16LE(16, 34);
  data.write('data', 36); data.writeUInt32LE(samples.length * 2, 40);
  samples.forEach((v, i) => data.writeInt16LE(Math.round((v / loudest) * peak * 32767), 44 + i * 2));
  writeFileSync(join(out, `${name}.wav`), data);
}
console.log(`Wrote ${Object.keys(sounds).length} sounds to ${out}`);
