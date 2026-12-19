// Original Sizzle Street artwork, drawn as SVG. Run `node art/build.mjs` to turn it into PNGs.
// Style: warm colours, thin dark outline, light from the top left. ink() adds the light and shade by itself.
const O = '#4a2018';
const DEFS = `<defs><filter id="lit" x="-.1" y="-.1" width="1.2" height="1.2" primitiveUnits="objectBoundingBox" color-interpolation-filters="sRGB">
<feGaussianBlur in="SourceAlpha" stdDeviation=".06" result="b"/><feOffset in="b" dx="-.05" dy="-.1" result="up"/><feOffset in="b" dx=".04" dy=".08" result="down"/>
<feFlood flood-color="#5c1430" flood-opacity=".5"/><feComposite in2="up" operator="out"/><feComposite in2="SourceAlpha" operator="in" result="dark"/>
<feFlood flood-color="#fffbe0" flood-opacity=".55"/><feComposite in2="down" operator="out"/><feComposite in2="SourceAlpha" operator="in" result="light"/>
<feMerge><feMergeNode in="SourceGraphic"/><feMergeNode in="light"/><feMergeNode in="dark"/></feMerge></filter>
<filter id="soft" x="-.5" y="-.5" width="2" height="2"><feGaussianBlur stdDeviation="9"/></filter></defs>`;
const svg = (w, h, body) => ({ w, h, svg: `<svg xmlns="http://www.w3.org/2000/svg" width="${w}" height="${h}" viewBox="0 0 ${w} ${h}">${DEFS}${body}</svg>` });
const line = (sw, color = O) => `stroke="${color}" stroke-width="${sw}" stroke-linejoin="round" stroke-linecap="round"`;
const ink = (body, sw = 8) => body.replace(/<(path|rect|ellipse|circle)\b([^>]*?)\/>/g, (shape, tag, rest) => {
  const width = /stroke-width=/.test(rest) ? '' : ` stroke-width="${sw}"`;
  const outline = `<${tag}${rest} stroke="${O}"${width} stroke-linejoin="round" stroke-linecap="round"/>`;
  return /fill="none"/.test(rest) || !/fill=/.test(rest) ? outline.replace('/>', /fill=/.test(rest) ? '/>' : ' fill="none"/>') : outline + `<g filter="url(#lit)">${shape}</g>`;
});
const shadow = (x, y, rx, ry, o = 0.35) => `<ellipse cx="${x}" cy="${y}" rx="${rx}" ry="${ry}" fill="#2a0f08" fill-opacity="${o}" filter="url(#soft)"/>`;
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
const cheese = (y) => ink(`<path d="M-98 ${y - 10} L98 ${y - 10} L92 ${y + 4} L58 ${y + 6} L34 ${y + 30} L8 ${y + 6} L-40 ${y + 6} L-58 ${y + 22} L-78 ${y + 5} L-94 ${y + 4}Z" fill="#ffc62e"/>`, 6);
const lettuce = (y) => ink(`<path d="M-104 ${y - 12} L104 ${y - 12} Q114 ${y + 6} 94 ${y + 10} Q82 ${y + 22} 66 ${y + 8} Q50 ${y + 24} 32 ${y + 9} Q14 ${y + 24} -4 ${y + 9} Q-22 ${y + 24} -40 ${y + 8} Q-58 ${y + 22} -74 ${y + 9} Q-96 ${y + 18} -104 ${y + 6} Q-112 ${y - 2} -104 ${y - 12}Z" fill="#7cc643"/>`, 6);
const burger = bunBottom(62) + pattySide(38) + cheese(20) + lettuce(4) + bunTop(-16);
// A started dish: only the bread, waiting for the meat.
const openBun = bunBottom(48) + at(0, 34, 1, `<ellipse cx="0" cy="0" rx="84" ry="15" fill="#ffe0a3"/>`) + at(26, -24, 0.86, bunTop(0), 16);
const openRoll = ink(`<path d="M-104 -6 Q-104 -42 -66 -42 L66 -42 Q104 -42 104 -6 L104 34 Q104 66 62 66 L-62 66 Q-104 66 -104 34Z" fill="#e89a45"/>`) + ink(`<path d="M-84 4 Q0 -22 84 4 Q0 46 -84 4Z" fill="#ffe0a3"/>`, 5);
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
  { skin: '#ffd9bd', hair: '#e8b04a', shirt: '#e5577a', style: 'long', glasses: '#7a2f4f' },
  { skin: '#a9683f', hair: '#3a221a', shirt: '#5aa544', style: 'beard' },
];
function face(mood, blink = false) {
  const tall = mood === 'angry' ? 13 : 20;
  const shut = (x) => mood === 'love' ? `<path d="M${x - 20} 204 Q${x} 176 ${x + 20} 204" fill="none" stroke="${O}" stroke-width="9" stroke-linecap="round"/>` : `<path d="M${x - 19} 198 Q${x} 210 ${x + 19} 198" fill="none" stroke="${O}" stroke-width="8" stroke-linecap="round"/>`;
  const open = (x) => `<ellipse cx="${x}" cy="196" rx="18" ry="${tall}" fill="#fff" stroke="${O}" stroke-width="4"/><ellipse cx="${x}" cy="198" rx="11" ry="${tall - 5}" fill="#5b3216"/><ellipse cx="${x}" cy="198" rx="6" ry="${tall - 9}" fill="#1d0d08"/><circle cx="${x + 5}" cy="190" r="5" fill="#fff"/>`;
  const eye = (x) => (blink || mood === 'love' ? shut(x) : open(x));
  const brow = { love: 'M148 156 Q166 142 184 154 M236 154 Q254 142 272 156', happy: 'M148 160 Q166 148 184 158 M236 158 Q254 148 272 160', neutral: 'M148 162 L184 162 M236 162 L272 162', angry: 'M148 152 L186 172 M272 152 L234 172' }[mood];
  const mouth = {
    love: `<path d="M166 234 Q210 298 254 234Z" fill="#8e2430" stroke="${O}" stroke-width="7" stroke-linejoin="round"/><path d="M176 240 L244 240 Q240 250 233 253 L187 253 Q180 250 176 240Z" fill="#fff"/><path d="M190 270 Q210 260 230 270 Q210 284 190 270Z" fill="#f58a8a"/>`,
    happy: `<path d="M172 238 Q210 286 248 238Z" fill="#8e2430" stroke="${O}" stroke-width="7" stroke-linejoin="round"/><path d="M181 243 L239 243 Q236 252 230 254 L190 254 Q184 252 181 243Z" fill="#fff"/><path d="M192 264 Q210 256 228 264 Q210 276 192 264Z" fill="#f58a8a"/>`,
    neutral: `<path d="M184 252 L236 252" stroke="${O}" stroke-width="8" stroke-linecap="round"/>`,
    angry: `<path d="M178 264 Q210 234 242 264" fill="none" stroke="${O}" stroke-width="8" stroke-linecap="round"/>`,
  }[mood];
  const cheeks = `<g fill="#ff6f61" fill-opacity="${mood === 'angry' ? 0.55 : mood === 'love' ? 0.5 : 0.28}"><ellipse cx="138" cy="232" rx="20" ry="13"/><ellipse cx="282" cy="232" rx="20" ry="13"/></g>`;
  return cheeks + eye(168) + eye(252) + `<path d="${brow}" fill="none" stroke="${O}" stroke-width="9" stroke-linecap="round"/>` + `<path d="M204 216 Q210 226 218 216" fill="none" stroke="${O}" stroke-width="6" stroke-linecap="round"/>` + mouth;
}
function person(p, mood, blink = false) {
  const puffs = [[118, 120], [150, 78], [210, 60], [270, 78], [302, 120], [104, 172], [316, 172]];
  const back = {
    short: '', cap: '', beard: '',
    long: ink(`<path d="M86 190 Q80 62 210 62 Q340 62 334 190 L346 372 Q300 396 270 352 L150 352 Q120 396 74 372Z" fill="${p.hair}"/>`),
    curly: ink(puffs.map(([x, y]) => `<circle cx="${x}" cy="${y}" r="48" fill="${p.hair}"/>`).join('')) + puffs.map(([x, y]) => `<circle cx="${x}" cy="${y}" r="46" fill="${p.hair}"/>`).join(''),
    bun: ink(`<circle cx="210" cy="50" r="42" fill="${p.hair}"/><path d="M96 170 Q88 70 210 70 Q332 70 324 170 L330 300 Q300 330 270 300 L150 300 Q120 330 90 300Z" fill="${p.hair}"/>`),
  }[p.style];
  const front = {
    short: ink(`<path d="M100 178 Q92 66 210 66 Q328 66 320 178 Q304 150 292 128 Q240 150 176 118 Q140 128 100 178Z" fill="${p.hair}"/>`) + shine('M150 104 Q176 86 210 84', 8, 0.25),
    curly: ink(`<path d="M112 160 Q130 96 210 98 Q290 96 308 160 Q280 126 250 136 Q210 116 170 136 Q140 126 112 160Z" fill="${p.hair}"/>`, 6),
    bun: ink(`<path d="M104 176 Q104 84 210 84 Q316 84 316 176 Q290 120 210 118 Q150 122 104 176Z" fill="${p.hair}"/>`),
    cap: ink(`<path d="M100 150 Q104 60 210 60 Q316 60 320 150Z" fill="#d6453d"/><path d="M92 148 Q210 116 328 148 Q340 166 318 168 Q210 142 102 168 Q80 166 92 148Z" fill="#b5332d"/>`) + shine('M140 112 Q160 82 200 78') +
      ink(`<path d="M150 236 Q180 218 210 234 Q240 218 270 236 Q246 250 210 244 Q174 250 150 236Z" fill="${p.hair}"/>`, 6),
    long: ink(`<path d="M102 182 Q98 78 210 76 Q322 78 318 182 Q306 138 268 116 Q226 160 136 150 Q112 158 102 182Z" fill="${p.hair}"/>`) + shine('M138 112 Q164 92 200 90', 9, 0.4),
    beard: ink(`<path d="M104 168 Q100 72 210 72 Q320 72 316 168 Q306 128 276 116 L144 116 Q114 128 104 168Z" fill="${p.hair}"/>`),
  }[p.style];
  const beard = p.style === 'beard' ? ink(`<path d="M108 206 Q122 232 150 226 Q210 206 270 226 Q298 232 312 206 Q314 324 210 326 Q106 324 108 206Z" fill="${p.hair}"/>`) : '';
  const glasses = p.glasses ? `<g fill="#dff4ff" fill-opacity=".3" stroke="${p.glasses}" stroke-width="9"><circle cx="168" cy="196" r="35"/><circle cx="252" cy="196" r="35"/><path d="M203 192 Q210 186 217 192 M133 190 L110 182 M287 190 L310 182" fill="none"/></g>` : '';
  const body = ink(`<path d="M182 290 L182 344 L238 344 L238 290Z" fill="${p.skin}"/><path d="M50 490 Q50 352 160 336 Q210 372 260 336 Q370 352 370 490Z" fill="${p.shirt}"/>`) + `<path d="M182 312 Q210 336 238 312 L238 330 Q210 350 182 330Z" fill="#6b1f1f" fill-opacity=".35"/>` +
    ink(`<path d="M160 336 L208 376 L172 404 L140 348Z" fill="#fff6e6"/><path d="M260 336 L212 376 L248 404 L280 348Z" fill="#fff6e6"/>`, 6) + `<g fill="#fff6e6" stroke="${O}" stroke-width="3"><circle cx="210" cy="418" r="7"/><circle cx="210" cy="452" r="7"/></g>`;
  const head = ink(`<circle cx="102" cy="206" r="22" fill="${p.skin}"/><circle cx="318" cy="206" r="22" fill="${p.skin}"/><path d="M106 184 Q106 84 210 84 Q314 84 314 184 Q316 310 210 312 Q104 310 106 184Z" fill="${p.skin}"/>`);
  return svg(420, 480, back + body + head + beard + face(mood, blink) + glasses + front);
}

