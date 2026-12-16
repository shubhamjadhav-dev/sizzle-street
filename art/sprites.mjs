// Original Sizzle Street artwork, drawn as SVG. Run `node art/build.mjs` to turn it into PNGs.
// Style: thick dark outline, flat warm colours, one soft highlight.
const O = '#3b1f1a';
const svg = (w, h, body) => ({ w, h, svg: `<svg xmlns="http://www.w3.org/2000/svg" width="${w}" height="${h}" viewBox="0 0 ${w} ${h}">${body}</svg>` });
const ink = (body, sw = 8) => `<g stroke="${O}" stroke-width="${sw}" stroke-linejoin="round" stroke-linecap="round">${body}</g>`;
const at = (x, y, s, body, r = 0) => `<g transform="translate(${x} ${y}) rotate(${r}) scale(${s})">${body}</g>`;
const shine = (d, w = 8, o = 0.45) => `<path d="${d}" fill="none" stroke="#fff" stroke-opacity="${o}" stroke-width="${w}" stroke-linecap="round"/>`;

// ---------- food (each drawn around 0,0, about 200 wide) ----------
const seeds = [[-45, -38], [-12, -56], [25, -50], [52, -30], [-70, -14], [8, -28]]
  .map(([x, y]) => `<ellipse cx="${x}" cy="${y}" rx="8" ry="5" fill="#fff3d0" transform="rotate(${x / 3} ${x} ${y})"/>`).join('');
const bunTop = (y) => at(0, y, 1, ink(`<path d="M-98 8 C-98 -64 -50 -82 0 -82 C50 -82 98 -64 98 8 Q98 18 86 18 L-86 18 Q-98 18 -98 8Z" fill="#f0a04b"/>`) + shine('M-70 -22 Q-56 -56 -18 -66') + seeds);
const bunBottom = (y) => at(0, y, 1, ink(`<path d="M-94 -14 L94 -14 Q98 34 62 34 L-62 34 Q-98 34 -94 -14Z" fill="#e08e3a"/>`));
const PATTY = { raw: ['#e8788a', '#f5a3ae'], cooked: ['#8a4b2a', '#b06a3f'], burnt: ['#2e2624', '#4a403c'] };
const patty = (k) => ink(`<ellipse cx="0" cy="10" rx="92" ry="52" fill="${PATTY[k][0]}"/>`) +
  `<ellipse cx="0" cy="-2" rx="76" ry="36" fill="${PATTY[k][1]}"/>` +
  (k === 'raw' ? `<g fill="#fff" fill-opacity=".55"><circle cx="-30" cy="-8" r="6"/><circle cx="22" cy="8" r="6"/><circle cx="38" cy="-14" r="5"/><circle cx="-8" cy="14" r="5"/></g>`
    : `<g stroke="${k === 'burnt' ? '#171211' : '#5e2f18'}" stroke-width="9" stroke-linecap="round"><path d="M-48 8 L-18 -24"/><path d="M-18 16 L18 -26"/><path d="M16 18 L48 -16"/></g>`);
const pattySide = (y) => at(0, y, 1, ink(`<rect x="-100" y="-20" width="200" height="40" rx="20" fill="#7a4023"/>`) + shine('M-78 -6 L-20 -6', 7, 0.25));
const SAUS = { raw: ['#f2a0a0', '#f9c6c2'], cooked: ['#c4472b', '#ea7a4e'], burnt: ['#2e2624', '#4a403c'] };
const sausage = (k) => ink(`<path d="M-84 22 Q0 62 84 22 Q108 8 96 -16 Q84 -34 62 -22 Q0 8 -62 -22 Q-84 -34 -96 -16 Q-108 8 -84 22Z" fill="${SAUS[k][0]}"/>`) +
  shine('M-72 -8 Q0 26 72 -8', 9, k === 'burnt' ? 0.12 : 0.4) +
  (k === 'raw' ? '' : `<g stroke="${k === 'burnt' ? '#171211' : '#7e2412'}" stroke-width="8" stroke-linecap="round"><path d="M-46 8 L-36 28"/><path d="M-4 18 L4 38"/><path d="M40 10 L48 28"/></g>`);
