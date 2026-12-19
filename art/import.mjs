// Turns the painted source pictures (art/incoming, not in git) into the game's pictures in art/painted.
// Cuts away the magenta background, splits the customer sheets into faces and gives everything the size the game expects.
// Run this only after adding or changing a source picture, then run `node art/build.mjs`.
import { execFileSync } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { findBrowser } from './browser.mjs';

const here = dirname(fileURLToPath(import.meta.url));
const incoming = process.argv[2] ?? join(here, 'incoming'), painted = process.argv[3] ?? join(here, 'painted');

const jobs = [];
const add = (w, h, names, extra = {}) => names.split(' ').forEach((name) => jobs.push({ kind: 'cut', from: name, to: name, w, h, ...extra }));
add(256, 256, 'bun roll dish_cola dish_fries dish_hotdog dish_smoothie fries_burnt fries_cooked fries_raw patty_burnt patty_cooked patty_raw sausage_burnt sausage_cooked sausage_raw');
add(256, 256, 'fruit_raw', { fill: 0.6 }); // has to fit into the jar of the blender
add(256, 256, 'fruit_cooked');
add(400, 300, 'blender fryer grill');
add(300, 380, 'oven');
add(360, 236, 'crate_bun crate_fries crate_fruit crate_patty crate_roll crate_sausage crate_onion crate_shell crate_chicken crate_pizza', { stretch: true, shadow: 10 });
add(200, 200, 'up_chair up_double up_fresh up_gold up_pan up_smart up_stove up_vip');
add(256, 256, 'dish_onionrings dish_taco onion_raw onion_cooked onion_burnt chicken_raw chicken_cooked chicken_burnt pizza_raw pizza_cooked pizza_burnt shell');
add(260, 220, 'diamonds_large diamonds_medium diamonds_small');
add(128, 128, 'coin diamond clock');
add(160, 160, 'star_on');
const same = (from, to, w, h, extra = {}) => jobs.push({ kind: 'cut', from, to, w, h, ...extra });
same('burger', 'dish_burger', 256, 256);
same('pizza_cooked', 'dish_pizza', 256, 256);
add(376, 552, 'top_grill top_fryer top_oven', { stretch: true, shadow: 14 });
add(480, 170, 'drip_tray', { stretch: true, shadow: 8 });
add(380, 524, 'top_blender', { bottom: true, shadow: 14 });
add(400, 552, 'top_cola', { stretch: true, shadow: 14, level: { slope: 0.16, left: 515 } }); // painted turned to the side
jobs.push({ kind: 'counter', from: 'counter', to: 'counter', w: 2048 });
add(300, 200, 'plate', { stretch: true, shadow: 8 });
add(300, 420, 'prop_board', { shadow: 14 });
add(220, 420, 'prop_towel', { shadow: 14 });
add(300, 300, 'prop_sauces', { shadow: 10 });
jobs.push({ kind: 'background', from: 'cafe', to: 'background', w: 2400, h: 1350 });
jobs.push({ kind: 'sign', from: 'sign', to: 'sign', w: 900, h: 260 });
const faces = ['happy', 'happy_blink', 'neutral', 'neutral_blink', 'angry', 'love'];
jobs.push({ kind: 'people', from: 'customer_sheet', to: 'customer0', w: 420, h: 480, faces: ['happy', 'neutral', 'angry', 'love'], copies: { happy_blink: 'love', neutral_blink: 'neutral' } });
for (let i = 1; i <= 5; i++) jobs.push({ kind: 'people', from: `customer${i}_sheet`, to: `customer${i}`, w: 420, h: 480, faces, trim: 0.08 });