// ---------- stations ----------
const bars = [...Array(9)].map((_, i) => `<path d="M${72 + i * 32} 70 L${56 + i * 36} 172" stroke="#23262f" stroke-width="13"/><path d="M${71 + i * 32} 70 L${54 + i * 36} 172" stroke="#b9c2d2" stroke-width="6"/>`).join('');
const coals = [...Array(26)].map((_, i) => `<ellipse cx="${72 + ((i * 61) % 258)}" cy="${92 + ((i * 37) % 70)}" rx="17" ry="10" fill="${['#ff6a1f', '#ffb13b', '#8c2a16', '#ff8a2b'][i % 4]}"/>`).join('');
const steel = (d, c = '#8d98ab') => ink(`<path d="${d}" fill="${c}"/>`);
const grill = svg(400, 300, shadow(200, 272, 175, 18) + steel('M22 176 L378 176 L364 258 Q360 274 342 274 L58 274 Q40 274 36 258Z', '#d24a3c') + steel('M62 46 L338 46 Q352 46 356 60 L384 170 Q386 188 368 188 L32 188 Q14 188 16 170 L44 60 Q48 46 62 46Z', '#a3aec0') +
  `<path d="M70 62 L330 62 L356 174 L44 174Z" fill="#2a1410" stroke="${O}" stroke-width="5"/>${coals}<path d="M70 62 L330 62 L334 78 L66 78Z" fill="#000" fill-opacity=".35"/><g stroke-linecap="round">${bars}</g>` +
  ink([104, 200, 296].map((x) => `<circle cx="${x}" cy="230" r="21" fill="#f3f5f8"/>`).join(''), 6) + [104, 200, 296].map((x) => `<path d="M${x} 230 L${x + 9} 215" ${line(7, '#d24a3c')}/>`).join(''));
const bubbles = [[92, 92, 9], [132, 104, 6], [178, 88, 7], [226, 102, 9], [268, 90, 6], [310, 98, 8], [156, 106, 5], [248, 78, 5]].map(([x, y, q]) => `<circle cx="${x}" cy="${y}" r="${q}" fill="#fff3bd" stroke="#e79a1d" stroke-width="2.5"/>`).join('');
const fryer = svg(400, 300, shadow(200, 278, 165, 16) + steel('M30 100 L370 100 L354 258 Q350 278 332 278 L68 278 Q50 278 46 258Z', '#a9b5c8') + ink(`<rect x="14" y="52" width="372" height="62" rx="26" fill="#d5dde9"/>`) +
  `<ellipse cx="200" cy="84" rx="166" ry="31" fill="#8a4a10" stroke="${O}" stroke-width="6"/><ellipse cx="200" cy="91" rx="156" ry="25" fill="#f7a823"/><ellipse cx="180" cy="86" rx="112" ry="14" fill="#ffd158"/>${bubbles}` +
  ink(`<rect x="122" y="160" width="156" height="76" rx="18" fill="#39435a"/>`, 6) + `<circle cx="164" cy="198" r="15" fill="#5fe07a"/><circle cx="160" cy="193" r="5" fill="#d8ffe0"/><rect x="194" y="188" width="60" height="20" rx="10" fill="#ffcf5c"/>` + shine('M66 134 L74 244', 11, 0.6));
// Places for finished food, one kind for each dish.
const trays = {
  tray_burger: svg(300, 170, shadow(150, 128, 130, 20) + ink('<ellipse cx="150" cy="98" rx="138" ry="56" fill="#a8622b"/><ellipse cx="150" cy="84" rx="138" ry="56" fill="#d9934d"/>') + `<ellipse cx="150" cy="82" rx="108" ry="40" fill="none" stroke="#a8622b" stroke-opacity=".55" stroke-width="5"/><path d="M50 82 Q150 60 250 84 M74 104 Q150 88 226 106" fill="none" stroke="#a8622b" stroke-opacity=".4" stroke-width="4"/>`),
  tray_hotdog: svg(300, 170, shadow(150, 136, 130, 18) + ink('<path d="M22 62 L278 62 L256 132 Q252 142 240 142 L60 142 Q48 142 44 132Z" fill="#e8473f"/><path d="M34 40 L266 40 Q284 44 278 66 L22 66 Q16 44 34 40Z" fill="#fff3df"/>') + [0, 1, 2, 3, 4].map((i) => `<path d="M${58 + i * 42} 70 L${76 + i * 42} 70 L${73 + i * 39} 138 L${58 + i * 39} 138Z" fill="#fff3df" fill-opacity=".9"/>`).join('')),
  tray_fries: svg(300, 170, shadow(150, 138, 120, 18) + ink('<path d="M36 78 L264 78 L276 134 Q276 146 262 146 L38 146 Q24 146 24 134Z" fill="#8f9bb0"/><rect x="40" y="46" width="220" height="44" rx="20" fill="#cdd6e4"/>') + `<ellipse cx="150" cy="68" rx="84" ry="13" fill="#3a4357"/>` + shine('M50 104 L46 130', 8, 0.5)),
};
// Counter pieces that go under the stations and trays. Names that start with "panel" can be stretched.
let plates = 0;
const plate9 = (fill, inner, rim, grain) => { const id = 'p' + plates++; return svg(240, 240, `<defs><linearGradient id="${id}" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff" stop-opacity=".28"/><stop offset=".45" stop-color="#fff" stop-opacity="0"/><stop offset="1" stop-color="#000" stop-opacity=".16"/></linearGradient></defs>` +
  ink(`<rect x="8" y="8" width="224" height="224" rx="34" fill="${rim}"/>`, 7) + `<rect x="14" y="150" width="212" height="76" rx="28" fill="#000" fill-opacity=".14"/><rect x="22" y="22" width="196" height="196" rx="24" fill="${inner}"/><rect x="30" y="30" width="180" height="180" rx="18" fill="${fill}"/>` +
  (grain ? [64, 100, 140, 176].map((y, i) => `<path d="M40 ${y} Q120 ${y + (i % 2 ? 6 : -6)} 200 ${y}" fill="none" stroke="${grain}" stroke-width="4" stroke-opacity=".45" stroke-linecap="round"/>`).join('') : `<g fill="#fff" fill-opacity=".55" stroke="#6d788c" stroke-width="3"><circle cx="46" cy="46" r="7"/><circle cx="194" cy="46" r="7"/><circle cx="46" cy="194" r="7"/><circle cx="194" cy="194" r="7"/></g>`) +
  `<rect x="30" y="30" width="180" height="180" rx="18" fill="url(#${id})"/><path d="M40 34 L200 34" stroke="#fff" stroke-opacity=".6" stroke-width="6" stroke-linecap="round"/>`); };

