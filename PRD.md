# PRD — Sizzle Street (working title)

An original, casual **time-management cooking game** for Android and iOS, built with Unity and C#.
It belongs to the same genre as games like Cooking Madness, but uses its own name, art and recipes. There are no numbered levels to beat: the player runs a restaurant that grows (D-016).

## 1. Problem

Mobile players want short, satisfying sessions (2–3 minutes) that test speed and planning.
Many cooking games in this genre lean on aggressive ads, energy timers and pay-to-win boosters,
so players churn when they hit a paywall instead of a skill wall.

**Our bet:** a fair cooking game where all food and kitchen upgrades can be earned by playing,
progression comes from coins and experience earned in the kitchen, and failure is always explained (burnt food, full trays, impatient customer).

## 2. Users

| Persona | Who | What they need |
|---|---|---|
| **Commuter Casey** | Adult, plays 5–10 min on a bus or in a queue, one hand on the phone | Shifts under 3 minutes, can pause at any time, works offline |
| **Completionist Priya** | Plays daily, wants to unlock everything | Always sees what comes next, upgrades that make a visible difference |
| **New player Leo** | First time playing a cooking game | Gentle first shifts, clear feedback when something goes wrong |

## 3. Features (MVP)

1. **Cooking stations with timers** — put an ingredient on a station (grill, fryer, pot); it moves from *cooking* → *ready* → *burnt*. Collecting at the right time is the core skill.
2. **Customer orders and serving** — customers order one to three dishes and can be given them one at a time. Each kind of dish has its own place on the counter. Each customer has a patience timer.
3. **Coins, tips and combos** — each correct serve pays the recipe price plus a tip that grows with remaining patience. Consecutive correct serves build a combo bonus; a lost customer resets it.
4. **Shifts** — the player opens the kitchen for 90 seconds and keeps everything they earn. There is nothing to lose.
5. **Chef level** — every dish served gives experience (XP). A higher chef level unlocks new food: burger and fries from the start, hot dog at level 2, cola at level 3, smoothie at level 5, onion rings at level 7, taco at level 10, pizza at level 13. The kitchen grows with it.
6. **Kitchen upgrades** — spend coins between shifts: Faster Stove (cooks faster), Comfy Chairs (more patience), Sturdy Pans (food burns later), Fresh Ingredients (more coins per dish). Purchases fail cleanly if the player can't afford them or the upgrade is maxed.
7. **Elite upgrades** — four strong upgrades bought with diamonds: Smart Stove (food goes to its place by itself and never burns), Double Stove (everything cooked or blended makes two), VIP Lounge (customers wait twice as long and tip double), Golden Plates (50% more coins).
8. **Own menu** — the player chooses which unlocked dishes the restaurant sells, up to five at a time. Customers only order those.
9. **Shift goals and stars** — every shift has three goals. Each one reached gives a star and a few coins. Missing them costs nothing.
10. **Boosters** — optional help for one shift, bought with coins: more time, a stove that burns nothing, or a plate of cookies that calms everyone.
11. **Recipe and machine upgrades** — every dish and every machine has its own five levels, bought with coins. A better recipe sells for more; a better machine cooks faster and everything made on it sells for more.
12. **Daily bonus** — a small gift of coins on every day the player comes back, with diamonds on every seventh. A missed day costs nothing.
13. **Daily tasks** — three small tasks a day that count over all shifts of that day and pay coins by themselves.

### Earning money (D-008, D-015)

> For now the ads are Google's test ads and the diamond packs are not in a store yet (D-015).

- **Rewarded ads only.** An ad plays only after the player taps a button that says what they get. No banners, no pop-up ads. Rewards are small extras, at most once per shift each.
- **Two currencies (D-017).** Coins are won by cooking and buy the normal upgrades; they are not for sale. Diamonds buy the elite upgrades.
- **Diamond packs**, bought with real money through the app store. The smallest (about ₹50) pays for one elite upgrade with some to spare. Rewarded ads give a few diamonds too.

All food and every normal upgrade can be reached without paying or watching. Elite upgrades make the work easier but are never needed, and can be reached without money: every new chef level gives 5 diamonds, and rewarded ads give a few more (Constitution Art. 1). Paying and watching never give experience, so food is only unlocked by cooking. Cosmetics may follow later.