const FRY = { raw: ['#fbeec0', '#f3dd9a'], cooked: ['#ffc93c', '#f5a81c'], burnt: ['#4a3a30', '#2e2624'] };
const sticks = (k) => [[-52, -14, -10], [-30, -52, -5], [-8, -34, 3], [14, -60, 2], [34, -38, 8], [54, -18, 12], [-42, -34, -14], [44, -52, 14]]
  .map(([x, y, r], i) => `<rect x="${x - 10}" y="${y}" width="20" height="110" rx="4" fill="${FRY[k][i % 2]}" transform="rotate(${r} ${x} ${y + 90})"/>`).join('');
const friesPile = (k) => at(0, -10, 1, ink(sticks(k), 6));
const friesBox = ink(sticks('cooked'), 6) + ink(`<path d="M-72 14 Q0 44 72 14 L56 104 Q0 114 -56 104Z" fill="#e2403a"/>`) +
  `<path d="M-26 30 L-20 104 M26 30 L20 104" stroke="#fff" stroke-width="13" stroke-opacity=".85"/>`;
const burger = bunBottom(58) + pattySide(32) + bunTop(0);
const hotdog = ink(`<path d="M-104 -8 Q-104 -46 -66 -46 L66 -46 Q104 -46 104 -8Z" fill="#e08e3a"/>`) + at(0, 0, 1.12, sausage('cooked')) +
  ink(`<path d="M-104 14 Q0 54 104 14 Q110 72 62 72 L-62 72 Q-110 72 -104 14Z" fill="#f0a04b"/>`) +
  `<path d="M-72 0 q14 -18 28 4 t28 4 t28 0 t28 -6" fill="none" stroke="#ffd23f" stroke-width="10" stroke-linecap="round"/>` + shine('M-70 46 Q-30 58 10 58');
const item = (body, s = 1.1) => svg(256, 256, at(128, 132, s, body));

