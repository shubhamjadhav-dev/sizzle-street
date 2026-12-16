// Renders every sprite in sprites.mjs to unity/Assets/Resources/Art/<name>.png (app icons go to unity/Assets/Icons).
// Uses an installed Edge or Chrome to draw the SVGs, so there is nothing to `npm install`.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { sprites } from './sprites.mjs';

const browser = [process.env.BROWSER_PATH, 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe', 'C:/Program Files/Google/Chrome/Application/chrome.exe', '/usr/bin/google-chrome', '/usr/bin/chromium']
  .find((p) => p && existsSync(p));
if (!browser) throw new Error('No Edge or Chrome found. Set BROWSER_PATH to the browser program.');

const assets = join(dirname(fileURLToPath(import.meta.url)), '../unity/Assets');
const folderOf = (name) => join(assets, name.startsWith('icon_') ? 'Icons' : 'Resources/Art');
for (const name of Object.keys(sprites)) mkdirSync(folderOf(name), { recursive: true });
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
  console.log(`Wrote ${found.size} images to ${assets}`);
} finally {
  rmSync(tmp, { recursive: true, force: true, maxRetries: 5, retryDelay: 300 });
}
