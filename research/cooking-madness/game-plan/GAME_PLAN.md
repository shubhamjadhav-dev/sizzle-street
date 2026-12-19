# Sizzle Street: master game plan

**Read this first in every session about what to build next.** It saves repeating the research.
Status: proposal of 2026-12-19, based on the case study in `../case-study/`. Order of authority: `CONSTITUTION.md` → `RULES.md` → `PRD.md` → this plan.
A step is only built after its use case is in `PRD.md`, and real choices go to `DECISIONS.md`.
Numbers marked **(start)** are first guesses. `FairPlayTests` and real players decide the final ones.

## 1. Goal
A cooking game as good to play and look at as Cooking Madness, with our own name, people, food art and places, and **fairer**.

| We copy the idea (game rules) | We never copy | We do better |
|---|---|---|
| tap only, toppings, combo, visible upgrades, a new thing every few rounds, restaurants, events | names, pictures, characters, music, texts, level lists, screen art | no energy, no forced ads, no paying to continue, no lost progress |

**Fixed decisions:** open 90-second shifts, no numbered levels (D-016). Three optional goals (D-018 and UC-13). Reward ads only. Diamonds sell speed and looks, never access. Works offline. The owner makes the pictures (Constitution Art. 8).

## 2. Where we stand

| Area | Now | Gap | Phase |
|---|---|---|---|
| Kitchen art, food, machines | painted | small: room a bit sharp, food a bit small | G |
| Dishes | 8, no toppings | **large** | B1 |
| Machine growth | speed only | **large**: must be seen | B2 |
| Pace | 0.1–0.2 dishes/s | **large**: theirs about 0.5 in timed goals | B3 |
| Combo | number, max bonus 5 | medium: no visible timer | B4 |
| First start | menu → Play → tutorial | medium | C1 |
| Home | cards on a background | **large** | C2 |
| Upgrade screen | list | medium | C3 |
| Restaurants | 1 | **large** | D |
| Daily gift, 3 tasks | done | – | – |
| Weekly goals, events, recipe book, achievements | none | medium | E, F |
| Mascot | none | medium | C4 |
| Income code | switched off | before release | H |

## 3. Order of work

| Phase | Result for the player | Needs pictures? | Done when |
|---|---|---|---|
| **A** Finish now | all painted pictures, test version v0.2.0 | no | on the phone, shared with testers |
| **B** Deeper cooking | toppings, growing machines, more customers, combo bar | 6–10 small | play-through passes; a calm player still gets all stars in 60% of shifts |
| **C** New front door | cook at once, street home, shelf, mascot | 4 large | a new player cooks within 10 s of the first start |
| **D** Second restaurant | new room, menu and machines from a table | one full set | a third one needs no new rule code |
| **E** Collecting | recipe book, achievements, special customers | few | every served dish counts towards something |
| **F** Events | weekly goals, a seasonal event by date | one set per event | works offline, nothing is lost |
| **G** Polish | sound, movement, notifications if allowed | few | checklist in section 10 |
| **H** Store release | reward ads, diamond packs, store page | store pictures | section 11 |

Why this order: B makes one shift fun. Without that, more restaurants only repeat a thin game.
Closed test with about 20 people after B and again after D.

## 4. Phase B: deeper cooking

### B1 Toppings
- Some customers want a topping on a dish, e.g. burger + cheese. Plain dishes stay possible.
- One tap on a topping tray puts it on the first plate whose dish is **wanted with that topping** and lacks it. If no waiting order needs it, nothing happens and nothing is wasted.
- Serving: a plate only fits an order with the same toppings. Wrong plate → a small "not this one" reaction, no loss (result value, not an exception).
- Coins: basic price + price of each topping. Topping coins count as experience, like dishes.

| Topping (start) | Dish | Coins | Opens at chef level |
|---|---|---|---|
| Cheese | burger | +3 | 2 |
| Ketchup | fries | +2 | 4 |
| Mustard | hot dog | +2 | 5 |
| Lettuce | burger | +3 | 6 |
| Salsa | taco | +3 | 11 |
| Basil | pizza | +4 | 14 |