// ---------- pantry crates ----------
const pile = (body) => at(140, 88, 1, body);
// Steel tub for meat, basket for bread, wooden box for potatoes.
const tub = (stuff, c) => svg(280, 220, shadow(140, 204, 118, 12) + ink('<path d="M30 70 L250 70 L266 112 L14 112Z" fill="#5d687c"/>') + stuff + ink(`<path d="M22 118 L258 118 L240 204 Q238 212 228 212 L52 212 Q42 212 40 204Z" fill="${c}"/><rect x="10" y="102" width="260" height="30" rx="14" fill="#e6ecf4"/>`));
const weave = [...Array(3)].map((_, r) => [...Array(8)].map((_, c) => `<rect x="${34 + r * 5 + c * (27 - r)}" y="${134 + r * 25}" width="${23 - r}" height="18" rx="8" fill="${(r + c) % 2 ? '#d99a4c' : '#efb767'}"/>`).join('')).join('');
const basket = (stuff) => svg(280, 220, shadow(140, 204, 118, 12) + ink('<path d="M34 78 L246 78 L262 112 L18 112Z" fill="#7a4420"/>') + stuff + ink('<path d="M20 116 L260 116 L240 204 Q238 212 228 212 L52 212 Q42 212 40 204Z" fill="#b87432"/>') + weave + ink('<rect x="10" y="102" width="260" height="26" rx="13" fill="#e8a854"/>'));
const box = (stuff) => svg(280, 220, shadow(140, 206, 118, 12) + ink('<path d="M34 78 L246 78 L262 112 L18 112Z" fill="#6f3d1c"/>') + stuff + ink('<rect x="16" y="108" width="248" height="34" rx="6" fill="#d08c4a"/><rect x="22" y="142" width="236" height="34" rx="6" fill="#c07d3c"/><rect x="28" y="176" width="224" height="34" rx="6" fill="#b06f31"/>') + '<g fill="#6f3d1c"><circle cx="32" cy="125" r="4"/><circle cx="248" cy="125" r="4"/><circle cx="38" cy="159" r="4"/><circle cx="242" cy="159" r="4"/></g>');
const potato = (x, y, r) => at(x, y, 1, ink(`<ellipse cx="0" cy="0" rx="44" ry="32" fill="#d9a35f"/>`, 7) + `<g fill="#a8733a"><circle cx="-14" cy="-6" r="4"/><circle cx="12" cy="4" r="4"/><circle cx="18" cy="-12" r="3"/></g>`, r);

// ---------- icons and UI ----------
const coinArt = ink(`<circle cx="64" cy="64" r="54" fill="#ffc22e"/>`) + `<circle cx="64" cy="64" r="38" fill="none" stroke="#e0930f" stroke-width="7"/><path d="M64 42 L70 57 L86 58 L74 68 L78 84 L64 75 L50 84 L54 68 L42 58 L58 57Z" fill="#fff0b8"/>` + shine('M30 48 Q38 28 58 24');
const star = (fill) => svg(160, 160, ink(`<path d="M80 14 L100 58 L148 63 L112 95 L123 142 L80 117 L37 142 L48 95 L12 63 L60 58Z" fill="${fill}"/>`, 9) + shine('M44 72 L68 69 L78 46', 8, 0.6));
const button = (a, b, c) => svg(200, 140, ink(`<rect x="8" y="8" width="184" height="124" rx="40" fill="${c}"/>`) + `<rect x="12" y="12" width="176" height="100" rx="36" fill="${a}"/><rect x="26" y="20" width="148" height="28" rx="14" fill="${b}" fill-opacity=".8"/>`);
const panel = (fill, edge) => svg(240, 240, ink(`<rect x="8" y="8" width="224" height="224" rx="48" fill="${edge}"/>`, 9) + `<rect x="26" y="26" width="188" height="188" rx="34" fill="${fill}"/>`);