// ---------- customers ----------
const PEOPLE = [
  { skin: '#f3c095', hair: '#6b3a20', shirt: '#3aa6a0', style: 'short' },
  { skin: '#8d5a3a', hair: '#2a1a18', shirt: '#f2b134', style: 'curly' },
  { skin: '#fbd7b5', hair: '#d9652b', shirt: '#7a5cc0', style: 'bun' },
  { skin: '#c98a5c', hair: '#d8d3cd', shirt: '#4f7bd0', style: 'cap' },
];
function face(mood) {
  const eye = (x) => `<ellipse cx="${x}" cy="196" rx="11" ry="${mood === 'angry' ? 10 : 15}" fill="${O}"/><circle cx="${x + 4}" cy="190" r="4" fill="#fff"/>`;
  const brow = { happy: 'M148 160 Q166 148 184 158 M236 158 Q254 148 272 160', neutral: 'M148 162 L184 162 M236 162 L272 162', angry: 'M148 152 L186 172 M272 152 L234 172' }[mood];
  const mouth = {
    happy: `<path d="M172 238 Q210 286 248 238Z" fill="#8e2430" stroke="${O}" stroke-width="7" stroke-linejoin="round"/><path d="M190 258 Q210 272 230 258 Q210 250 190 258Z" fill="#f58a8a"/>`,
    neutral: `<path d="M184 252 L236 252" stroke="${O}" stroke-width="8" stroke-linecap="round"/>`,
    angry: `<path d="M178 264 Q210 234 242 264" fill="none" stroke="${O}" stroke-width="8" stroke-linecap="round"/>`,
  }[mood];
  const cheeks = `<g fill="#ff6f61" fill-opacity="${mood === 'angry' ? 0.55 : 0.28}"><ellipse cx="138" cy="232" rx="20" ry="13"/><ellipse cx="282" cy="232" rx="20" ry="13"/></g>`;
  return cheeks + eye(168) + eye(252) + `<path d="${brow}" fill="none" stroke="${O}" stroke-width="9" stroke-linecap="round"/>` + `<path d="M204 216 Q210 226 218 216" fill="none" stroke="${O}" stroke-width="6" stroke-linecap="round"/>` + mouth;
}
function person(p, mood) {
  const puffs = [[118, 120], [150, 78], [210, 60], [270, 78], [302, 120], [104, 172], [316, 172]];
  const back = {
    short: '', cap: '',
    curly: ink(puffs.map(([x, y]) => `<circle cx="${x}" cy="${y}" r="48" fill="${p.hair}"/>`).join('')) + puffs.map(([x, y]) => `<circle cx="${x}" cy="${y}" r="46" fill="${p.hair}"/>`).join(''),
    bun: ink(`<circle cx="210" cy="50" r="42" fill="${p.hair}"/><path d="M96 170 Q88 70 210 70 Q332 70 324 170 L330 300 Q300 330 270 300 L150 300 Q120 330 90 300Z" fill="${p.hair}"/>`),
  }[p.style];
  const front = {
    short: ink(`<path d="M100 178 Q92 66 210 66 Q328 66 320 178 Q304 150 292 128 Q240 150 176 118 Q140 128 100 178Z" fill="${p.hair}"/>`) + shine('M150 104 Q176 86 210 84', 8, 0.25),
    curly: ink(`<path d="M112 160 Q130 96 210 98 Q290 96 308 160 Q280 126 250 136 Q210 116 170 136 Q140 126 112 160Z" fill="${p.hair}"/>`, 6),
    bun: ink(`<path d="M104 176 Q104 84 210 84 Q316 84 316 176 Q290 120 210 118 Q150 122 104 176Z" fill="${p.hair}"/>`),
    cap: ink(`<path d="M100 150 Q104 60 210 60 Q316 60 320 150Z" fill="#d6453d"/><path d="M92 148 Q210 116 328 148 Q340 166 318 168 Q210 142 102 168 Q80 166 92 148Z" fill="#b5332d"/>`) + shine('M140 112 Q160 82 200 78') +
      ink(`<path d="M150 236 Q180 218 210 234 Q240 218 270 236 Q246 250 210 244 Q174 250 150 236Z" fill="${p.hair}"/>`, 6),
  }[p.style];
  const body = ink(`<path d="M182 290 L182 344 L238 344 L238 290Z" fill="${p.skin}"/><path d="M50 490 Q50 352 160 336 Q210 372 260 336 Q370 352 370 490Z" fill="${p.shirt}"/>`) + shine('M84 430 Q92 384 136 366', 9, 0.35);
  const head = ink(`<circle cx="102" cy="206" r="22" fill="${p.skin}"/><circle cx="318" cy="206" r="22" fill="${p.skin}"/><path d="M106 184 Q106 84 210 84 Q314 84 314 184 Q316 310 210 312 Q104 310 106 184Z" fill="${p.skin}"/>`);
  return svg(420, 480, back + body + head + face(mood) + front);
}

// ---------- stations ----------
const bars = [...Array(9)].map((_, i) => `<path d="M${72 + i * 32} 74 L${56 + i * 36} 168"/>`).join('');
const grill = svg(400, 300, ink(`<path d="M70 270 L60 292 M330 270 L340 292" stroke-width="18"/><path d="M26 176 L374 176 L360 262 Q356 276 340 276 L60 276 Q44 276 40 262Z" fill="#c8433a"/><path d="M62 60 L338 60 Q350 60 354 72 L380 168 Q382 182 366 182 L34 182 Q18 182 20 168 L46 72 Q50 60 62 60Z" fill="#4b4f5c"/>`) +
  `<path d="M70 74 L330 74 L356 166 L44 166Z" fill="#2b2523"/><path d="M96 126 L304 126 L322 160 L78 160Z" fill="#ff7a2f" fill-opacity=".55"/>` +
  `<g stroke="#8b91a3" stroke-width="8" stroke-linecap="round">${bars}</g>` + ink([110, 200, 290].map((x) => `<circle cx="${x}" cy="228" r="20" fill="#ffe2a8"/><path d="M${x} 228 L${x + 8} 214" stroke-width="6"/>`).join(''), 7) + shine('M52 200 L52 244', 8, 0.3));