/** Runs inside the browser. */
function draw(job, img) {
  const canvas = (w, h) => Object.assign(document.createElement('canvas'), { width: w, height: h });
  const W = img.width, H = img.height, source = canvas(W, H), g = source.getContext('2d', { willReadFrequently: true });
  g.drawImage(img, 0, 0);
  const result = [];
  const put = (name, c) => result.push([name, c.toDataURL('image/png')]);
  if (job.kind === 'background') { // the room ends where the counter of the game begins, so it is a little flatter than painted
    const c = canvas(job.w, job.h), o = c.getContext('2d'), top = 0.08, edge = 0.654, at = 690;
    o.imageSmoothingQuality = 'high';
    o.drawImage(img, 0, H * top, W, H * (edge - top), 0, 0, job.w, at);
    o.drawImage(img, 0, H * edge, W, H * (0.885 - edge), 0, at, job.w, job.h - at); // without the mark of the painting program
    put(job.to, c);
    return result;
  }

  if (job.kind === 'counter') { // three planks and the edge, and the cupboard doors as far as the mark of the painting program
    const part = (name, from, to, h) => {
      const c = canvas(job.w, h), o = c.getContext('2d');
      o.imageSmoothingQuality = 'high';
      o.drawImage(img, 0, H * from, W, H * (to - from), 0, 0, job.w, h);
      put(name, c);
    };
    part(job.to + '_top', 0.2135, 0.692, 480);
    part(job.to + '_front', 0.693, 0.888, 240);
    return result;
  }
  if (job.level) { // makes the front of a machine straight and cuts off the side we would not see
    const { slope, left } = job.level;
    g.fillStyle = '#f0f';
    g.fillRect(0, 0, W, H);
    g.setTransform(1, slope, 0, 1, 0, -slope * W * 0.57);
    g.drawImage(img, 0, 0);
    g.setTransform(1, 0, 0, 1, 0, 0);
    g.fillRect(0, 0, left, H);
    const strip = g.getImageData(left, 0, 12, H), q = strip.data;
    for (let i = 0; i < q.length; i += 4) if (Math.min(q[i], q[i + 2]) - q[i + 1] < 60) { q[i] = 60; q[i + 1] = 16; q[i + 2] = 16; }
    g.putImageData(strip, left, 0);
  }

  // 1 = background. Magenta has much more red and blue than green; a pale glow around some people is magenta mixed with white.
  const data = g.getImageData(0, 0, W, H), p = data.data, back = new Uint8Array(W * H), todo = [];
  for (let i = 0; i < W * H; i++) {
    const r = p[i * 4], gr = p[i * 4 + 1], b = p[i * 4 + 2], x = i % W, y = (i / W) | 0;
    if ((Math.min(r, b) - gr > 60 && Math.abs(r - b) < 70) || (x > W * 0.89 && y > H * 0.89)) { back[i] = 1; todo.push(i); }
  }
  const around = [1, -1, W, -W];
  while (todo.length) {
    const i = todo.pop();
    for (const d of around) {
      const n = i + d;
      if (n < 0 || n >= W * H || back[n]) continue;
      const r = p[n * 4], gr = p[n * 4 + 1], b = p[n * 4 + 2];
      if (r > 225 && b > 225 && Math.min(r, b) - gr > 8) { back[n] = 1; todo.push(n); }
    }
  }
  // Take two more pixels off the edge and remove the pink shine from the next few.
  let edge = [];
  for (let i = 0; i < W * H; i++) if (back[i]) for (const d of around) if (i + d >= 0 && i + d < W * H && !back[i + d]) edge.push(i + d);
  for (let step = 0; step < 8; step++) {
    const next = [];
    for (const i of edge) {
      if (back[i]) continue;
      back[i] = step < 2 ? 1 : 2;
      for (const d of around) if (i + d >= 0 && i + d < W * H && !back[i + d]) next.push(i + d);
    }
    edge = next;
  }
  for (let i = 0; i < W * H; i++) {
    if (back[i] === 1) p[i * 4 + 3] = 0;
    else if (back[i] === 2 || job.kind === 'people') { // nobody wears pink, so on people it is always the background shining through
      const over = Math.min(p[i * 4], p[i * 4 + 2]) - p[i * 4 + 1] - 10;
      if (over > 0) { p[i * 4] -= over; p[i * 4 + 2] -= over; }
    }
  }
  g.putImageData(data, 0, 0);

  const solid = (x, y) => back[y * W + x] !== 1;
  const box = (x0, x1) => { // the smallest box around everything that is left, ignoring specks
    const cols = new Int32Array(W), rows = new Int32Array(H);
    for (let y = 0; y < H; y++) for (let x = x0; x < x1; x++) if (solid(x, y)) { cols[x]++; rows[y]++; }
    const range = (a) => { let s = 0, e = a.length - 1; while (s < e && a[s] < 4) s++; while (e > s && a[e] < 4) e--; return [s, e]; };
    const [l, r] = range(cols), [t, b] = range(rows);
    return { x: l, y: t, w: r - l + 1, h: b - t + 1 };
  };
  /** Shrinks in halves, which keeps small pictures sharp and calm. */
  const scaled = (b, w, h) => {
    let c = canvas(b.w, b.h);
    c.getContext('2d').drawImage(source, b.x, b.y, b.w, b.h, 0, 0, b.w, b.h);
    while (c.width > w * 2 && c.height > h * 2) { const n = canvas(Math.ceil(c.width / 2), Math.ceil(c.height / 2)); const o = n.getContext('2d'); o.imageSmoothingQuality = 'high'; o.drawImage(c, 0, 0, n.width, n.height); c = n; }
    return c;
  };
  const place = (b, scale, bottom) => {
    const c = canvas(job.w, job.h), w = b.w * scale, h = b.h * scale, o = c.getContext('2d');
    o.imageSmoothingQuality = 'high';
    o.drawImage(scaled(b, w, h), (job.w - w) / 2, bottom ? job.h - h : (job.h - h) / 2, w, h);
    return c;
  };

  if (job.kind === 'cut') {
    const b = box(0, W);
    if (job.shadow) { // lies on the counter
      const s = job.shadow, c = canvas(job.w, job.h), o = c.getContext('2d');
      let w = job.w - 2 * s, h = job.h - 2 * s;
      if (!job.stretch) { const k = Math.min(w / b.w, h / b.h); w = b.w * k; h = b.h * k; }
      o.imageSmoothingQuality = 'high';
      o.shadowColor = 'rgba(42,15,8,.55)';
      o.shadowBlur = s;
      o.shadowOffsetY = s * 0.5;
      o.drawImage(scaled(b, w, h), (job.w - w) / 2, job.bottom ? job.h - h - s * 1.5 : s * 0.5, w, h);
      put(job.to, c);
    } else put(job.to, place(b, (job.fill ?? 0.97) * Math.min(job.w / b.w, job.h / b.h), job.bottom));
  } else if (job.kind === 'people') {
    // People stand next to each other; empty columns separate them.
    const people = [];
    let from = -1;
    for (let x = 0; x < W; x++) {
      let n = 0;
      for (let y = 0; y < H; y++) if (solid(x, y)) n++;
      if (n > 8 && from < 0) from = x;
      else if (n <= 8 && from >= 0) { if (x - from > W * 0.05) people.push(box(from, x)); from = -1; }
    }
    if (people.length !== job.faces.length) throw new Error('found ' + people.length + ' people');
    if (job.trim) for (const b of people) b.h = Math.round(b.h * (1 - job.trim)); // the lowest part fades into the background
    const scale = Math.min(...people.map((b) => Math.min(job.w / b.w, job.h * 0.99 / b.h)));
    const made = people.map((b) => place(b, scale, true));
    job.faces.forEach((face, i) => put(`${job.to}_${face}`, made[i]));
    for (const [face, like] of Object.entries(job.copies ?? {})) put(`${job.to}_${face}`, made[job.faces.indexOf(like)]);
  } else if (job.kind === 'sign') {
    // The painted sign is too short for the name. Eight lamps from the middle are used twice, so nothing gets stretched.
    const b = box(0, W), unit = b.w / 900, pitch = 64.1, from = 161, to = from + 8 * pitch, blend = 20;
    const wide = canvas(Math.round((900 + 8 * pitch) * unit), b.h), o = wide.getContext('2d');
    const part = (x0, x1, at) => o.drawImage(source, b.x + x0 * unit, b.y, (x1 - x0) * unit, b.h, at * unit, 0, (x1 - x0) * unit, b.h);
    part(0, to + blend, 0);
    const second = canvas(wide.width, b.h), q = second.getContext('2d'); // the rest, fading in over the seam
    q.drawImage(source, b.x + (from - blend) * unit, b.y, (900 - from + blend) * unit, b.h, (to - blend) * unit, 0, (900 - from + blend) * unit, b.h);
    q.globalCompositeOperation = 'destination-in';
    const fade = q.createLinearGradient((to - blend) * unit, 0, (to + blend) * unit, 0);
    fade.addColorStop(0, 'transparent');
    fade.addColorStop(1, '#000');
    q.fillStyle = fade;
    q.fillRect(0, 0, second.width, b.h);
    o.drawImage(second, 0, 0);
    const c = canvas(job.w, job.h), t = c.getContext('2d'), scale = Math.min(job.w / wide.width, job.h / wide.height);
    t.imageSmoothingQuality = 'high';
    t.drawImage(wide, (job.w - wide.width * scale) / 2, (job.h - wide.height * scale) / 2, wide.width * scale, wide.height * scale);
    put(job.to, c);
  }
  return result;
}