- At most 2 toppings per dish and 4 topping trays on the counter. Chance of a topping 30% when new → 60% (start).
- Core: `Topping`, toppings inside an order line, plate state with toppings, topping unlock list. **Old saves** must load without them.
- Tests first: right plate chosen; nothing wasted; wrong toppings rejected; price and experience; unlock; seeded orders repeatable; save with and without toppings.
- Watch out: our burger picture already shows cheese and lettuce. The plain burger needs a picture **without** them.

### B2 Machines that visibly grow
- Every machine has 3 steps: 1 → 2 → 3 pieces at once. Each piece has its own timer and ring.
- Grills: today 2 machines with 1 place each. New: each can have up to 3 places.
- Steps cost (start): 2 pieces 150 coins, 3 pieces 600. The +10% speed levels stay a separate purchase.
- Counter plates: start with 2 per dish, buy the third. **Existing players keep 3** and lose nothing.
- Needs the stations to hold several slots in the core. This is the largest rule change: do it alone, before B3.

### B3 Pace
Only after B1 and B2, in small steps, measured with `FairPlayTests`:

| Value | Now | Target (start) |
|---|---|---|
| Customers at once | 3 | 4 from chef level 6 |
| Shortest gap between customers | 5 s | 3 s from level 8 |
| Dishes per second, calm player | 0.1–0.2 | 0.3 |
| Patience | 25 s + 5 s per extra dish | unchanged; it is our fair side |
| Dish goal | 9–17 | 12–28 |
| Cooking times | as in the recipes | about a quarter shorter if food blocks the fun |

The difficulty moves in **waves**: after each new food the next 2 shifts are a little calmer.

### B4 Combo bar and likes
- Bar with 5 parts and a visible timer (start 4 s). Full bar = bonus coins and a short glow, then it starts again.
- A customer served with more than half of their patience left gives a heart. New goal type "get 8 hearts".
- One extra rule per shift at most (nothing burnt / nobody leaves). Already true, keep it.

## 5. Phase C: new front door
- **C1 First start:** the app opens straight in the practice kitchen. Home appears after the first win. Daily gift, boosters, tasks and shop stay hidden until chef levels 2–3.
- **C2 Home is a street.** One painted street, scrolled sideways, with one building per restaurant; closed ones show what is needed to open them. This makes the name fit: every place on Sizzle Street is yours. Tap a building → card with goals, boosters and a big green Play. Top: coins, diamonds, chef level. Bottom right: tasks, recipe book, settings, shop. At most two badges.
- **C3 Upgrade shelf:** real things on a shelf with price and step dots, one "Best buy" ribbon (cheapest one that helps the food sold now), closed box for locked ones. Preview "1 → 2 pieces".
- **C4 Mascot:** an own character, *not* a man with moustache and chef hat. Idea: **Ember**, a small friendly chilli with a headscarf and tongs. Used for goals, wins and tips.
- **C5 Win screen:** ribbon, confetti, mascot, coins counting up, next unlock bar.

## 6. Phase D: restaurants from a table
One entry holds: id, name, room picture, counter colours, dishes, toppings, machines, prices, tips, opening rule, coin factor. **Rules must not contain the name of a restaurant.**

| # | Place (working name) | Dishes (start) | Toppings | Opens at (start) |
|---|---|---|---|---|
| 1 | Corner Café (today) | burger, fries, hot dog, cola, smoothie, onion rings, taco, pizza | see B1 | start |
| 2 | Masala Corner | dosa, samosa, pav bhaji, chai | chutney, butter, onion | 40 stars + level 8 |
| 3 | Morning Crust | pancakes, croissant, egg pan, coffee | berries, syrup, bacon | 100 stars |
| 4 | Tide & Rice | sushi roll, shrimp pan, rice bowl, iced tea | lemon, seaweed, sauce | 180 stars |
| 5 | Fuego Cantina | burrito, nachos, grilled corn, lime drink | salsa, cheese, chilli | 280 stars |
| 6 | Sweet Tooth Parlour | waffle, ice cream, doughnut, shake | sprinkles, cream, fruit | 400 stars |

- India is their largest market and the owner knows the food, so number 2 is Indian food.
- Coins and chef level are shared. Upgrades belong to one place. All upgrades of place 2 cost about 2–3 times those of place 1 and its dishes pay about 1.5 times (theirs: 4.6 times the cost for the same pay, which feels like a wall).
- Opening never needs diamonds. `FairPlayTests` gets a check for each place: can be opened and fully upgraded by playing only.
- About 9–15 items per place, one new thing every 2–3 shifts.
- Open question: taco and pizza could move to other places later. Never take them from players who have them.