const fryer = svg(400, 300, ink(`<path d="M30 96 L370 96 L352 262 Q350 278 334 278 L66 278 Q50 278 48 262Z" fill="#9aa5b8"/><rect x="18" y="62" width="364" height="44" rx="18" fill="#c3ccdb"/>`) +
  ink(`<ellipse cx="200" cy="84" rx="160" ry="30" fill="#f2b233"/>`) + `<ellipse cx="200" cy="90" rx="138" ry="20" fill="#ffcf5c"/><g fill="#fff6d6"><circle cx="112" cy="90" r="8"/><circle cx="290" cy="94" r="9"/><circle cx="254" cy="82" r="6"/><circle cx="152" cy="98" r="6"/></g>` +
  ink(`<rect x="130" y="168" width="140" height="66" rx="16" fill="#3d4557"/>`) + `<circle cx="168" cy="201" r="14" fill="#54d06a"/><rect x="194" y="192" width="56" height="18" rx="9" fill="#ffcf5c"/>` + shine('M70 130 L78 240', 9, 0.45));

// ---------- pantry crates ----------
const slats = ink(`<path d="M22 118 L258 118 L244 210 L36 210Z" fill="#c98544"/>`) + ink(`<path d="M28 148 L252 148 M32 180 L248 180" fill="none"/>`, 5) + `<path d="M40 132 L236 132" stroke="#fff" stroke-opacity=".25" stroke-width="6" stroke-linecap="round"/>`;
const crate = (stuff) => svg(280, 220, ink(`<path d="M40 92 L240 92 L258 120 L22 120Z" fill="#7d4a22"/>`) + stuff + slats);
const potato = (x, y, r) => at(x, y, 1, ink(`<ellipse cx="0" cy="0" rx="44" ry="32" fill="#d7a05a"/>`) + `<g fill="#a8733a"><circle cx="-14" cy="-6" r="4"/><circle cx="12" cy="4" r="4"/><circle cx="18" cy="-12" r="3"/></g>`, r);

// ---------- icons and UI ----------
const coinArt = ink(`<circle cx="64" cy="64" r="54" fill="#ffc22e"/>`) + `<circle cx="64" cy="64" r="38" fill="none" stroke="#e0930f" stroke-width="7"/><path d="M64 42 L70 57 L86 58 L74 68 L78 84 L64 75 L50 84 L54 68 L42 58 L58 57Z" fill="#fff0b8"/>` + shine('M30 48 Q38 28 58 24');
const star = (fill, hi) => svg(160, 160, ink(`<path d="M80 14 L100 58 L148 63 L112 95 L123 142 L80 117 L37 142 L48 95 L12 63 L60 58Z" fill="${fill}"/>`, 9) + (hi ? shine('M44 72 L68 69 L78 46', 8, 0.6) : ''));
const button = (a, b, c) => svg(200, 140, ink(`<rect x="8" y="8" width="184" height="124" rx="40" fill="${c}"/>`) + `<rect x="12" y="12" width="176" height="100" rx="36" fill="${a}"/><rect x="26" y="20" width="148" height="28" rx="14" fill="${b}" fill-opacity=".8"/>`);
const panel = (fill, edge) => svg(240, 240, ink(`<rect x="8" y="8" width="224" height="224" rx="48" fill="${edge}"/>`, 9) + `<rect x="26" y="26" width="188" height="188" rx="34" fill="${fill}"/>`);
const windows = (x, y, cols, rows, seed) => { let s = ''; for (let r = 0; r < rows; r++) for (let c = 0; c < cols; c++) s += `<rect x="${x + c * 58}" y="${y + r * 78}" width="34" height="48" rx="5" fill="${(r * 3 + c * 5 + seed) % 4 < 2 ? '#ffd27a' : '#46366b'}"/>`; return s; };
const building = (x, w, top, col, seed) => `<path d="M${x} 720 L${x} ${top} L${x + w} ${top} L${x + w} 720Z" fill="${col}"/><rect x="${x - 10}" y="${top - 18}" width="${w + 20}" height="24" rx="6" fill="${col}"/>` + windows(x + 34, top + 40, Math.floor((w - 50) / 58), Math.ceil((700 - top) / 78), seed);
const lights = [...Array(25)].map((_, i) => { const x = i * 100, y = 262 + 46 * Math.sin(((i % 6) / 6) * Math.PI); return `<circle cx="${x}" cy="${y + 12}" r="30" fill="#ffe9a0" fill-opacity=".22"/><circle cx="${x}" cy="${y + 12}" r="11" fill="${['#ffe27a', '#ff9d6c', '#9be7d8'][i % 3]}"/>`; }).join('');
const wire = [...Array(5)].map((_, k) => `M${k * 600} 262 Q${k * 600 + 300} 356 ${k * 600 + 600} 262`).join(' ');
const planks = [...Array(5)].map((_, i) => `<rect y="${742 + i * 124}" width="2400" height="124" fill="${i % 2 ? "#fff" : "#7a3d12"}" fill-opacity=".05"/><path d="M0 ${866 + i * 124} L2400 ${866 + i * 124}" stroke="#a9632f" stroke-width="5"/>` + [0, 1, 2, 3, 4, 5].map((k) => `<path d="M${(i * 170) % 420 + k * 430} ${790 + i * 124 + (k % 3) * 18} q110 -14 230 0" fill="none" stroke="#a9632f" stroke-opacity=".5" stroke-width="4" stroke-linecap="round"/>`).join("")).join("");
const background = svg(2400, 1350,
  `<defs><linearGradient id="s" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#3b2a6b"/><stop offset=".55" stop-color="#b5507c"/><stop offset="1" stop-color="#ff9a5c"/></linearGradient><linearGradient id="t" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#d98a48"/><stop offset="1" stop-color="#b96c34"/></linearGradient></defs>` +
  `<rect width="2400" height="720" fill="url(#s)"/>` + building(-30, 330, 330, '#5d3f7d', 1) + building(330, 270, 420, '#6f4786', 2) + building(640, 380, 300, '#553a78', 3) + building(1060, 260, 440, '#744a89', 0) + building(1350, 360, 340, '#5a3c7b', 2) + building(1750, 280, 410, '#6f4786', 1) + building(2070, 360, 310, '#573a79', 3) +
  `<path d="${wire}" fill="none" stroke="#2c1d4d" stroke-width="5"/>` + lights +
  `<rect y="700" width="2400" height="650" fill="url(#t)"/>${planks}<rect y="690" width="2400" height="44" fill="#f0b06a"/><rect y="730" width="2400" height="12" fill="#8a4b22" fill-opacity=".55"/><rect y="684" width="2400" height="8" fill="${O}"/>`);