const browser = findBrowser();
mkdirSync(painted, { recursive: true });
const ready = jobs.filter((job) => existsSync(join(incoming, job.from + '.png')));
const tmp = mkdtempSync(join(tmpdir(), 'sizzle-import-'));
try {
  for (let i = 0; i < ready.length; i += 6) {
    const batch = ready.slice(i, i + 6).map((job) => ({ ...job, src: pathToFileURL(join(incoming, job.from + '.png')).href }));
    const page = join(tmp, 'page.html');
    writeFileSync(page, `<!doctype html><meta charset="utf-8"><body><script>${draw};
      for (const job of ${JSON.stringify(batch)}) {
        const say = (text) => { document.body.appendChild(document.createElement('pre')).textContent = '@@' + text + '@@'; };
        const img = new Image();
        img.onerror = () => say(job.to + '|ERROR could not open');
        img.onload = () => { try { for (const [name, url] of draw(job, img)) say(name + '|' + url); } catch (e) { say(job.to + '|ERROR ' + e.message); } };
        img.src = job.src;
      }</script>`);
    const dom = execFileSync(browser, ['--headless=new', '--disable-gpu', '--no-first-run', '--allow-file-access-from-files', `--user-data-dir=${join(tmp, 'profile')}`, '--virtual-time-budget=120000', '--dump-dom', pathToFileURL(page).href], { maxBuffer: 1 << 29, stdio: ['ignore', 'pipe', 'ignore'] }).toString();
    const found = [...dom.matchAll(/@@([\w-]+)\|(?:ERROR ([^@]*)|data:image\/png;base64,([A-Za-z0-9+/=]+))@@/g)];
    for (const [, name, error, b64] of found) {
      if (error) throw new Error(`${name}: ${error}`);
      writeFileSync(join(painted, `${name}.png`), Buffer.from(b64, 'base64'));
    }
    for (const job of batch) if (!found.some((m) => m[1].startsWith(job.to))) throw new Error('Nothing came out of ' + job.from);
  }
  const missing = [...new Set(jobs.filter((job) => !ready.includes(job)).map((job) => job.from))];
  console.log(`Imported ${ready.length} pictures. Still drawn by sprites.mjs: ${missing.join(', ') || 'none of these'}`);
} finally {
  rmSync(tmp, { recursive: true, force: true, maxRetries: 5, retryDelay: 300 });
}