## 4. Non-goals for the MVP

- No online multiplayer, accounts or cloud save (offline-first).
- No energy/lives system.
- No banner ads, no ads between screens, no "Remove Ads" purchase (there is nothing to remove, see D-015).

## 5. Success metrics

- Day-1 retention ≥ 35% in a closed test.
- Median shift length 90–180 s.
- Crash-free sessions ≥ 99.5%.
- Every game rule in `SizzleStreet.Core` covered by an automated test.

## 6. Use cases

Each use case has a main flow and at least one error flow. Every flow maps to tests in
`tests/SizzleStreet.Core.Tests`.

### UC-1: Cook an ingredient at a station
**Actor:** Player · **Precondition:** shift running, station empty.

Main flow:
1. Player drops a raw ingredient on an empty station.
2. Station starts cooking; progress bar fills over the cook time.
3. When cook time is reached the station shows *Ready*.
4. Player taps the station and receives the cooked item.

**Error flow E1 — station busy:** in step 1 the station already holds an item → the start is rejected with `StationBusy`; the existing item is untouched.
While the food is ready it shows more and more clearly that it will burn soon.

**Error flow E2 — food burnt:** the player waits too long after step 3 → station becomes *Burnt*; tapping it returns `Burnt`, gives nothing and throws the food away.

Drinks do not burn: cola is poured at once, and a smoothie waits in the blender.

### UC-2: Serve a customer, dish by dish
**Actor:** Player · **Precondition:** a customer is waiting; they ordered one to three dishes.

Main flow:
1. Every kind of dish has its own places: burger trays, hot dog trays and fries stands. Cooked food and buns go to a free place of their own kind by themselves, in any order.
2. When a dish is finished, the player taps it. It goes to the waiting customer who ordered it and has the least patience left. Tapping a customer instead hands over every finished dish they still want.
3. The customer pays for each dish at once (price + patience tip + combo bonus) and it is ticked off; the rest of the order stays open.
4. After the last dish the customer leaves happy.

**Error flow E1 — nobody ordered it:** rejected with `NobodyWants`; the dish stays in its place and nothing is lost.
**Error flow E2 — customer already gone:** rejected with `CustomerGone`. Dishes they already received stay paid, but the combo resets.
**Error flow E3 — no free place:** the food stays where it is (on the grill it can still burn), rejected with `NoRoom`, and the player is told which places are full.
**Error flow E4 — dish not finished:** rejected with `NotFinished`; the player is told what is missing.

### UC-3: Buy a kitchen upgrade
**Actor:** Player · **Precondition:** player is on the start screen between shifts.

Main flow:
1. Player selects an upgrade.
2. System checks the next level's cost against the wallet.
3. Coins are deducted and the upgrade level increases; its effect applies from the next shift.

**Error flow E1 — not enough coins:** the purchase is rejected with `InsufficientCoins`; wallet and upgrade level are unchanged.
**Error flow E2 — already maxed:** rejected with `MaxLevelReached`.

### UC-4: Finish a shift
**Actor:** System · **Precondition:** shift running.

Main flow:
1. The shift timer counts down while the player serves customers.
2. When time runs out, the coins and experience earned are added to the player's own.
3. The player sees what they earned and what is new.

**Error flow E1 — too late:** serving after the end is rejected with `ShiftOver`.

### UC-5: Keep progress between sessions
**Actor:** System · **Precondition:** the player has finished a shift or bought an upgrade before.

Main flow:
1. After every finished shift, purchase and menu change, the game saves experience, coins, upgrades and the menu on the device.
2. The player closes the game and opens it again later.
3. The game loads the save and the start screen shows the same coins, upgrades and chef level.

A shift that is still running is not saved; leaving early only loses that shift.
A save from the version with numbered levels is converted: coins, upgrades and purchases stay, and every level won gives 100 experience.

**Error flow E1 — save damaged:** the file was cut off or changed → the previous save (backup) is used and the player is told.
**Error flow E2 — save and backup both damaged:** the game starts from the beginning and says so; it never crashes.
**Error flow E3 — save from a newer version:** the file is left untouched, nothing is saved in this session, and the player is asked to update the game.
**Error flow E4 — saving fails (e.g. storage full):** the player is told; play continues.