export const sprites = {
  background,
  awning: svg(240, 150, ['#e2403a', '#fff4e0'].map((c, i) => `<path d="M${i * 120} 0 L${i * 120 + 120} 0 L${i * 120 + 120} 100 A60 42 0 0 1 ${i * 120} 100Z" fill="${c}" stroke="${O}" stroke-width="6"/>`).join('') + `<rect width="240" height="22" fill="#000" fill-opacity=".12"/>`),
  patty_raw: item(patty('raw')), patty_cooked: item(patty('cooked')), patty_burnt: item(patty('burnt')),
  sausage_raw: item(sausage('raw')), sausage_cooked: item(sausage('cooked')), sausage_burnt: item(sausage('burnt')),
  fries_raw: item(friesPile('raw'), 1), fries_cooked: item(friesPile('cooked'), 1), fries_burnt: item(friesPile('burnt'), 1),
  bun: item(bunBottom(42) + bunTop(16)),
  dish_burger: item(burger), dish_hotdog: item(hotdog, 1.05), dish_fries: item(at(0, -14, 1, friesBox)),
  'dish_burger-meal': item(at(44, -24, 0.8, friesBox) + at(-34, 34, 0.74, burger)),
  plate: svg(460, 220, ink(`<ellipse cx="230" cy="120" rx="214" ry="88" fill="#fdfaf3"/>`) + `<ellipse cx="230" cy="112" rx="150" ry="54" fill="#e8e0d2"/><ellipse cx="230" cy="106" rx="140" ry="46" fill="#f7f1e6"/>`),
  grill, fryer,
  crate_patty: crate(at(96, 92, 0.62, patty('raw')) + at(184, 92, 0.62, patty('raw')) + at(140, 68, 0.62, patty('raw'))),
  crate_sausage: crate(at(96, 92, 0.6, sausage('raw'), -8) + at(184, 92, 0.6, sausage('raw'), 8) + at(140, 64, 0.66, sausage('raw'))),
  crate_fries: crate(potato(86, 92, -10) + potato(194, 92, 12) + potato(140, 72, 4)),
  crate_bun: crate(at(88, 92, 0.52, bunBottom(42) + bunTop(16)) + at(192, 92, 0.52, bunBottom(42) + bunTop(16)) + at(140, 62, 0.56, bunBottom(42) + bunTop(16))),
  bin: svg(220, 240, ink(`<path d="M34 78 L186 78 L170 220 Q168 230 156 230 L64 230 Q52 230 50 220Z" fill="#6f8a94"/><rect x="20" y="48" width="180" height="34" rx="14" fill="#8fabb5"/><path d="M84 48 Q84 22 110 22 Q136 22 136 48" fill="none"/>`) + `<path d="M80 108 L86 200 M110 108 L110 200 M140 108 L134 200" stroke="${O}" stroke-opacity=".55" stroke-width="9" stroke-linecap="round"/>`),
  bubble: svg(320, 300, ink(`<path d="M56 12 L264 12 Q308 12 308 56 L308 240 Q308 284 264 284 L92 284 Q48 284 48 240 L48 196 L10 208 Q34 184 48 150 L48 56 Q48 12 92 12Z" fill="#fffaf0"/>`)),
  steam: svg(160, 160, `<g fill="none" stroke="#fff" stroke-opacity=".75" stroke-width="13" stroke-linecap="round"><path d="M42 140 q-22 -30 0 -58 t0 -54"/><path d="M82 136 q-22 -30 0 -58 t0 -58"/><path d="M122 140 q-22 -30 0 -58 t0 -54"/></g>`),
  smoke: svg(200, 160, `<g fill="#3a3432" fill-opacity=".82"><circle cx="62" cy="104" r="36"/><circle cx="112" cy="86" r="46"/><circle cx="152" cy="112" r="30"/><circle cx="92" cy="50" r="30"/></g><g fill="#5c5350" fill-opacity=".8"><circle cx="104" cy="76" r="26"/><circle cx="60" cy="96" r="16"/></g>`),
  coin: svg(128, 128, coinArt),
  star_on: star('#ffc22e', true), star_off: star('#b9a48f', false),
  clock: svg(128, 128, ink(`<circle cx="64" cy="68" r="50" fill="#fffaf0"/><path d="M52 10 L76 10 M64 10 L64 18" /><path d="M64 68 L64 40 M64 68 L84 78" stroke-width="9"/>`)),
  flame: svg(128, 128, ink(`<path d="M64 10 Q74 36 94 52 Q112 70 104 94 Q94 120 64 120 Q32 120 24 92 Q20 70 38 54 Q40 70 50 70 Q48 36 64 10Z" fill="#ff7a2f"/>`) + `<path d="M64 64 Q84 82 80 98 Q76 112 64 112 Q50 112 48 98 Q48 82 64 64Z" fill="#ffd23f"/>`),
  up_stove: svg(200, 200, ink(`<rect x="22" y="42" width="156" height="140" rx="18" fill="#c8433a"/><rect x="14" y="24" width="172" height="34" rx="14" fill="#4b4f5c"/><rect x="46" y="92" width="108" height="70" rx="12" fill="#2b2523"/>`) + `<path d="M100 98 Q108 116 118 124 Q126 150 100 152 Q74 150 82 126 Q90 124 100 98Z" fill="#ff9d2f"/><g fill="#ffe2a8"><circle cx="58" cy="75" r="8"/><circle cx="100" cy="75" r="8"/><circle cx="142" cy="75" r="8"/></g>`),
  up_chair: svg(200, 200, ink(`<path d="M58 150 L48 188 M142 150 L152 188" stroke-width="14"/><rect x="46" y="18" width="108" height="96" rx="30" fill="#7a5cc0"/><rect x="30" y="98" width="140" height="56" rx="24" fill="#9a7be0"/>`) + shine('M66 52 Q70 36 90 34') + `<circle cx="100" cy="66" r="7" fill="#4a3390"/>`),
  sign: svg(900, 260, ink(`<path d="M190 0 L190 50 M710 0 L710 50" stroke-width="14"/><rect x="24" y="44" width="852" height="196" rx="52" fill="#8a4b22"/><rect x="50" y="68" width="800" height="148" rx="38" fill="#c8433a"/>`, 10) + [...Array(13)].map((_, i) => `<circle cx="${84 + i * 61}" cy="56" r="8" fill="#ffe27a"/><circle cx="${84 + i * 61}" cy="228" r="8" fill="#ffe27a"/>`).join('')),
  btn_green: button('#58c255', '#9be88a', '#2f8a3a'), btn_orange: button('#ff9d2f', '#ffce7a', '#cc6a12'), btn_grey: button('#b9aea4', '#dcd4cc', '#857a70'),
  panel: panel('#fff3dc', '#e9a65a'), panel_dark: panel('#5a3426', '#7d4a30'),
};
// Tutorial hand: the fingertip is at the top centre, so the game can point with it.
sprites.hand = svg(180, 240, ink(`<path d="M50 178 L130 178 L130 228 L50 228Z" fill="#3aa6a0"/><path d="M72 112 L72 26 Q72 8 90 8 Q108 8 108 26 L108 84 Q124 76 132 90 Q148 84 152 102 Q168 100 168 120 L166 150 Q160 184 132 186 L76 186 Q56 182 44 160 L20 124 Q12 108 26 102 Q38 98 48 110 L72 136Z" fill="#fff8ea"/><path d="M108 84 L108 116 M132 90 L132 116 M152 104 L152 120" fill="none"/>`, 8));
// White symbols for the round buttons on the start screen.
const speaker = `<path d="M22 50 L44 50 L72 26 L72 102 L44 78 L22 78Z" fill="#fff"/>`;
const notes = `<path d="M46 90 L46 34 L100 22 L100 78" fill="none" stroke="#fff" stroke-width="10"/><ellipse cx="34" cy="92" rx="15" ry="12" fill="#fff"/><ellipse cx="88" cy="80" rx="15" ry="12" fill="#fff"/>`;
const crossed = '<path d="M20 108 L108 20" stroke="#3b1f1a" stroke-width="15"/><path d="M20 108 L108 20" stroke="#ff6a5a" stroke-width="7"/>';
const symbol = (body) => svg(128, 128, `<g stroke-linejoin="round" stroke-linecap="round">${body}</g>`);
sprites.sound_on = symbol(speaker + '<path d="M86 48 Q96 64 86 80 M100 36 Q118 64 100 92" fill="none" stroke="#fff" stroke-width="9"/>');
sprites.sound_off = symbol(speaker + crossed);
sprites.music_on = symbol(notes);
sprites.music_off = symbol(notes + crossed);

