# PRD — Sizzle Street (working title)

An original, casual **time-management cooking game** for Android and iOS, built with Unity and C#.
It belongs to the same genre as games like Cooking Madness, but uses its own name, art, recipes and levels.

## 1. Problem

Mobile players want short, satisfying sessions (2–3 minutes) that test speed and planning.
Many cooking games in this genre lean on aggressive ads, energy timers and pay-to-win boosters,
so players churn when they hit a paywall instead of a skill wall.

**Our bet:** a fair cooking game where every level is beatable with skill alone,
progression comes from coins earned in play, and failure is always explained (burnt food, full trays, impatient customer).

## 2. Users

| Persona | Who | What they need |
|---|---|---|
| **Commuter Casey** | Adult, plays 5–10 min on a bus or in a queue, one hand on the phone | Levels under 3 minutes, can pause at any time, works offline |
| **Completionist Priya** | Plays daily, chases 3 stars on every level | Clear star rules, upgrades that make a visible difference |
| **New player Leo** | First time playing a cooking game | Gentle first levels, clear feedback when something goes wrong |

## 3. Features (MVP)

1. **Cooking stations with timers** — put an ingredient on a station (grill, fryer, pot); it moves from *cooking* → *ready* → *burnt*. Collecting at the right time is the core skill.
2. **Customer orders and serving** — customers order one to three dishes and can be given them one at a time. Each kind of dish has its own place on the counter. Each customer has a patience timer.
3. **Coins, tips and combos** — each correct serve pays the recipe price plus a tip that grows with remaining patience. Consecutive correct serves build a combo bonus; a lost customer resets it.
4. **Levels with goals and stars** — each level has a time limit and a coin goal. Reaching the goal wins (1 star); 1.5× goal = 2 stars; 2× goal = 3 stars.
5. **Kitchen upgrades** — spend coins between levels on upgrades (faster stove, comfier chairs = more patience). Purchases fail cleanly if the player can't afford them or the upgrade is maxed.

### Planned after the MVP: earning money (D-008)

Rewarded ads, a one-time "Remove Ads" purchase, coin packs and cosmetics. Every level stays winnable without paying (Constitution Art. 1).
Use cases and error flows (payment cancelled, purchase already owned, ad not available) are written here before any of this is built.

## 4. Non-goals for the MVP

- No online multiplayer, accounts or cloud save (offline-first).
- No energy/lives system.
- No real-money purchases in the MVP itself; they come right after it (see D-008).

## 5. Success metrics

- Day-1 retention ≥ 35% in a closed test.
- Median level length 90–180 s.
- Crash-free sessions ≥ 99.5%.
- Every game rule in `SizzleStreet.Core` covered by an automated test.

## 6. Use cases

Each use case has a main flow and at least one error flow. Every flow maps to tests in
`tests/SizzleStreet.Core.Tests`.

### UC-1: Cook an ingredient at a station
**Actor:** Player · **Precondition:** level in progress, station empty.

Main flow:
1. Player drops a raw ingredient on an empty station.
2. Station starts cooking; progress bar fills over the cook time.
3. When cook time is reached the station shows *Ready*.
4. Player taps the station and receives the cooked item.

**Error flow E1 — station busy:** in step 1 the station already holds an item → the start is rejected with `StationBusy`; the existing item is untouched.
**Error flow E2 — food burnt:** the player waits too long after step 3 → station becomes *Burnt*; collecting returns `Burnt` and gives nothing; the player must discard it to free the station.

### UC-2: Serve a customer, dish by dish
**Actor:** Player · **Precondition:** a customer is waiting; they ordered one to three dishes.

Main flow:
1. Every kind of dish has its own places: burger trays, hot dog trays and fries stands. Cooked food and buns go to a free place of their own kind by themselves, in any order.
2. When a dish is finished, the player taps it. It goes to the waiting customer who ordered it and has the least patience left. Tapping a customer instead hands over every finished dish they still want.
3. The customer pays for each dish at once (price + patience tip + combo bonus) and it is ticked off; the rest of the order stays open.
4. After the last dish the customer leaves happy.

**Error flow E1 — nobody ordered it:** rejected with `NobodyWants`; the dish stays in its place and nothing is lost.
**Error flow E2 — customer already gone:** rejected with `CustomerGone`. Dishes they already received stay paid, but the combo resets.
**Error flow E3 — no free place:** the food stays where it is (on the grill it can still burn) and the player is told which places are full.
**Error flow E4 — dish not finished:** rejected with `NotFinished`; the player is told what is missing.

### UC-3: Buy a kitchen upgrade
**Actor:** Player · **Precondition:** player is in the upgrade shop between levels.

Main flow:
1. Player selects an upgrade.
2. System checks the next level's cost against the wallet.
3. Coins are deducted and the upgrade level increases; its effect applies in the next level.

**Error flow E1 — not enough coins:** the purchase is rejected with `InsufficientCoins`; wallet and upgrade level are unchanged.
**Error flow E2 — already maxed:** rejected with `MaxLevelReached`.

### UC-4: Finish a level
**Actor:** System · **Precondition:** level in progress.

Main flow:
1. The level timer counts down while the player serves customers.
2. When time runs out, earned coins are compared with the goal.
3. Goal reached → level *Won* with 1–3 stars.

**Error flow E1 — goal missed:** earned coins < goal → level *Lost*, 0 stars. Further serves are rejected with `LevelOver`.

### UC-5: Keep progress between sessions
**Actor:** System · **Precondition:** the player has finished a level or bought an upgrade before.

Main flow:
1. After every finished level and every purchase, the game saves the next level, coins and upgrade levels on the device.
2. The player closes the game and opens it again later.
3. The game loads the save and the shop shows the same coins, upgrades and next level.

A level that is still being played is not saved; leaving mid-level only loses that level.

**Error flow E1 — save damaged:** the file was cut off or changed → the previous save (backup) is used and the player is told.
**Error flow E2 — save and backup both damaged:** the game starts from level 1 and says so; it never crashes.
**Error flow E3 — save from a newer version:** the file is left untouched, nothing is saved in this session, and the player is asked to update the game.
**Error flow E4 — saving fails (e.g. storage full):** the player is told; play continues.

### UC-6: Learn the game in a practice round
**Actor:** New player · **Precondition:** the tutorial was never finished or skipped, and the player taps Play.

Main flow:
1. One customer orders a burger. There is no time limit, the customer does not lose patience and food does not burn.
2. A hand and a short text show one action at a time: cook a patty, take it when ready, add a bun, serve the customer.
3. After serving, a card explains the rest: burning, clearing the plate and the coin goal.
4. The game remembers that the tutorial was seen and the real level starts.

Practice coins are not added to the wallet. The "?" button on the start screen repeats the tutorial at any time.

**Error flow E1 — wrong tap:** anything other than the shown action changes nothing; the hint stays and draws attention.
**Error flow E2 — player skips:** the Skip button ends the tutorial; it does not come back by itself.
**Error flow E3 — game closed half-way:** the tutorial starts from the beginning next time.

### UC-7: Turn sound and music off
**Actor:** Player · **Precondition:** start screen is open.

Main flow:
1. The player taps the sound or the music button; it switches off or on immediately and the icon changes.
2. The choice is remembered the next time the game opens.

**Error flow E1 — sound not available on the device:** the game stays fully playable; everything a sound tells is also visible on screen.