## 7. Phase E: collecting
- **Recipe book:** a page for each dish with picture, one own sentence, and times served (10 / 50 / 200 → 1 / 2 / 3 diamonds).
- **Achievements:** about 20 with bronze, silver and gold (dishes, combos, perfect shifts, days played).
- **Special customers:** 6 regulars with a favourite dish and a small story; serving the favourite fills a friendship bar.

## 8. Phase F: events
- **Weekly goals:** 5 of them, longer than daily ones, 10 diamonds for all. No streak that can break.
- **Seasonal event:** chosen by date inside the app (no server). 10 days, own colours, 2 event dishes, 10 steps with gifts. Progress never falls back. Comes back next year, and the fact is shown, so nobody must hurry.
- Calendar idea: January kites, March colours, May street-food week, August monsoon snacks, October lights, December winter market.
- Pass: **owner decides.** Only looks and extras, about ₹199, no countdown pressure.
- Not planned: ranking lists and teams. They need a server, accounts and privacy work (Constitution Art. 6).

## 9. Economy check
| Rule | Value |
|---|---|
| Income per calm shift at level 1 / 10 | measure again after B |
| First upgrade | within the first 2 shifts |
| Waiting time for the next purchase | 1–3 shifts in place 1, at most 6 later |
| Diamonds from playing | about 19 a week today; book and weekly goals add about 10 |
| Elite upgrade 80 diamonds | about every 3 weeks without paying |
| Nothing is sold right after a missed goal | always |

## 10. Phase G: polish
- [ ] Room slightly blurred and lighter; food about 15% bigger on plates
- [ ] Squash on tap, shine when ready, coins fly, customer smiles
- [ ] (Postponed by the owner; ask before starting) Sound layers: sizzle while cooking, rising combo notes, calm kitchen music, win tune
- [ ] Customers: 6 → 12 people, happy / waiting / annoyed poses
- [ ] Notifications only after asking, one a day at most
- [ ] Languages: English, Hindi, then Indonesian and Portuguese (their largest countries)
- [ ] Reduced motion and colour-safe signs

## 11. Phase H: store release
- [ ] Check that the name is free: stores, web address, trade marks (India, EU, US)
- [ ] Google's Gemini terms for paid games; answer the AI-content question truthfully
- [ ] Privacy text, data-safety form, age rating, ad consent
- [ ] Turn reward ads and diamond packs back on (D-015); test purchase and refund
- [ ] Signing key only in CI secrets, plus a backup kept by the owner
- [ ] 5 store pictures with one promise each, icon, short video
- [ ] Closed test as Google Play asks for new personal accounts; check the current rule first

**Targets:** day 1 ≥ 35%, day 7 ≥ 8%, session 3–5 min, 99.5% without crashes. Middle of the market: 22% and just under 4%. Measuring this needs opt-in statistics and a decision first; Play Console gives basic numbers without code.
**Be realistic:** their size comes from eight years, a team and advertising. Our chance is a fair, offline game with places others do not have. First goal: 1,000 players who come back.

## 12. Pictures the owner will need to make
Asked for only when a phase starts, with exact prompts and sizes. Nothing is needed for phase A.

| Phase | Pictures |
|---|---|
| B | plain burger; toppings: cheese, lettuce, ketchup, mustard, salsa, basil (tray and on the dish) |
| B2 | none at first: the same food is drawn 2–3 times on the machine |
| C | street, café building, shelf, mascot (4 poses) |
| D | per place: building, room, counter, 3–4 machines, 4 dishes raw/ready/burnt, 3 toppings, trays |
| E | 6 regular customers |
| F | per event: background, 2 dishes, badge |
| H | icon, store pictures |

## 13. Decisions for the owner
1. Start with phase B (recommended) or with the new home screen (C)?
2. Is the **street of restaurants** right as home screen, and Indian food as second place?
3. Mascot: chilli "Ember" or another idea?
4. Seasonal pass: yes or no? (Only needed at phase F.)

## 14. Progress
Update this table in the same pull request as the work.

| Step | State |
|---|---|
| Daily gift and tasks, café, painted kitchen | done (merged) |
| A: oven, drip tray, smoothie pictures | done (merged, PR #15) |
| A: release v0.2.0 | open |
| B1 … H | not started |