// App icon. Android cuts the two layers into its own shape, so the burger stays inside the middle 60%.
const rays = [...Array(12)].map((_, i) => `<path d="M216 216 L180 -160 L252 -160Z" fill="#ffd66b" fill-opacity=".55" transform="rotate(${i * 30} 216 216)"/>`).join('');
const iconBack = `<rect width="432" height="432" fill="#ffb02e"/>${rays}`;
const iconFront = at(216, 232, 1.12, burger) + at(216, 106, 0.62, `<g fill="none" stroke="#fff" stroke-width="13" stroke-linecap="round"><path d="M-34 24 q-14 -20 0 -38"/><path d="M0 20 q-14 -20 0 -38"/><path d="M34 24 q-14 -20 0 -38"/></g>`);
sprites.icon_background = svg(432, 432, iconBack);
sprites.icon_foreground = svg(432, 432, iconFront);
// One colour only: Android tints this layer when the player uses themed icons.
sprites.icon_monochrome = svg(432, 432, at(216, 232, 1.12, `<g fill="#fff"><path d="M-98 4 C-98 -64 -50 -82 0 -82 C50 -82 98 -64 98 4Z"/><rect x="-104" y="18" width="208" height="30" rx="15"/><path d="M-94 62 L94 62 Q94 96 62 96 L-62 96 Q-94 96 -94 62Z"/></g>`));

PEOPLE.forEach((p, i) => ['happy', 'neutral', 'angry'].forEach((m) => { sprites[`customer${i}_${m}`] = person(p, m); }));