export const sprites = {
  patty_raw: item(patty('raw')), patty_cooked: item(patty('cooked')), patty_burnt: item(patty('burnt')),
  sausage_raw: item(sausage('raw')), sausage_cooked: item(sausage('cooked')), sausage_burnt: item(sausage('burnt')),
  fries_raw: item(friesPile('raw'), 1), fries_cooked: item(friesPile('cooked'), 1), fries_burnt: item(friesPile('burnt'), 1),
  bun: item(openBun), roll: item(openRoll),
  dish_burger: item(burger), dish_hotdog: item(hotdog, 1.05), dish_fries: item(at(0, -14, 1, friesBox)),
  grill, fryer, ...trays,
  panel_steel: plate9('#b4bfd0', '#8894a8', '#dfe6ef'), panel_wood: plate9('#c9803f', '#a8622b', '#eab06c', '#a8622b'),
  crate_patty: tub(at(96, 92, 0.62, patty('raw')) + at(184, 92, 0.62, patty('raw')) + at(140, 68, 0.62, patty('raw')), '#e06a78'),
  crate_sausage: tub(at(96, 92, 0.6, sausage('raw'), -8) + at(184, 92, 0.6, sausage('raw'), 8) + at(140, 64, 0.66, sausage('raw')), '#d98254'),
  crate_fries: box(potato(86, 92, -10) + potato(194, 92, 12) + potato(140, 72, 4)),
  crate_bun: basket(at(84, 92, 0.5, bunTop(16)) + at(196, 92, 0.5, bunTop(16)) + at(140, 66, 0.58, bunTop(16))),
  crate_roll: basket([[86, 96, -6], [194, 96, 6], [140, 66, 0]].map(([x, y, q]) => at(x, y, 0.52, ink('<path d="M-104 0 Q-104 -46 -62 -46 L62 -46 Q104 -46 104 0 Q104 44 62 44 L-62 44 Q-104 44 -104 0Z" fill="#f0a04b"/>') + shine('M-70 -20 Q0 -36 60 -22', 12, 0.5), q)).join('')),
  panel_order: svg(240, 240, ink('<rect x="8" y="8" width="224" height="224" rx="44" fill="#fffaf0"/>', 7)), tail: svg(60, 70, `<path d="M58 8 L6 40 L58 60Z" fill="#fffaf0" ${line(7)}/><path d="M52 14 L60 14 L60 56 L52 56Z" fill="#fffaf0"/>`),
  tick: svg(96, 96, ink('<circle cx="48" cy="48" r="40" fill="#4fbf53"/>', 6) + '<path d="M28 50 L43 64 L70 34" fill="none" stroke="#fff" stroke-width="12" stroke-linecap="round" stroke-linejoin="round"/>'),
  pill: svg(48, 48, '<rect width="48" height="48" rx="24" fill="#fff"/>'),
  steam: svg(160, 160, `<g fill="none" stroke="#fff" stroke-opacity=".75" stroke-width="13" stroke-linecap="round"><path d="M42 140 q-22 -30 0 -58 t0 -54"/><path d="M82 136 q-22 -30 0 -58 t0 -58"/><path d="M122 140 q-22 -30 0 -58 t0 -54"/></g>`),
  smoke: svg(200, 160, `<g fill="#3a3432" fill-opacity=".82"><circle cx="62" cy="104" r="36"/><circle cx="112" cy="86" r="46"/><circle cx="152" cy="112" r="30"/><circle cx="92" cy="50" r="30"/></g><g fill="#5c5350" fill-opacity=".8"><circle cx="104" cy="76" r="26"/><circle cx="60" cy="96" r="16"/></g>`),
  coin: svg(128, 128, coinArt),
  star_on: star('#ffc22e'),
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

sprites.plus = symbol('<path d="M64 28 L64 100 M28 64 L100 64" stroke="#3b1f1a" stroke-width="30"/><path d="M64 28 L64 100 M28 64 L100 64" stroke="#fff" stroke-width="17"/>');
sprites.close = symbol('<path d="M36 36 L92 92 M92 36 L36 92" stroke="#3b1f1a" stroke-width="28"/><path d="M36 36 L92 92 M92 36 L36 92" stroke="#fff" stroke-width="15"/>');
sprites.ad = svg(128, 100, ink('<rect x="8" y="8" width="112" height="84" rx="18" fill="#4f7bd0"/><path d="M50 30 L86 50 L50 70Z" fill="#fff"/>', 6));
// ---------- drinks, for higher chef levels ----------
const ice = '<rect x="-34" y="-58" width="26" height="24" rx="6" fill="#fff" fill-opacity=".6" transform="rotate(-12 -21 -46)"/><rect x="6" y="-54" width="26" height="24" rx="6" fill="#fff" fill-opacity=".6" transform="rotate(14 19 -42)"/>';
const cup = (drink, body, extra) => ink('<path d="M18 -40 L34 -104 L62 -112" fill="none" stroke-width="20"/>') + '<path d="M18 -40 L34 -104 L62 -112" fill="none" stroke="#ff6a5a" stroke-width="10" stroke-linejoin="round" stroke-linecap="round"/>' +
  ink(`<path d="M-62 -54 L62 -54 L46 92 Q44 102 32 102 L-32 102 Q-44 102 -46 92Z" fill="${body}"/><ellipse cx="0" cy="-54" rx="62" ry="17" fill="${drink}"/>`) + extra;
const cola = cup('#5b2d1c', '#7a3a22', `<g transform="translate(0 46)">${ice}</g><path d="M-56 4 L56 4 L50 52 L-50 52Z" fill="#fff3df"/><circle cx="0" cy="28" r="17" fill="#ffb02e"/>` + shine('M-44 -24 L-34 84', 9, 0.4));
const berry = (x, y, s, r = 0) => at(x, y, s, ink('<path d="M0 52 Q-52 10 -40 -22 Q-22 -42 0 -26 Q22 -42 40 -22 Q52 10 0 52Z" fill="#e8364a"/><path d="M-30 -28 L0 -44 L30 -28 L10 -18 L0 -8 L-10 -18Z" fill="#4fae4a"/>', 7) + '<g fill="#ffe2a8"><ellipse cx="-16" cy="4" rx="3" ry="5"/><ellipse cx="14" cy="0" rx="3" ry="5"/><ellipse cx="0" cy="24" rx="3" ry="5"/></g>', r);
const banana = (x, y, s, r = 0) => at(x, y, s, ink('<path d="M-70 -30 Q-40 40 60 24 Q76 20 74 34 Q40 76 -24 54 Q-72 34 -86 -22 Q-84 -38 -70 -30Z" fill="#ffd23f"/>', 7) + shine('M-62 4 Q-34 46 24 42', 7, 0.5), r);
const smoothie = cup('#ff9fb4', '#ff7f9c', '<path d="M-58 -16 Q-30 -2 0 -16 T57 -16 L53 18 Q26 30 0 18 T-54 18Z" fill="#ffd9a0" fill-opacity=".75"/>' + shine('M-44 -24 L-34 84', 9, 0.5) + berry(-52, -62, 0.62, -14));
const blender = svg(400, 300, shadow(200, 282, 110, 14) + ink('<path d="M122 210 L278 210 L296 270 Q298 284 284 284 L116 284 Q102 284 104 270Z" fill="#3aa6a0"/><rect x="132" y="192" width="136" height="26" rx="10" fill="#4b4f5c"/>') +
  '<circle cx="200" cy="248" r="15" fill="#ffe2a8" stroke="#4a2018" stroke-width="6"/>' + `<path d="M126 34 L274 34 L258 194 L142 194Z" fill="#dff3fb" fill-opacity=".75" ${line(8)}/>` + ink('<rect x="116" y="14" width="168" height="26" rx="12" fill="#4b4f5c"/>') + shine('M146 56 L156 172', 10, 0.8));
const drinkTray = (edge, top) => svg(300, 170, shadow(150, 134, 124, 18) + ink(`<rect x="22" y="88" width="256" height="50" rx="24" fill="${edge}"/><ellipse cx="150" cy="92" rx="128" ry="42" fill="${top}"/>`) + `<ellipse cx="150" cy="90" rx="62" ry="20" fill="${edge}" fill-opacity=".55"/>`);
Object.assign(sprites, {
  blender, tray_cola: drinkTray('#b5362f', '#e8645a'), tray_smoothie: drinkTray('#6b4fb0', '#a58be6'),
  dish_cola: item(cola, 0.98), dish_smoothie: item(smoothie, 0.98),
  fruit_raw: item(banana(8, 20, 0.95) + berry(-30, -36, 0.8, -12) + berry(38, -26, 0.8, 14)),
  fruit_cooked: item('<path d="M-70 -50 Q-35 -70 0 -50 T70 -50 L56 92 L-56 92Z" fill="#ff7f9c" stroke="#4a2018" stroke-width="7" stroke-linejoin="round"/><path d="M-66 -6 Q-30 12 0 -6 T66 -6 L62 26 Q30 42 0 26 T-62 26Z" fill="#ffd9a0" fill-opacity=".8"/><g fill="#fff" fill-opacity=".7"><circle cx="-30" cy="-32" r="7"/><circle cx="22" cy="-36" r="5"/><circle cx="36" cy="58" r="6"/></g>'),
  crate_cola: svg(280, 220, shadow(140, 206, 118, 12) + ink('<rect x="24" y="8" width="232" height="204" rx="22" fill="#d8433a"/><rect x="44" y="72" width="192" height="62" rx="10" fill="#3a2523"/>') +
    '<rect x="40" y="22" width="200" height="38" rx="14" fill="#fff3df"/><circle cx="76" cy="41" r="11" fill="#7a3a22"/><circle cx="140" cy="41" r="11" fill="#7a3a22"/><circle cx="204" cy="41" r="11" fill="#7a3a22"/>' +
    ink('<path d="M84 68 L112 68 L106 92 L90 92Z" fill="#cdd6e4"/><path d="M168 68 L196 68 L190 92 L174 92Z" fill="#cdd6e4"/>', 6) + `<path d="M98 94 L98 128 M182 94 L182 128" stroke="#a8603c" stroke-width="8" stroke-linecap="round"/>`),
  crate_fruit: basket(banana(98, 84, 0.72, -10) + berry(206, 88, 0.82, 10) + berry(150, 70, 0.9, -6)),
  up_pan: svg(200, 200, ink('<path d="M128 112 L182 168" stroke-width="30"/>') + '<path d="M130 114 L180 166" stroke="#8a4b22" stroke-width="16" stroke-linecap="round"/>' + ink('<circle cx="84" cy="80" r="66" fill="#5d687c"/><circle cx="84" cy="80" r="48" fill="#39414f"/>') + at(84, 78, 0.42, patty('cooked'))),
  up_fresh: svg(200, 200, ink('<path d="M62 60 Q40 20 70 22 Q84 4 102 24 Q130 12 128 46 L120 100 L66 100Z" fill="#6cc04a"/><circle cx="66" cy="92" r="32" fill="#e8473f"/><path d="M118 110 L172 34 Q186 44 180 62 L146 120Z" fill="#ff9d2f"/><path d="M172 38 L176 12 M174 36 L192 20" stroke-width="9" fill="none"/>') +
    ink('<path d="M18 104 L182 104 L164 184 Q162 190 152 190 L48 190 Q38 190 36 184Z" fill="#b87432"/><rect x="10" y="94" width="180" height="24" rx="12" fill="#e8a854"/>') + '<path d="M40 138 L160 138 M46 160 L154 160" stroke="#efb767" stroke-width="9" stroke-linecap="round" stroke-dasharray="18 14"/>'),
  lock: svg(128, 128, ink('<path d="M40 62 L40 44 Q40 18 64 18 Q88 18 88 44 L88 62" fill="none" stroke-width="20"/>') + '<path d="M40 62 L40 44 Q40 18 64 18 Q88 18 88 44 L88 62" fill="none" stroke="#cdd6e4" stroke-width="9"/>' + ink('<rect x="24" y="56" width="80" height="60" rx="14" fill="#ffc22e"/>') + `<circle cx="64" cy="80" r="8" fill="${O}"/><path d="M64 82 L64 98" stroke="${O}" stroke-width="7" stroke-linecap="round"/>`),
  gift: svg(128, 128, ink('<path d="M64 34 Q34 2 24 24 Q20 40 64 38 Q108 40 104 24 Q94 2 64 34" fill="#ffc22e"/><rect x="22" y="58" width="84" height="58" rx="8" fill="#e2493f"/><rect x="14" y="36" width="100" height="28" rx="8" fill="#f2685c"/><rect x="54" y="36" width="20" height="80" fill="#ffc22e"/>')),
  menu: symbol('<rect x="30" y="18" width="68" height="92" rx="10" fill="#fff"/><path d="M44 42 L84 42 M44 62 L84 62 M44 82 L70 82" stroke="#cc6a12" stroke-width="8"/>'),
});
// Diamond packs, named like the products in the app store.
const diamondArt = ink('<path d="M34 24 L94 24 L120 54 L64 114 L8 54Z" fill="#43b8f0"/>') + '<path d="M34 24 L94 24 L86 54 L42 54Z" fill="#b9ecff"/><path d="M34 24 L42 54 L8 54Z" fill="#7fd6fb"/><path d="M94 24 L120 54 L86 54Z" fill="#7fd6fb"/><path d="M42 54 L86 54 L64 114Z" fill="#62c8f7"/><path d="M86 54 L120 54 L64 114Z" fill="#2796d6"/>' + shine('M44 34 L70 34', 7, 0.8);
sprites.diamond = svg(128, 128, diamondArt);
const diamondAt = (x, y, s = 0.8) => at(x, y, s, `<g transform="translate(-64 -64)">${diamondArt}</g>`);
sprites.diamonds_small = svg(260, 220, shadow(130, 186, 90, 14) + diamondAt(88, 136) + diamondAt(172, 136) + diamondAt(130, 92));
sprites.diamonds_medium = svg(260, 220, shadow(130, 200, 100, 12) + diamondAt(92, 60, 0.6) + diamondAt(168, 60, 0.6) + diamondAt(130, 46, 0.68) +
  ink('<path d="M66 92 Q22 140 44 184 Q52 202 130 202 Q208 202 216 184 Q238 140 194 92Z" fill="#b9793f"/><path d="M58 72 Q130 98 202 72 L192 100 Q130 120 68 100Z" fill="#8a5527"/>') + diamondAt(130, 152, 0.6));
sprites.diamonds_large = svg(260, 220, shadow(130, 206, 112, 10) + ink('<path d="M26 92 Q28 18 130 18 Q232 18 234 92Z" fill="#b5632c"/><rect x="26" y="84" width="208" height="30" rx="6" fill="#5a2c14"/>') +
  [52, 86, 120, 154, 188, 212].map((x, i) => diamondAt(x - 2, 98 - (i % 2) * 12, 0.4)).join('') + ink('<rect x="22" y="110" width="216" height="94" rx="12" fill="#c9773a"/><rect x="22" y="140" width="216" height="16" fill="#ffc22e"/><rect x="108" y="112" width="44" height="56" rx="8" fill="#ffc22e"/>') + `<circle cx="130" cy="138" r="9" fill="${O}"/>`);

// App icon. Android cuts the two layers into its own shape, so the burger stays inside the middle 60%.
// Elite upgrades
const crown = (x, y, s) => at(x, y, s, ink('<path d="M-60 34 L-68 -34 L-32 -4 L0 -50 L32 -4 L68 -34 L60 34Z" fill="#ffc22e"/>') + '<circle cx="0" cy="8" r="10" fill="#43b8f0"/><circle cx="-34" cy="14" r="7" fill="#e8364a"/><circle cx="34" cy="14" r="7" fill="#e8364a"/>');
const arm = ink('<path d="M40 176 L40 92 L112 46" fill="none" stroke-width="34"/>') + '<path d="M40 176 L40 92 L112 46" fill="none" stroke="#8fa0ba" stroke-width="18" stroke-linejoin="round" stroke-linecap="round"/>' + ink('<rect x="12" y="160" width="64" height="30" rx="10" fill="#c8433a"/><circle cx="40" cy="92" r="17" fill="#ffc22e"/><path d="M98 34 L128 34 L146 62 L134 68 L118 52 L108 74 L96 68Z" fill="#5d687c"/>', 7);
Object.assign(sprites, {
  up_smart: svg(200, 200, arm + at(146, 108, 0.46, patty('cooked')) + ink('<path d="M96 146 L192 146 Q186 178 144 178 Q102 178 96 146Z" fill="#e2403a"/>', 7)),
  up_double: svg(200, 200, at(84, 72, 0.66, patty('cooked')) + at(116, 132, 0.66, patty('cooked')) + at(160, 42, 1, ink('<circle cx="0" cy="0" r="34" fill="#e2403a"/>', 7) + '<path d="M-20 -8 L-4 10 M-4 -8 L-20 10 M6 -8 Q10 -16 17 -10 Q22 -4 6 11 L22 11" fill="none" stroke="#fff" stroke-width="6" stroke-linecap="round" stroke-linejoin="round"/>')),
  up_vip: svg(200, 200, ink('<path d="M44 150 L38 186 M156 150 L162 186" stroke-width="14"/><rect x="34" y="62" width="132" height="82" rx="30" fill="#c8324a"/><rect x="16" y="104" width="168" height="54" rx="24" fill="#e8475f"/>') + shine('M54 88 Q58 76 76 74') + crown(100, 42, 0.62)),
  up_gold: svg(200, 200, shadow(100, 172, 80, 12) + ink('<ellipse cx="100" cy="132" rx="88" ry="42" fill="#e0930f"/><ellipse cx="100" cy="124" rx="88" ry="42" fill="#ffc22e"/><ellipse cx="100" cy="122" rx="56" ry="24" fill="#ffe08a"/>') + at(100, 74, 0.62, burger)),
});

const rays = [...Array(12)].map((_, i) => `<path d="M216 216 L180 -160 L252 -160Z" fill="#ffd66b" fill-opacity=".55" transform="rotate(${i * 30} 216 216)"/>`).join('');
const iconBack = `<rect width="432" height="432" fill="#ffb02e"/>${rays}`;
const iconFront = at(216, 232, 1.12, burger) + at(216, 106, 0.62, `<g fill="none" stroke="#fff" stroke-width="13" stroke-linecap="round"><path d="M-34 24 q-14 -20 0 -38"/><path d="M0 20 q-14 -20 0 -38"/><path d="M34 24 q-14 -20 0 -38"/></g>`);
sprites.icon_background = svg(432, 432, iconBack);
sprites.icon_foreground = svg(432, 432, iconFront);
// One colour only: Android tints this layer when the player uses themed icons.
sprites.icon_monochrome = svg(432, 432, at(216, 232, 1.12, `<g fill="#fff"><path d="M-98 4 C-98 -64 -50 -82 0 -82 C50 -82 98 -64 98 4Z"/><rect x="-104" y="18" width="208" height="30" rx="15"/><path d="M-94 62 L94 62 Q94 96 62 96 L-62 96 Q-94 96 -94 62Z"/></g>`));

PEOPLE.forEach((p, i) => {
  ['happy', 'neutral', 'angry', 'love'].forEach((m) => { sprites[`customer${i}_${m}`] = person(p, m); });
  ['happy', 'neutral'].forEach((m) => { sprites[`customer${i}_${m}_blink`] = person(p, m, true); });
});

// ---------- effects for animations ----------
Object.assign(sprites, {
  sparkle: svg(128, 128, '<path d="M64 6 Q70 56 122 64 Q70 72 64 122 Q58 72 6 64 Q58 56 64 6Z" fill="#fff6b8" stroke="#ffb02e" stroke-width="5" stroke-linejoin="round"/>'),
  heart: svg(128, 128, ink('<path d="M64 112 Q10 72 14 40 Q20 12 46 14 Q60 16 64 32 Q68 16 82 14 Q108 12 114 40 Q118 72 64 112Z" fill="#ff5a7a"/>', 7) + shine('M30 40 Q34 26 46 26', 7, 0.7)),
  anger: svg(128, 128, '<g fill="none" stroke="#3b1f1a" stroke-width="22" stroke-linecap="round"><path d="M44 20 Q48 44 22 48 M84 20 Q80 44 106 48 M44 108 Q48 84 22 80 M84 108 Q80 84 106 80"/></g><g fill="none" stroke="#ff4b3e" stroke-width="12" stroke-linecap="round"><path d="M44 20 Q48 44 22 48 M84 20 Q80 44 106 48 M44 108 Q48 84 22 80 M84 108 Q80 84 106 80"/></g>'),
  puff: svg(160, 128, '<g fill="#fff" fill-opacity=".9" stroke="#e8d6c4" stroke-width="4"><circle cx="50" cy="76" r="34"/><circle cx="92" cy="58" r="42"/><circle cx="122" cy="84" r="28"/></g>'),
  glow: svg(256, 256, '<defs><radialGradient id="g"><stop offset="0" stop-color="#fff6a8" stop-opacity=".95"/><stop offset=".45" stop-color="#ffd23f" stop-opacity=".55"/><stop offset="1" stop-color="#ffb02e" stop-opacity="0"/></radialGradient></defs><circle cx="128" cy="128" r="128" fill="url(#g)"/>'),
  warn: svg(256, 256, '<defs><radialGradient id="w"><stop offset="0" stop-color="#ff6a3d" stop-opacity=".8"/><stop offset=".55" stop-color="#ff3d2e" stop-opacity=".45"/><stop offset="1" stop-color="#ff3d2e" stop-opacity="0"/></radialGradient></defs><circle cx="128" cy="128" r="128" fill="url(#w)"/>'),
  spark: svg(64, 64, '<circle cx="32" cy="32" r="14" fill="#ffd23f"/><circle cx="32" cy="32" r="7" fill="#fff8d0"/>'),
});

// ---------- boosters for one shift ----------
const cookie = (x, y, s) => at(x, y, s, ink('<ellipse cx="0" cy="0" rx="46" ry="38" fill="#d9964a"/>', 7) + '<g fill="#5b2d1c"><circle cx="-18" cy="-8" r="7"/><circle cx="8" cy="-16" r="6"/><circle cx="20" cy="6" r="7"/><circle cx="-4" cy="12" r="6"/></g>' + shine('M-32 -14 Q-24 -28 -8 -30', 5));
Object.assign(sprites, {
  boost_time: svg(200, 200, ink('<circle cx="94" cy="108" r="72" fill="#fffaf0"/><path d="M78 22 L110 22 M94 22 L94 34"/><path d="M94 108 L94 66 M94 108 L124 124" stroke-width="12"/>') + ink('<circle cx="152" cy="48" r="36" fill="#4fbf53"/>', 7) + '<path d="M152 30 L152 66 M134 48 L170 48" stroke="#fff" stroke-width="12" stroke-linecap="round"/>'),
  boost_cool: svg(200, 200, ink('<rect x="22" y="62" width="156" height="120" rx="18" fill="#4a9fd8"/><rect x="14" y="44" width="172" height="34" rx="14" fill="#4b4f5c"/>') + '<g fill="#cfeeff"><circle cx="58" cy="61" r="7"/><circle cx="100" cy="61" r="7"/><circle cx="142" cy="61" r="7"/></g>' +
    `<g stroke="#fff" stroke-width="10" stroke-linecap="round" fill="none">${[0, 60, 120].map((r) => `<path transform="rotate(${r} 100 130)" d="M100 90 L100 170 M88 98 L100 108 L112 98 M88 162 L100 152 L112 162"/>`).join('')}</g>`),
  boost_cookies: svg(200, 200, shadow(100, 176, 84, 10) + ink('<ellipse cx="100" cy="142" rx="90" ry="34" fill="#f4f1ea"/>') + '<ellipse cx="100" cy="138" rx="62" ry="20" fill="#dcd5c8"/>' + cookie(66, 116, 0.95) + cookie(134, 116, 0.95) + cookie(100, 76, 1)),
});

// ---------- onion rings, taco and pizza ----------
const RING = { raw: ['#f4ecf8', '#c9a6d6'], cooked: ['#eda23a', '#c97a1e'], burnt: ['#3a3029', '#1f1a17'] };
const ring = (x, y, k, s = 1) => at(x, y, s, `<ellipse cx="0" cy="0" rx="44" ry="30" fill="none" stroke="${O}" stroke-width="30"/><ellipse cx="0" cy="0" rx="44" ry="30" fill="none" stroke="${RING[k][0]}" stroke-width="17"/><ellipse cx="0" cy="2" rx="44" ry="30" fill="none" stroke="${RING[k][1]}" stroke-width="4" stroke-dasharray="${k === 'raw' ? 'none' : '5 13'}"/>`);
const rings = (k) => ring(-42, 34, k) + ring(44, 34, k) + ring(0, -18, k, 1.05);
const onion = (x, y, s, r = 0) => at(x, y, s, ink('<path d="M0 -58 Q10 -36 34 -24 Q64 -4 50 28 Q36 50 0 50 Q-36 50 -50 28 Q-64 -4 -34 -24 Q-10 -36 0 -58Z" fill="#b86bb0"/>', 7) + '<path d="M-6 -34 Q-38 2 -14 44 M8 -34 Q38 2 14 44" fill="none" stroke="#8e4488" stroke-width="5"/>' + shine('M-36 4 Q-34 -10 -22 -16', 7), r);
const shellBack = ink('<path d="M-100 52 Q-96 -66 14 -66 Q96 -60 104 30 L96 52Z" fill="#e0a233"/>');
const shellFront = ink('<path d="M-106 60 Q-104 -38 0 -38 Q104 -38 106 60 Q0 78 -106 60Z" fill="#ffc64d"/>') + '<g fill="#d98f22"><circle cx="-56" cy="26" r="5"/><circle cx="-18" cy="4" r="5"/><circle cx="24" cy="30" r="5"/><circle cx="62" cy="14" r="5"/><circle cx="-8" cy="46" r="4"/></g>' + shine('M-84 24 Q-70 -10 -30 -22');
const HEN = { raw: ['#f6b9ae', '#fbd6ce'], cooked: ['#c9803a', '#e6a862'], burnt: ['#2e2624', '#4a403c'] };
const chicken = (k) => ink(`<path d="M-92 8 Q-86 -46 -30 -46 Q10 -52 44 -38 Q96 -22 92 18 Q84 56 24 52 Q-30 62 -64 46 Q-94 34 -92 8Z" fill="${HEN[k][0]}"/>`) + `<path d="M-68 2 Q-60 -26 -22 -28 Q16 -34 42 -22 Q70 -10 66 10 Q30 30 -18 26 Q-60 24 -68 2Z" fill="${HEN[k][1]}"/>` +
  (k === 'raw' ? '' : `<g stroke="${k === 'burnt' ? '#171211' : '#7a4216'}" stroke-width="9" stroke-linecap="round"><path d="M-46 14 L-22 -20 M-10 20 L16 -22 M28 18 L50 -10"/></g>`);
const PIE = { raw: ['#f1d9a8', '#e2473a', '#fff1c9', '#d9534a'], cooked: ['#d9924a', '#d8402f', '#ffd257', '#b52f2a'], burnt: ['#2e2624', '#3b2f2b', '#4a403c', '#1b1614'] };
const pizza = (k) => ink(`<ellipse cx="0" cy="8" rx="104" ry="84" fill="${PIE[k][0]}"/>`) + `<ellipse cx="0" cy="4" rx="86" ry="67" fill="${PIE[k][1]}"/><path d="M-76 2 Q-70 -56 -8 -60 Q68 -58 78 2 Q70 58 10 62 Q-64 60 -76 2Z" fill="${PIE[k][2]}"/>` +
  [[-38, -22], [26, -32], [50, 14], [-6, 10], [-44, 28], [18, 42]].map(([x, y]) => `<circle cx="${x}" cy="${y}" r="15" fill="${PIE[k][3]}" stroke="${O}" stroke-opacity=".5" stroke-width="3"/>`).join('') +
  (k === 'burnt' ? '' : [[-16, -40], [4, -14], [-28, 4], [36, -8], [-18, 42], [42, 36]].map(([x, y], i) => `<ellipse cx="${x}" cy="${y}" rx="9" ry="5" fill="#5fae3a" transform="rotate(${i * 50} ${x} ${y})"/>`).join(''));
const oven = svg(400, 300, shadow(200, 280, 160, 14) + ink('<path d="M40 276 L40 130 Q44 22 200 22 Q356 22 360 130 L360 276Z" fill="#c96a45"/><rect x="24" y="252" width="352" height="30" rx="12" fill="#8d98ab"/>') +
  '<g stroke="#9a4a2c" stroke-width="5" stroke-opacity=".7" fill="none"><path d="M58 96 L96 110 M104 52 L128 84 M200 26 L200 62 M296 52 L272 84 M342 96 L304 110 M44 160 L76 160 M44 208 L76 208 M324 160 L356 160 M324 208 L356 208"/></g>' +
  ink('<path d="M86 252 L86 160 Q92 72 200 72 Q308 72 314 160 L314 252Z" fill="#2a1410"/>', 7) + '<path d="M104 252 Q112 206 130 226 Q140 190 160 222 Q180 184 200 220 Q222 184 240 222 Q262 190 272 226 Q290 206 296 252Z" fill="#ff7a2f"/><path d="M130 252 Q150 220 164 240 Q184 212 202 240 Q222 212 238 240 Q254 222 270 252Z" fill="#ffd23f"/>');
Object.assign(sprites, {
  onion_raw: item(rings('raw')), onion_cooked: item(rings('cooked')), onion_burnt: item(rings('burnt')),
  dish_onionrings: item(ring(-34, -22, 'cooked', 0.95) + ring(36, -24, 'cooked', 0.95) + ring(2, -50, 'cooked', 0.9) + ink('<path d="M-86 4 Q0 34 86 4 L66 96 Q0 108 -66 96Z" fill="#3aa6a0"/>') + '<path d="M-30 20 L-24 100 M30 20 L24 100" stroke="#fff" stroke-width="13" stroke-opacity=".85"/>'),
  crate_onion: box(onion(88, 88, 0.78, -8) + onion(194, 88, 0.78, 8) + onion(141, 68, 0.84)),
  tray_onionrings: trays.tray_fries,
  shell: item(shellBack + at(6, 8, 0.96, shellFront)),
  chicken_raw: item(chicken('raw')), chicken_cooked: item(chicken('cooked')), chicken_burnt: item(chicken('burnt')),
  dish_taco: item(shellBack + at(0, -44, 0.86, lettuce(0)) + at(-34, -30, 0.36, chicken('cooked')) + at(36, -32, 0.36, chicken('cooked')) + '<g fill="#e8473f" stroke="#4a2018" stroke-width="4"><circle cx="0" cy="-48" r="13"/><circle cx="66" cy="-34" r="11"/><circle cx="-66" cy="-28" r="11"/></g>' + at(0, 10, 1, shellFront)),
  crate_shell: basket(at(92, 92, 0.56, shellFront) + at(190, 92, 0.56, shellFront) + at(140, 70, 0.6, shellFront)),
  crate_chicken: tub(at(96, 92, 0.56, chicken('raw')) + at(186, 92, 0.56, chicken('raw')) + at(140, 68, 0.6, chicken('raw')), '#e0a233'),
  tray_taco: trays.tray_burger,
  oven, pizza_raw: item(pizza('raw'), 1.05), pizza_cooked: item(pizza('cooked'), 1.05), pizza_burnt: item(pizza('burnt'), 1.05), dish_pizza: item(pizza('cooked'), 1.05),
  crate_pizza: svg(280, 220, shadow(140, 206, 118, 12) + ink('<path d="M36 70 L244 70 L262 116 L18 116Z" fill="#b87432"/>') + at(140, 82, 0.72, pizza('raw')) + ink('<rect x="14" y="112" width="252" height="100" rx="12" fill="#e8c48c"/>') + '<path d="M26 128 L254 128" stroke="#b87432" stroke-width="5" stroke-dasharray="16 10"/>'),
  tray_pizza: trays.tray_burger,
});

// ---------- the counter, seen from above ----------
// Everything here is seen from the same high angle: a flat top and a narrow front side below it.
const fade = (id, stops, dir = 'x1="0" y1="0" x2="0" y2="1"') => `<linearGradient id="${id}" ${dir}>${stops.map(([at, c, o = 1]) => `<stop offset="${at}" stop-color="${c}" stop-opacity="${o}"/>`).join('')}</linearGradient>`;
const round = (x, y, w, h, r, rest) => `<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${r}" ${rest}/>`;
const boards = (x, y, w, h, rows, dark) => [...Array(rows)].map((_, i) => { const t = h / rows, top = y + i * t; return round(x, top, w, t, 0, `fill="${i % 2 ? '#fff' : dark}" fill-opacity=".06"`) +
  `<path d="M${x} ${top + t} h${w}" stroke="${dark}" stroke-width="4" stroke-opacity=".55"/>` + [...Array(7)].map((_, k) => `<path d="M${x + (i * 190) % 330 + k * w / 7} ${top + t * (0.3 + (k % 3) * 0.2)} q${w / 40} -${t / 8} ${w / 12} 0" fill="none" stroke="${dark}" stroke-opacity=".35" stroke-width="3" stroke-linecap="round"/>`).join(''); }).join('');
const counterTop = svg(2400, 480, `<defs>${fade('ct', [[0, '#d98f4e'], [0.3, '#c67a3c'], [1, '#b0632c']])}${fade('cl', [[0, '#f0b171'], [1, '#8f4a20']])}</defs>` +
  round(0, 0, 2400, 452, 0, 'fill="url(#ct)"') + boards(0, 0, 2400, 452, 5, '#6b2f12') + round(0, 0, 2400, 10, 0, 'fill="#ffd9a3"') + round(0, 0, 2400, 4, 0, `fill="${O}" fill-opacity=".8"`) +
  round(0, 448, 2400, 32, 0, 'fill="url(#cl)"') + round(0, 448, 2400, 5, 0, 'fill="#ffe2b5"') + round(0, 475, 2400, 5, 0, `fill="${O}"`));
// The front of the counter: one cupboard door, repeated along the whole screen.
const counterFront = svg(300, 400, `<defs>${fade('cf', [[0, '#1f5f63'], [0.2, '#2c7f82'], [1, '#216569']])}</defs><rect width="300" height="400" fill="url(#cf)"/><rect width="300" height="34" fill="#0d2d30" fill-opacity=".45"/>` +
  round(18, 44, 264, 400, 16, `fill="#34959a" ${line(5, '#123f43')}`) + round(42, 70, 216, 400, 12, `fill="#287a7e" ${line(4, '#17494d')}`) + shine('M34 56 L262 56', 5, 0.35) + `<rect x="-3" width="6" height="400" fill="#123f43"/><rect x="297" width="6" height="400" fill="#123f43"/>`);
// Stretchable: the mat for finished food, and a pulled-out drawer for one ingredient.
const mat = svg(240, 240, `<defs>${fade('mt', [[0, '#35b3b8'], [1, '#1c858f']])}</defs>` + round(10, 18, 220, 216, 40, 'fill="#2a0f08" fill-opacity=".35" filter="url(#soft)"') +
  round(8, 6, 224, 222, 40, `fill="#136069" ${line(5)}`) + round(8, 6, 224, 210, 40, 'fill="#5fd0d0"') + round(17, 14, 206, 194, 33, 'fill="url(#mt)"') + shine('M50 24 L190 24', 5, 0.5));
const drawer = svg(240, 240, `<defs>${fade('dw', [[0, '#3a1d12'], [1, '#6f3d20']])}${fade('dr', [[0, '#f0b171'], [1, '#a85d2a']])}</defs>` +
  round(6, 12, 228, 222, 26, 'fill="#1a0a06" fill-opacity=".5" filter="url(#soft)"') + round(8, 6, 224, 224, 24, `fill="url(#dr)" ${line(5)}`) + round(24, 20, 192, 176, 14, `fill="url(#dw)" ${line(4)}`) + shine('M30 13 L210 13', 4, 0.6));
const plate = svg(300, 200, shadow(150, 122, 132, 62, 0.4) + `<defs>${fade('pl', [[0, '#ffffff'], [1, '#dfe4ee']])}${fade('pi', [[0, '#e3e8f1'], [1, '#ffffff']])}</defs>` +
  `<ellipse cx="150" cy="106" rx="140" ry="80" fill="#aab4c8" ${line(4, '#6b5560')}/><ellipse cx="150" cy="98" rx="140" ry="78" fill="url(#pl)"/><ellipse cx="150" cy="99" rx="102" ry="54" fill="url(#pi)" stroke="#c6cedd" stroke-width="3"/>` + shine('M34 76 Q62 38 112 28', 6, 0.95));
// Machines are sunk into the counter: a steel frame, what is inside it, and a front side with a knob.
let machines = 0;
const sunk = (inside, front) => { const id = 'm' + machines++; return svg(344, 552, `<defs>${fade(id, [[0, '#f7f9fc'], [0.5, '#c3ccdb'], [1, '#8f9bb1']])}${fade(id + 'f', [[0, '#8c98ad'], [1, '#5e6a80']])}<clipPath id="${id}c">${round(34, 34, 276, 392, 26, '')}</clipPath></defs>` +
  round(14, 22, 316, 522, 36, 'fill="#2a0f08" fill-opacity=".4" filter="url(#soft)"') + round(8, 8, 328, 528, 34, `fill="url(#${id}f)" ${line(6)}`) + round(11, 11, 322, 444, 32, `fill="url(#${id})"`) + round(30, 30, 284, 400, 30, `fill="#241519" ${line(4, '#3b2a30')}`) +
  `<g clip-path="url(#${id}c)">${inside}</g>` + round(34, 34, 276, 26, 12, 'fill="#000" fill-opacity=".28"') + shine('M44 19 L300 19', 5, 0.9) + front + '<path d="M14 456 L330 456" stroke="#4d586d" stroke-width="4"/>'); };
const knob = (x) => `<circle cx="${x}" cy="498" r="24" fill="#2f3644" ${line(5)}/><circle cx="${x}" cy="494" r="18" fill="#4d586d"/><path d="M${x} 494 L${x + 8} 479" ${line(6, '#ffb02e')}/>`;
const embers = [[70, 110, 60], [180, 70, 70], [270, 150, 64], [110, 230, 76], [230, 260, 80], [80, 350, 66], [190, 380, 74], [290, 350, 60]].map(([x, y, r]) => `<circle cx="${x}" cy="${y}" r="${r}" fill="url(#em)"/>`).join('');
const topGrill = sunk(`<defs><radialGradient id="em"><stop offset="0" stop-color="#ffc24a"/><stop offset=".35" stop-color="#ff6a1f" stop-opacity=".85"/><stop offset="1" stop-color="#8a1f0c" stop-opacity="0"/></radialGradient></defs><rect x="34" y="34" width="276" height="392" fill="#4a130c"/>${embers}` +
  [...Array(9)].map((_, i) => `<rect x="${42 + i * 30}" y="30" width="15" height="400" rx="7" fill="#1f1a20"/><rect x="${45 + i * 30}" y="30" width="5" height="400" rx="2" fill="#a9b2c4" fill-opacity=".75"/>`).join('') + [110, 346].map((y) => `<rect x="30" y="${y}" width="284" height="13" rx="6" fill="#1f1a20"/><rect x="30" y="${y + 2}" width="284" height="4" rx="2" fill="#a9b2c4" fill-opacity=".7"/>`).join(''), knob(80) + knob(264));
const oilBubbles = [...Array(34)].map((_, i) => [48 + (i * 83) % 250, 66 + (i * 137) % 340, 5 + (i * 7) % 11]).map(([x, y, r]) => `<circle cx="${x}" cy="${y}" r="${r}" fill="#ffe9a0" fill-opacity=".65" stroke="#e08a14" stroke-width="2.5"/><circle cx="${x - r / 3}" cy="${y - r / 3}" r="${r / 3.5}" fill="#fff"/>`).join('');
const topFryer = sunk(`<defs><radialGradient id="oil" cx=".5" cy=".45" r=".7"><stop offset="0" stop-color="#ffd35a"/><stop offset=".6" stop-color="#f5a21f"/><stop offset="1" stop-color="#b8620c"/></radialGradient></defs><rect x="34" y="34" width="276" height="392" fill="url(#oil)"/>${oilBubbles}` +
  `<g stroke="#79859b" stroke-width="4" stroke-opacity=".5" fill="none">${[...Array(8)].map((_, i) => `<path d="M${62 + i * 32} 56 L${62 + i * 32} 404"/>`).join('')}${[...Array(11)].map((_, i) => `<path d="M54 ${66 + i * 33} L290 ${66 + i * 33}"/>`).join('')}</g><rect x="50" y="52" width="244" height="356" rx="20" fill="none" stroke="#5c6579" stroke-width="13"/><rect x="50" y="50" width="244" height="356" rx="20" fill="none" stroke="#dfe6f0" stroke-width="6"/>`,
  knob(80) + '<circle cx="250" cy="496" r="12" fill="#5fe07a" stroke="#4a2018" stroke-width="4"/><circle cx="286" cy="496" r="12" fill="#e2493f" stroke="#4a2018" stroke-width="4"/>');
const hearth = [...Array(9)].map((_, r) => [...Array(5)].map((_, c) => `<rect x="${10 + c * 74 + (r % 2) * -36}" y="${34 + r * 45}" width="68" height="39" rx="6" fill="${['#b9583a', '#a64b30', '#c4654a'][(r * 2 + c) % 3]}"/>`).join('')).join('');
const fire = [...Array(14)].map((_, i) => { const a = (i / 14) * 360; return `<g transform="translate(172 232) rotate(${a})"><path d="M-20 -126 Q-26 -152 0 -176 Q26 -152 20 -126Z" fill="#ff7a1f"/><path d="M-10 -126 Q-13 -142 0 -156 Q13 -142 10 -126Z" fill="#ffd257"/></g>`; }).join('');
const topOven = sunk(`<rect x="34" y="34" width="276" height="392" fill="#6d2f1d"/>${hearth}${fire}<circle cx="172" cy="236" r="130" fill="#8f877c" stroke="#4a3a34" stroke-width="6"/><circle cx="172" cy="230" r="126" fill="#d9d0c0"/><circle cx="172" cy="230" r="104" fill="none" stroke="#b5aa98" stroke-width="4"/>`, knob(172));
Object.assign(sprites, { counter_top: counterTop, counter_front: counterFront, panel_mat: mat, panel_drawer: drawer, plate, top_grill: topGrill, top_fryer: topFryer, top_oven: topOven,
  top_blender: svg(240, 460, at(120, 330, 0.9, `<g transform="translate(-200 -220)">${sprites.blender.svg.replace(/^<svg[^>]*>|<\/svg>$/g, '')}</g>`)) });

// Things lying on the counter where there is room.
const soft = (x, y, w, h, r) => round(x, y, w, h, r, 'fill="#2a0f08" fill-opacity=".4" filter="url(#soft)"');
const slice = (x, y, r) => `<circle cx="${x}" cy="${y}" r="${r}" fill="#e2403a" ${line(5)}/><circle cx="${x}" cy="${y}" r="${r * 0.78}" fill="#ff7a5c"/>` + [0, 72, 144, 216, 288].map((a) => `<ellipse cx="${x}" cy="${y - r * 0.45}" rx="${r * 0.15}" ry="${r * 0.24}" fill="#ffd98a" transform="rotate(${a} ${x} ${y})"/>`).join('');
const bottle = (x, color, light) => `<ellipse cx="${x}" cy="262" rx="46" ry="18" fill="#2a0f08" fill-opacity=".4" filter="url(#soft)"/>` + ink(`<path d="M${x - 14} 70 L${x - 6} 18 Q${x} 8 ${x + 6} 18 L${x + 14} 70Z" fill="${light}"/><rect x="${x - 24}" y="66" width="48" height="26" rx="9" fill="${light}"/><path d="M${x - 30} 92 L${x + 30} 92 Q${x + 42} 110 ${x + 42} 140 L${x + 38} 244 Q${x + 36} 260 ${x + 18} 260 L${x - 18} 260 Q${x - 36} 260 ${x - 38} 244 L${x - 42} 140 Q${x - 42} 110 ${x - 30} 92Z" fill="${color}"/>`, 5);
Object.assign(sprites, {
  prop_board: svg(300, 420, soft(26, 34, 254, 376, 34) + ink(`<path d="M50 70 L110 70 Q120 14 150 14 Q180 14 190 70 L250 70 Q276 70 276 98 L276 374 Q276 402 248 402 L52 402 Q24 402 24 374 L24 98 Q24 70 50 70Z" fill="#f3c88a"/>`, 6) + '<circle cx="150" cy="46" r="12" fill="#8f4a20"/>' +
    [130, 200, 270, 340].map((y) => `<path d="M44 ${y} q100 -12 210 0" fill="none" stroke="#c98c4a" stroke-width="4" stroke-opacity=".7"/>`).join('') + slice(92, 160, 42) + slice(150, 218, 42) + slice(94, 284, 42) +
    ink('<path d="M208 110 Q250 130 244 260 L206 260Z" fill="#dfe6f0"/><rect x="204" y="258" width="38" height="116" rx="14" fill="#5a3524"/>', 5)),
  prop_towel: svg(220, 420, soft(22, 26, 184, 384, 14) + ink('<path d="M18 22 Q110 8 202 22 L206 398 Q110 412 14 398Z" fill="#fff6e6"/>', 6) + [44, 96, 148].map((x) => `<path d="M${x} 18 Q${x - 6} 210 ${x} 404 L${x + 26} 404 Q${x + 20} 210 ${x + 26} 16Z" fill="#e2564a" fill-opacity=".9"/>`).join('') +
    [...Array(12)].map((_, i) => `<path d="M${24 + i * 15.6} 402 l0 14" ${line(4, '#c9b08c')}/>`).join('') + shine('M34 40 L34 180', 7, 0.5)),
  prop_sauces: svg(300, 300, bottle(62, '#d93a30', '#ff8d7a') + bottle(238, '#f0b020', '#ffe08a') + at(0, 22, 1, bottle(150, '#fff4e0', '#ffffff'))),
});

// ---------- drinks: the cups stand where they are filled ----------
const grate = (y, h) => ink(`<path d="M30 ${y} L510 ${y} L532 ${y + h - 26} Q534 ${y + h} 508 ${y + h} L32 ${y + h} Q6 ${y + h} 8 ${y + h - 26}Z" fill="#aeb9cb"/>`, 6) + [...Array(13)].map((_, i) => `<path d="M${62 + i * 34.6} ${y + 12} L${52 + i * 36.4} ${y + h - 34}" ${line(8, '#515c71')}/>`).join('');
const tap = (x) => ink(`<rect x="${x - 34}" y="250" width="68" height="52" rx="14" fill="#c3ccdb"/><path d="M${x - 18} 300 L${x + 18} 300 L${x + 12} 350 L${x - 12} 350Z" fill="#8f9bb1"/><rect x="${x - 12}" y="196" width="24" height="62" rx="12" fill="#2f3644"/>`, 5);
Object.assign(sprites, {
  top_cola: svg(540, 690, soft(20, 40, 500, 640, 40) + `<defs>${fade('co', [[0, '#f0594b'], [1, '#b92a24']])}${fade('cb', [[0, '#3a1518'], [1, '#6a2a2a']])}</defs>` + round(38, 250, 464, 340, 10, `fill="url(#cb)" ${line(6)}`) +
    round(16, 16, 508, 270, 46, `fill="url(#co)" ${line(7)}`) + round(38, 34, 464, 96, 34, 'fill="#ff9384" fill-opacity=".55"') + ink('<path d="M236 70 L304 70 L294 172 Q270 180 246 172Z" fill="#fff6e6"/>', 5) + '<path d="M239 104 L301 104 L297 140 L243 140Z" fill="#e2403a"/><path d="M272 70 L286 34 L306 30" fill="none" stroke="#fff6e6" stroke-width="9" stroke-linecap="round"/>' +
    [90, 270, 450].map(tap).join('') + grate(560, 110) + shine('M60 38 L300 38', 9, 0.6)),
  drip_tray: svg(540, 150, soft(16, 30, 508, 110, 24) + grate(14, 124)),
});

// An empty cup and what is poured into it. Same outline as the finished drink, which takes their place when the cup is full.
const cupShape = (top, l, r, bl, br) => `M${l} ${top} L${r} ${top} L${br} 238 Q128 254 ${bl} 238Z`;
const emptyCup = (top, ...x) => svg(256, 256, `<path d="${cupShape(top, ...x)}" fill="#eef7ff" fill-opacity=".28" ${line(6)}/><ellipse cx="128" cy="${top}" rx="${(x[1] - x[0]) / 2}" ry="13" fill="#fff" fill-opacity=".35" ${line(6)}/>` + shine(`M${x[0] + 22} ${top + 34} L${x[2] + 14} 214`, 9, 0.75));
const liquid = (top, color, light, ...x) => svg(256, 256, `<path d="${cupShape(top, ...x)}" fill="${color}"/><path d="M${x[1] - 40} ${top} L${x[1] - 14} ${top} L${x[3] - 12} 240 L${x[3] - 30} 242Z" fill="${light}" fill-opacity=".5"/>`);
Object.assign(sprites, { cup_cola: emptyCup(96, 68, 188, 92, 166), fill_cola: liquid(96, '#5a2412', '#a5562c', 68, 188, 92, 166),
  cup_smoothie: emptyCup(80, 70, 186, 88, 170), fill_smoothie: liquid(80, '#f4827c', '#ffc2b4', 70, 186, 88, 170) });

// ---------- the café behind the counter ----------
// The counter hides everything below y = 687.
const pane = (x) => round(x, 150, 400, 330, 22, `fill="url(#sky)" ${line(14, '#7a421d')}`) + `<g clip-path="inset(0)">` + `<ellipse cx="${x + 90}" cy="470" rx="80" ry="66" fill="#79b36a"/><ellipse cx="${x + 220}" cy="486" rx="100" ry="76" fill="#5f9d5c"/><ellipse cx="${x + 330}" cy="470" rx="62" ry="58" fill="#79b36a"/></g>` +
  `<path d="M${x + 200} 152 L${x + 200} 478 M${x + 4} 290 L${x + 396} 290" ${line(12, '#8f4f24')}/>` + round(x - 24, 474, 448, 30, 8, `fill="#a8622f" ${line(5, '#6b3416')}`) + shine(`M${x + 40} 250 L${x + 100} 180`, 12, 0.6) + shine(`M${x + 244} 250 L${x + 290} 196`, 9, 0.5);
const lampAt = (x) => `<path d="M${x} 0 L${x} 120" stroke="#3b1f1a" stroke-width="7"/><circle cx="${x}" cy="200" r="190" fill="url(#shine)"/><path d="M${x - 74} 190 Q${x - 66} 118 ${x} 114 Q${x + 66} 118 ${x + 74} 190Z" fill="#d8483c" ${line(6)}/><ellipse cx="${x}" cy="192" rx="60" ry="14" fill="#fff0b8"/>`;
const chair = (x, side) => `<path d="M${x} 500 L${x} 690 M${x} 600 L${x + 70 * side} 600 L${x + 70 * side} 690" fill="none" ${line(18, '#6b3416')}/>` + round(x - 14 - (side < 0 ? 4 : 0), 490, 32, 100, 14, `fill="#d8483c" ${line(5, '#5a2a14')}`) + round(Math.min(x, x + 76 * side), 586, 76, 24, 10, `fill="#d8483c" ${line(5, '#5a2a14')}`);
const table = (x) => chair(x - 190, 1) + chair(x + 190, -1) + `<path d="M${x} 560 L${x} 690" ${line(22, '#5a2a14')}/><ellipse cx="${x}" cy="556" rx="136" ry="30" fill="#8f4a20"/><ellipse cx="${x}" cy="546" rx="136" ry="30" fill="#d98f4e" ${line(5, '#5a2a14')}/>` +
  `<path d="M${x - 16} 540 L${x - 12} 502 L${x + 12} 502 L${x + 16} 540Z" fill="#fff6e6" ${line(4)}/><path d="M${x} 502 Q${x - 26} 480 ${x - 8} 462 M${x} 502 Q${x + 28} 484 ${x + 16} 458" fill="none" ${line(7, '#5f9d5c')}/><circle cx="${x - 8}" cy="460" r="13" fill="#ffc62e"/><circle cx="${x + 16}" cy="454" r="13" fill="#ff8d7a"/>`;
const picture = (name, x, y, size) => `<svg x="${x}" y="${y}" width="${size}" height="${size}" viewBox="0 0 256 256">${sprites[name].svg.replace(/^<svg[^>]*>|<\/svg>$/g, '')}</svg>`;
const menuBoard = round(930, 150, 540, 300, 20, `fill="#8f4a20" ${line(6)}`) + round(952, 172, 496, 256, 12, 'fill="#2d3b3a"') + ['dish_burger', 'dish_pizza', 'dish_hotdog'].map((n, i) => picture(n, 966 + i * 160, 186, 146) + `<path d="M${990 + i * 160} 356 h98 M${1004 + i * 160} 384 h70" ${line(9, i === 1 ? '#ffd98a' : '#e9f3ee')} stroke-opacity=".75"/>`).join('');
sprites.background = svg(2400, 1350, `<defs>${fade('wall', [[0, '#f7d9a8'], [1, '#f2bf83']])}${fade('sky', [[0, '#9fdcf2'], [1, '#e6f7ef']])}${fade('panel', [[0, '#34898b'], [1, '#22676a']])}${fade('floor', [[0, '#e9c79a'], [1, '#c99660']])}` +
  '<radialGradient id="shine"><stop offset="0" stop-color="#fff0b0" stop-opacity=".7"/><stop offset="1" stop-color="#fff0b0" stop-opacity="0"/></radialGradient><filter id="far" x="0" y="0" width="1" height="1"><feGaussianBlur stdDeviation="2.2"/></filter></defs><g filter="url(#far)">' +
  '<rect width="2400" height="1350" fill="url(#wall)"/>' +
  [...Array(24)].map((_, i) => `<rect x="${i * 100}" width="50" height="500" fill="#fff" fill-opacity=".13"/>`).join('') + pane(60) + pane(490) + pane(1510) + pane(1940) + round(0, 500, 2400, 130, 0, 'fill="url(#panel)"') + [...Array(24)].map((_, i) => round(i * 100 + 10, 518, 80, 94, 8, 'fill="#fff" fill-opacity=".09"')).join('') +
  round(0, 492, 2400, 16, 0, 'fill="#a8622f"') + round(0, 624, 2400, 800, 0, 'fill="url(#floor)"') + [...Array(26)].map((_, i) => `<path d="M${1200 + (i - 12.5) * 100} 624 L${1200 + (i - 12.5) * 190} 1000" stroke="#b07c48" stroke-width="5" stroke-opacity=".6"/>`).join('') + '<path d="M0 655 h2400" stroke="#b07c48" stroke-width="4" stroke-opacity=".6"/>' +
  menuBoard + table(270) + table(830) + table(1570) + table(2130) + [270, 830, 1570, 2130].map(lampAt).join('') + '</g>' +
  `<svg y="687" width="2400" height="462" viewBox="0 0 2400 480" preserveAspectRatio="none">${counterTop.svg}</svg>` + [...Array(8)].map((_, i) => `<svg x="${i * 300}" y="1149" width="300" height="400">${counterFront.svg}</svg>`).join(''));
// The wooden beam along the ceiling, behind the bar at the top.
sprites.beam = svg(300, 120, `<defs>${fade('bm', [[0, '#8f4a20'], [0.7, '#7a3b18'], [1, '#5a2a14']])}</defs><rect width="300" height="104" fill="url(#bm)"/>` + boards(0, 0, 300, 100, 2, '#3b1a0c') + `<rect y="98" width="300" height="10" fill="#f0b171"/><rect y="106" width="300" height="5" fill="${O}"/><rect y="111" width="300" height="9" fill="#2a0f08" fill-opacity=".3"/>`);

for (const name of Object.keys(sprites)) if (name.startsWith('tray_') || name === 'panel_steel') delete sprites[name]; // the counter used to have a box for everything
