// Renders every sprite in sprites.mjs to unity/Assets/Resources/Art/<name>.png (app icons go to unity/Assets/Icons).
// A painted picture in art/painted (made by import.mjs) takes the place of the drawn one with the same name.
// Uses an installed Edge or Chrome to draw the SVGs, so there is nothing to `npm install`.
import { execFileSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, mkdtempSync, readdirSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { findBrowser } from './browser.mjs';
import { sprites as drawn } from './sprites.mjs';

const browser = findBrowser();

const here = dirname(fileURLToPath(import.meta.url));
const assets = join(here, '../unity/Assets'), paintedFolder = join(here, 'painted');
const painted = existsSync(paintedFolder) ? readdirSync(paintedFolder).filter((f) => f.endsWith('.png')).map((f) => f.slice(0, -4)) : [];
const unknown = painted.filter((name) => !drawn[name]);
if (unknown.length) throw new Error('The game has no picture called: ' + unknown.join(', '));
const sprites = Object.fromEntries(Object.entries(drawn).filter(([name]) => !painted.includes(name)));
const folderOf = (name) => join(assets, name.startsWith('icon_') ? 'Icons' : 'Resources/Art');
for (const name of Object.keys(drawn)) mkdirSync(folderOf(name), { recursive: true });
const tmp = mkdtempSync(join(tmpdir(), 'sizzle-art-'));
try {
  const data = Object.entries(sprites).map(([name, s]) => [name, s.w, s.h, 'data:image/svg+xml;base64,' + Buffer.from(s.svg).toString('base64')]);
  const page = join(tmp, 'page.html');
  writeFileSync(page, `<!doctype html><meta charset="utf-8"><body><script>
    for (const [name, w, h, src] of ${JSON.stringify(data)}) {
      const img = new Image();
      const pre = document.body.appendChild(document.createElement('pre'));
      img.onerror = () => { pre.textContent = '@@' + name + '|ERROR@@'; };
      img.onload = () => { const c = document.createElement('canvas'); c.width = w; c.height = h; c.getContext('2d').drawImage(img, 0, 0); pre.textContent = '@@' + name + '|' + c.toDataURL('image/png') + '@@'; };
      img.src = src;
    }</script>`);
  const dom = execFileSync(browser, ['--headless=new', '--disable-gpu', '--no-first-run', `--user-data-dir=${join(tmp, 'profile')}`, '--virtual-time-budget=30000', '--dump-dom', pathToFileURL(page).href], { maxBuffer: 1 << 29, stdio: ['ignore', 'pipe', 'ignore'] }).toString();
  const found = new Map([...dom.matchAll(/@@([\w-]+)\|(ERROR|data:image\/png;base64,([A-Za-z0-9+/=]+))@@/g)].map((m) => [m[1], m[3]]));
  const bad = Object.keys(sprites).filter((n) => !found.get(n));
  if (bad.length) throw new Error('Could not draw: ' + bad.join(', '));
  for (const [name, b64] of found) writeFileSync(join(folderOf(name), `${name}.png`), Buffer.from(b64, 'base64'));
  for (const name of painted) copyFileSync(join(paintedFolder, `${name}.png`), join(folderOf(name), `${name}.png`));
  console.log(`Wrote ${found.size} drawn and ${painted.length} painted images to ${assets}`);
} finally {
  rmSync(tmp, { recursive: true, force: true, maxRetries: 5, retryDelay: 300 });
}