### UC-6: Learn the game in a practice round
**Actor:** New player · **Precondition:** the tutorial was never finished or skipped, and the player taps Play.

Main flow:
1. One customer orders a burger. There is no time limit, the customer does not lose patience and food does not burn.
2. A hand and a short text show one action at a time: cook a patty, take it when ready, add a bun, serve the customer.
3. After serving, a card explains the rest: burning, big orders, coins and experience.
4. The game remembers that the tutorial was seen and the first shift starts.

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

### UC-8: Watch an ad for a reward
**Actor:** Player · **Precondition:** a shift has just ended with coins earned, or the diamond shop is open.

Main flow:
1. The player taps the bonus button after a shift (a quarter of the shift's coins, at least 10) or "Free diamonds" in the diamond shop (2 diamonds). The button says how much they get.
2. The first time, the game says that ads come from Google AdMob and what that means for their data. Nothing is sent to the ad service before they agree.
3. The ad plays. The reward is added when the ad says it was earned, and the game saves.

Each of the two rewards can be taken once per shift. They never give experience.

**Error flow E1 — no ad available (offline, none in stock):** the player is told; nothing is lost and the game goes on.
**Error flow E2 — ad closed early:** no reward; the player is told why and may try again.
**Error flow E3 — player does not agree:** no ad and no contact with the ad service; everything else works. They are asked again only if they tap an ad button again.
**Error flow E4 — free diamonds already taken:** the button is grey and says that they come back after the next shift.

### UC-9: Buy a diamond pack
**Actor:** Player · **Precondition:** the diamond shop is open and the app store is reachable.

Main flow:
1. The shop shows each pack with its diamonds and the price from the app store, in the player's currency.
2. The player taps a pack and pays in the store's own window.
3. The diamonds are added and saved on the device. Only then is the store told that the purchase was delivered.

**Error flow E1 — player cancels:** nothing is charged or added; no error message.
**Error flow E2 — store not available or payment failed:** the player is told that nothing was added.
**Error flow E3 — payment still being approved:** the player is told the diamonds arrive after approval; they are added when the store reports it.
**Error flow E4 — game closed or crashed after paying:** the store reports the purchase again at the next start; the diamonds are added exactly once.
**Error flow E5 — saving fails:** the store is not told that the purchase was delivered, so it is reported again later.
**Error flow E6 — nothing left to buy:** once the player owns or can afford every elite upgrade, packs and free diamonds are not offered and the shop says why. A purchase that was already paid is still added.

### UC-10: Gain experience and unlock food
**Actor:** Player · **Precondition:** a shift is running.

Main flow:
1. Every dish served gives experience equal to its price. Tips, upgrades, ads and purchases do not change it.
2. At 100 experience the player becomes a level 2 chef, at 300 level 3, at 600 level 4, at 1000 level 5, and so on.
3. When the shift ends and a new level unlocks food, the player is told what is new and it is on the menu from the next shift.
4. Every new chef level gives 5 diamonds; reaching two levels in one shift gives 10. The results screen says so.

**Error flow E1 — shift left early:** nothing from that shift counts (UC-5).

### UC-11: Choose what the restaurant sells
**Actor:** Player · **Precondition:** start screen is open.

Main flow:
1. The player opens the menu. It shows every dish with its price: on sale, not on sale, or locked with the chef level it needs.
2. The player taps an unlocked dish to take it off the menu or put it back. The choice is saved.
3. In the next shift customers only order dishes on the menu, and the kitchen only shows the places and machines those dishes need.

**Error flow E1 — dish still locked:** rejected with `Locked`; the player is told which chef level it needs.
**Error flow E2 — last dish on the menu:** rejected with `LastDish`; a restaurant has to sell something.
**Error flow E3 — menu full:** a sixth dish is rejected with `MenuFull`; the player is told to take one off first. A dish that is unlocked while the menu is full waits in the menu screen, and the results screen says so.

### UC-12: Buy an elite upgrade
**Actor:** Player · **Precondition:** start screen is open.

Main flow:
1. The player taps "Elite". The elite upgrades take the place of the normal ones, each with its effect and its price of 80 diamonds.
2. The player taps one; the diamonds are taken and the game saves. It works from the next shift and is owned for good.

**Error flow E1 — not enough diamonds:** rejected with `InsufficientDiamonds`; nothing changes, coins cannot be used instead, and the player is told how to get diamonds.
**Error flow E2 — already owned:** rejected with `MaxLevelReached`.

### UC-13: Reach shift goals
**Actor:** Player · **Precondition:** start screen is open.

Main flow:
1. The player taps "Open kitchen". Before the shift starts they see its three goals: earn coins; serve dishes or reach a combo; burn nothing or lose no customer.
2. During the shift the top bar shows how far each goal is. A reached goal turns into a star at once.
3. After the shift every goal shows a star or stays grey. Every star pays 15 coins.

Goals depend on the chef level only, so upgrades make them easier. They can all be reached without elite upgrades and boosters. Stars give no experience.

**Error flow E1 — goal missed:** it gives no star; everything earned is kept, and the player sees which goal it was.
**Error flow E2 — nothing served:** "burn nothing" and "lose no customer" give no star for doing nothing.

### UC-14: Use a booster
**Actor:** Player · **Precondition:** the goals of the next shift are shown (UC-13).

Main flow:
1. The player taps the boosters they want; each shows its effect and price in coins: Extra Time (20 seconds more), Cool Stove (nothing burns), Cookies (one plate).
2. The shift starts, the coins are taken and the boosters work for this shift only.
3. Cookies: the player taps the plate once during the shift, and every waiting customer gets their full patience back.

**Error flow E1 — not enough coins:** rejected with `NotEnoughCoins`; nothing is taken and nothing starts.
**Error flow E2 — not needed:** with the Smart Stove, food never burns, so the Cool Stove is not sold (`NotNeeded`).
**Error flow E3 — nobody is waiting:** the plate stays and can be used later.
**Error flow E4 — shift left early:** nothing from that shift counts (UC-5), so the coins for the boosters are not lost either.

### UC-15: Improve a recipe or a machine
**Actor:** Player · **Precondition:** start screen is open.

Main flow:
1. The player opens the menu to improve a recipe, or taps "Machines" to improve the grill, fryer, blender or oven. Each shows its level, its effect and the price of the next level.
2. The player taps one; the coins are taken and the game saves. It works from the next shift and is owned for good.
3. Every recipe level raises the price by a fifth of the basic price, rounded up. Every machine level cooks 10% faster and adds 1 coin to each dish made on it.

Experience stays the basic price of the dish (UC-10), so upgrades never unlock food.

**Error flow E1 — not enough coins:** rejected with `InsufficientCoins`; nothing changes.
**Error flow E2 — still locked:** a recipe or machine whose food is not unlocked yet is rejected with `Locked`; the player is told which chef level it needs.
**Error flow E3 — already at level 5:** rejected with `MaxLevelReached`.

### UC-16: Collect the daily bonus
**Actor:** Player · **Precondition:** the tutorial was seen; start screen is open.

Main flow:
1. On the first visit of a day the "Today" screen opens by itself. It shows the seven gifts in a row and which one is next.
2. The player taps "Collect"; the coins (and on the seventh gift 5 diamonds) are added and the game saves.
3. After the seventh gift the row starts again.

The day is the date on the phone, so this works offline. Gifts are never lost: after a missed day the row goes on where it was.

**Error flow E1 — already collected today:** nothing is added; the button says that the next gift comes tomorrow.
**Error flow E2 — the phone's date was changed or is wrong:** any other date counts as a new day, so nobody is locked out until a wrong date has passed.

### UC-17: Finish the daily tasks
**Actor:** Player · **Precondition:** start screen is open.

Main flow:
1. The player opens "Today" and sees three tasks with how far each one is: serve a certain dish; serve dishes or earn coins; collect stars or finish shifts.
2. Every finished shift counts towards all three.
3. A finished task pays 40 coins at the end of that shift without a tap. The third one also pays 2 diamonds. The results screen says so.

The tasks depend on the date and on the chef level at the start of the day, and stay the same all day. About three shifts are enough for all of them.

**Error flow E1 — not finished that day:** the next day brings new tasks; nothing is taken away.
**Error flow E2 — midnight during a shift:** the shift still counts for the tasks that were shown before it.
**Error flow E3 — shift left early:** nothing from that shift counts (UC-5).
