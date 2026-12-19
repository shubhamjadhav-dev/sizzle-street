# DECISIONS.md

Each entry lists the options the AI assistant suggested, what we chose, and why.

---

## D-001 — Game engine and language

| Option | Pros | Cons |
|---|---|---|
| **A. Unity + C#** | Industry standard for 2D mobile; mature Android/iOS export; huge asset and tutorial ecosystem; C# is easy to unit test | Editor is heavy; license terms have changed before; CI builds need a Unity license |
| B. Godot 4 + GDScript/C# | Free and open source (MIT); light editor; good 2D | Smaller mobile ecosystem; C# on mobile export is newer and less proven; fewer ad/IAP plugins |
| C. Flutter + Flame | One codebase also covers app-style UI; fast hot reload | Not a game engine first; weaker tooling for animation, particles and sound |

**Chosen: A — Unity + C#.** It is the most common choice for this genre on mobile, the user already
leaned toward it, and C# lets us keep the rules in a plain library that is easy to test (see D-002).
Godot stays the fallback if Unity licensing becomes a problem; keeping the rules engine-free (D-002) makes that switch cheaper.

---

## D-002 — Where the game rules live and how they are tested

| Option | Pros | Cons |
|---|---|---|
| A. MonoBehaviours + Unity Test Framework (Edit/Play Mode tests) | Everything in one place; tests see real scenes | Tests need the Unity Editor; CI needs a Unity license secret (`UNITY_LICENSE`) and a 2–5 GB Docker image; slow feedback |
| **B. Pure C# library (`SizzleStreet.Core`, netstandard2.1) + NUnit via `dotnet test`; Unity only does input and rendering** | Tests run in seconds with only the .NET SDK; CI is free and needs no license; rules are reusable (server, Godot) | Two layers to keep in sync; need a small adapter in Unity |
| C. Both A and B from day one | Highest coverage | Most set-up work before any gameplay exists |

**Chosen: B.** It satisfies "tests on every pull request" without storing a Unity license in CI,
and it forces a clean separation that the Constitution (Art. 2) requires. Play Mode tests (option A)
will be added later for scene wiring only, once the Unity project exists.

Unity consumes the core either as the built `SizzleStreet.Core.dll` in `Assets/Plugins/`, or as a local
UPM package with an `.asmdef` that has `noEngineReferences: true`.

---

## D-003 — Release strategy: do we need blue-green deployment?

| Option | Pros | Cons |
|---|---|---|
| A. Blue-green for the mobile app itself | — | **Not possible in the usual sense.** The app binary is installed on players' phones through Google Play / the App Store; we cannot keep two live environments and flip all traffic between them, and we cannot force an instant rollback of installed apps |
| **B. Staged (phased) rollout in the stores + remote feature flags; blue-green only for any future backend** | Matches how mobile stores work; Play Console can halt a rollout at 1%/5%/20%…; App Store phased release spreads over 7 days and can be paused; flags let us switch off a broken feature without a new build | Needs a small remote-config service later |
| C. No strategy, ship 100% at once | Simplest | A crash affects every player at once; no way to stop it quickly |

**Chosen: B.** The MVP is offline and has no server, so there is nothing to blue-green deploy yet.
When we add a backend (leaderboards, cloud save, remote config), that backend will use blue-green,
and the app will use staged rollouts. The plan is in `README.md`.

---

## D-004 — Error handling in the core

| Option | Pros | Cons |
|---|---|---|
| A. Throw exceptions for every failure | Familiar | Player mistakes are normal gameplay, not exceptional; try/catch in every Unity script; slow on hot paths |
| **B. Result objects with an error enum for player-caused failures; exceptions only for programmer errors** | Explicit and cheap; UI can switch on the error code to show feedback | Slightly more types |
| C. Return `bool` | Smallest | Loses the reason; UI can't explain the failure (breaks Constitution Art. 1) |

**Chosen: B.**

---

## D-005 — How Unity gets the game rules

| Option | Pros | Cons |
|---|---|---|
| A. Copy the built `SizzleStreet.Core.dll` into `Assets/Plugins` | Simple to understand | Needs a manual build + copy after every change; easy to forget and run stale rules |
| **B. `src/` is a local Unity package (`src/package.json`); each folder has an `.asmdef`** | Unity compiles the same source files the tests use; no copy step; one-time "Install package from disk" | `dotnet` build output must stay out of `src/` (solved with `UseArtifactsOutput` in `Directory.Build.props`); Unity writes `.meta` files into `src/` that must be committed |
| C. Move the core into `unity/Assets/` | No package concept to learn | Mixes engine and rules; `dotnet test` would need to reach into the Unity folder |

**Chosen: B.** `SizzleStreet.Core.asmdef` sets `noEngineReferences: true`, so Unity itself enforces Constitution Art. 2.

---

## D-006 — First playable UI

| Option | Pros | Cons |
|---|---|---|
| **A. Grey-box prototype drawn with IMGUI (`OnGUI`) that creates itself on Play** | No scenes, prefabs or art to set up, which matters for a first-time Unity user; one file; easy to delete later | Looks basic; IMGUI isn't meant for shipped game UI |
| B. Real UI with Unity UI (uGUI) or UI Toolkit, scenes and prefabs | What the shipped game will use | Lots of Editor clicking to set up; hard to do correctly without seeing the Editor |
| C. Hand-written Unity scene/prefab YAML committed to git | Fully reproducible | Fragile, very hard to review, breaks across Unity versions |

**Chosen: A, for now.** It proves the rules are fun before we spend money on art. It will be replaced by B.

**Honest limits:** the prototype lives in `src/SizzleStreet.Prototype` and is compiled only by Unity, so it is **not covered by CI**.
The AI compile-checked it against Unity 2021.3 reference assemblies (warnings as errors) but could not run it in the Unity Editor.

---

## D-007 — Input handling in the Unity project

| Option | Pros | Cons |
|---|---|---|
| A. Input System only (the template's default) | Unity's recommended setting | Unity's docs say runtime `OnGUI` gets no input, so the prototype's buttons would not work |
| **B. Both (`activeInputHandler: 2`)** | The fix Unity documents for `OnGUI`; new UI can still use the Input System | Input is processed twice; Unity warns that the old Input Manager is marked for deprecation |
| C. Old Input Manager only | Works with `OnGUI` | Marked for deprecation; the real UI would have to switch back |

**Chosen: B, while the IMGUI prototype exists (D-006).** Go back to A when the real UI replaces it.
Checked in the Editor with real mouse clicks (start level, pantry, station). Not yet checked on an Android device.

**Superseded by D-010:** the prototype is gone, so the project is back on A.

---

## D-008 — How the game earns money

| Option | Pros | Cons |
|---|---|---|
| **A. Rewarded ads + one-time "Remove Ads" + coin packs + cosmetics** | Players choose to watch or pay; every level stays winnable for free | Needs ad and store accounts, a privacy policy and purchase checks |
| B. A plus boosters and a season pass | More things to sell | Boosters drift towards pay-to-win; a season pass needs new content all the time |
| C. Paid app, no ads | Simplest and cleanest | Very few people pay up front for casual mobile games |

**Chosen: A** (by the project owner, 2026-12-17). Not built yet.

**Open point for Constitution Art. 6:** ad services normally collect data such as an advertising ID. Before adding one, record here
which service, what it collects, and how players are asked for consent.

---

## D-009 — Where the art comes from

| Option | Pros | Cons |
|---|---|---|
| **A. Draw our own as SVG code (`art/sprites.mjs`), rendered to PNG by a script** | Original and free; one consistent style; changing a colour or adding a food is a small edit | Simple flat style; no frame-by-frame animation |
| B. Buy an asset pack | Polished and quick | Other games use the same pictures; licence limits; hard to extend in the same style |
| C. Hire an artist | Best, most distinctive result | Costs money and time before we know the game is fun |

**Chosen: A for now.** C is worth considering before the store launch. Replacing a picture only means replacing a PNG with the same name.
The font is Lilita One (SIL Open Font License, included next to the font file), which allows use in commercial games.

---

## D-010 — The real game screens (replaces the D-006 prototype)

| Option | Pros | Cons |
|---|---|---|
| **A. Unity UI (uGUI) built from C# code at start-up** | Nothing to set up in the Editor; easy to review in a pull request; works with the Input System, so D-007 goes back to Unity's default | Layout is changed in code, not by dragging |
| B. uGUI scenes and prefabs | Drag-and-drop editing | Much manual Editor work; hard to review |
| C. UI Toolkit | Unity's newer UI system | Less common for in-game animation and effects |

**Chosen: A.** The scripts are in `unity/Assets/Scripts/`.

**Gap closed by D-011:** level goals, the menu and customer arrivals moved to `SizzleStreet.Core` with tests and a seeded random.

---

## D-011 — Saving progress

| Option | Pros | Cons |
|---|---|---|
| **A. Own small text file, with rules in the core; a checksum and a backup copy** | Damage is noticed and the previous save is used; fully tested without Unity | A little code of our own |
| B. Unity `PlayerPrefs` | Built in, very little code | Meant for settings; no backup and no way to notice damage |
| C. Cloud save | Survives a lost or new phone | Needs accounts and a backend, which the MVP excludes (PRD §4) |

**Chosen: A.** `SaveFile` (core) decides what a valid save is; `SaveStore` (Unity) only reads and writes the files.
Saved after every finished level and every purchase. A save from a newer version is never overwritten.

**Limits:** deleting the app or changing phone loses progress. The checksum detects damage, not cheating, so
paid items (D-008) must be restored from the store, never trusted from this file.

---

## D-012 — Tutorial

| Option | Pros | Cons |
|---|---|---|
| **A. A practice round with the real kitchen, one action at a time** | Players learn by doing; nothing burns and nobody leaves while they read | Needs its own small rules class |
| B. Pages of pictures and text | Quick to make | Most players skip them |
| C. Hints during level 1 | No separate screen | The clock runs while the player is still reading |

**Chosen: A.** `Tutorial` (core, tested) decides which tap is right; `TutorialView` (Unity) draws the hand and the text.
It can be skipped, repeated with the "?" button, and gives no coins. Players with a save from before this
version see it only if they are still on level 1.

---

## D-013 — Sound

| Option | Pros | Cons |
|---|---|---|
| **A. Original sounds and music made by code in `audio/`** | Free, nobody else owns them, every change is reviewable | Simpler than recorded sound |
| B. Free sound packs | More realistic | Every licence must be checked and credited; other games use the same files |
| C. Buy sounds or hire a composer | Best quality | Costs money before the game earns any |

**Chosen: A** for now; C can replace single files later, keeping the same names.
The on/off choices are settings, not progress, so they are kept in Unity `PlayerPrefs` (see D-011, option B).
A missing sound only logs a warning, and everything a sound tells is also shown on screen.

---

## D-014 — Serving trays and partial orders

| Option | Pros | Cons |
|---|---|---|
| **A. Two places per dish; food finds its own place; dishes are served one by one** | Prepare ahead; every tap is clear; no wrong plates to clean up | Larger screen layout; a full tray can make food burn |
| B. One shared plate for the whole order (before) | Simple | Only one customer at a time; mistakes must be thrown away |
| C. Drag food to trays and customers | Feels physical | Slow and hard with one hand on a phone |

**Chosen: A**, asked for by the project owner.
- Burger buns and hot dog rolls are separate ingredients, so every ingredient belongs to exactly one dish.
- Finished food goes to the customer with the least patience. Tapping a customer gives them everything that is ready for them.
- Each dish is paid at once, so a customer who leaves half-served has still paid for what they got.
- "Wrong dish" can no longer happen; only a lost customer resets the combo.

**Coin goals changed:** they used to grow without limit, so far levels could not be won (Constitution Art. 1).
Now they start at 70, grow by 15 and stop at 190. `WinnableLevelsTests` plays levels with one calm tap every
1.2 seconds and no upgrades, and must win at least 9 out of 10.

**Art:** the light and shade on every picture is added by one filter in `art/sprites.mjs` (see D-009).
Other games in the genre are a reference for layout and quality only; all drawings are our own.

---

## D-015 — Rewarded ads and diamond packs

**Status:** written and switched off on 2026-12-17, then switched on again the same day by the project owner. Both use test settings:
Google's public test ads, and packs that no store offers yet. The packs held coins at first; D-017 changed them to diamonds.

| Option | Pros | Cons |
|---|---|---|
| **A. Rewarded ads only (Google AdMob) + packs (Unity IAP)** | Players only see ads they ask for; nothing interrupts play | Less ad income than with banners and pop-ups |
| B. Also banners and ads between levels | More income per player | Annoys players; refused by the project owner |

**Chosen: A.** "Remove Ads" from D-008 is dropped, because there are no ads to remove.

- **Consent (Constitution Art. 6):** AdMob uses the advertising ID and other device data. It is not contacted before the player
  agrees in the game; after that Google's own consent form is shown where the law requires it.
- **Unity IAP stays on 5.3.1.** From 5.4 on it collects personal data.
- **What was paid for is saved before the store is told "delivered"**, and every purchase is paid out once (`DiamondPackTests`).

**Rewards are small on purpose** (project owner: "minimal but helpful"):
- After a shift: a quarter of that shift's coins, at least 10. Before it doubled the coins, which made watching nearly as good as playing.
- "Free diamonds": 2 diamonds, one part in forty of an elite upgrade (D-017).
- Each once per shift, also after restarting the game (`RewardsTests`).
- Ads and purchases never give experience, so food is only unlocked by cooking.

**Before publishing:**
1. Put your own ids from AdMob in `AdIds.cs`. Until then the ads are test ads and earn nothing.
2. Create the products `diamonds_small`, `diamonds_medium` and `diamonds_large` in Google Play, with the prices from D-017. Until then the shop says that the store is not available.
3. Publish a privacy policy, and fill in Google Play's data safety form for AdMob.

**To switch both off:** remove `ADS_AND_SHOP` in Unity under Edit > Project Settings > Player > Scripting Define Symbols (for every
platform), and remove `com.google.ads.mobile`, `com.unity.purchasing` and the scoped registry from `unity/Packages/manifest.json`.

---

## D-016 — A growing restaurant instead of numbered levels

| Option | Pros | Cons |
|---|---|---|
| **A. Open shifts; experience unlocks food; coins buy kitchen upgrades** | No failing; always something to look forward to; new food is easy to add | No goal per round, so the next unlock must always be visible |
| B. Numbered levels with coin goals (before) | Clear goal every round | Players can get stuck; every new level needs balancing |
| C. One endless day without a timer | Most relaxed | No natural moment to stop, save, upgrade or offer a reward |

**Chosen: A**, asked for by the project owner. The 90-second shift stays: it is short enough for a bus ride and gives a moment to save and upgrade.

- **Constitution Art. 1** ("every level must be winnable without spending money") is now met like this: there is nothing to lose, and all food
  and normal upgrades can be reached by playing only. `FairPlayTests` plays whole careers with one calm tap every 1.2 seconds: all food within
  20 shifts and all upgrades within 60. In simulations it took about 8 and 25.
- **Experience = the price of each dish served.** Tips, upgrades, ads and purchases do not change it.
- **Food:** burger and fries, then hot dog (chef level 2), cola (3) and smoothie (5). Cola needs one tap; smoothies use a blender and never spoil.
- **Upgrades:** now four with five steps each (Sturdy Pans and Fresh Ingredients are new), 7,720 coins in total instead of 760, so coins keep their use.
- **Own menu:** the player can take dishes off the menu (suggested by the project owner). It also makes the kitchen smaller and calmer.
- **Old saves** are converted: coins, upgrades and purchases stay, and every level won gives 100 experience. An older version of the app
  cannot open the new save and says so.

**Adding a dish later:** one line in `KitchenRules.Dishes`, its station in `StationFor`, its part of the counter in `CounterView`, and its
pictures in `art/sprites.mjs`.

---

## D-017 — Coins for playing, diamonds for elite upgrades

Asked for by the project owner: coins are won and buy normal upgrades; very strong "elite" upgrades cost diamonds only; ads give very few
diamonds; about ₹50 of diamonds must pay for one elite upgrade with some to spare.

| Option | Pros | Cons |
|---|---|---|
| **A. Two currencies; diamonds only for elite upgrades** | Clear what money is for; coins keep their value because they are not sold | Two numbers to explain |
| B. Sell coins (before) | Simplest | Buying coins replaces playing, the part that should be fun |
| C. Sell each elite upgrade directly | Most honest price | Ads could not pay towards one |

**Chosen: A.**

| Pack | Diamonds | Planned price (set in Google Play) | Pays for |
|---|---|---|---|
| `diamonds_small` | 100 | ₹50 | 1 elite upgrade, 20 left |
| `diamonds_medium` | 220 | ₹100 | 2 elite upgrades, 60 left |
| `diamonds_large` | 340 | ₹150 | all 4, 20 left |

**Elite upgrades, 80 diamonds each, owned for good.** Effect on the coins of a shift for a calm player with all food (simulated, 200 shifts):

| Upgrade | What it does | Coins |
|---|---|---|
| Smart Stove | Finished food goes to its place by itself and never burns | +19% |
| Double Stove | Everything cooked or blended makes two | +24% |
| VIP Lounge | Customers wait twice as long and tip double | +24% |
| Golden Plates | Every dish pays 50% more | +52% |

A "Turbo Stove" (cooks twice as fast) and a VIP Lounge without the tips were tried first. They gave only about 7%, too little to ask
money for. `EliteUpgradeTests` now fails if an elite upgrade gives less than 10%.

**Fair to the player (Constitution Art. 1):**
- There is nothing to lose in a shift, and all food and normal upgrades are still earned by playing only, so no elite upgrade is ever needed.
- Every new chef level gives 5 diamonds (decided by the project owner), so playing alone also leads to elite upgrades: the first after
  about 80 to 95 shifts (chef level 17), the second after about 300, because levels get further apart. `RewardsTests` checks this.
- Rewarded ads add 2 diamonds per shift: 40 shifts of ads alone pay for one elite upgrade.
- Packs and free diamonds are no longer offered once the player can afford everything that is left.
- A pack that was already paid for is always added.

---

## D-018 — Goals, stars and boosters in every shift

Asked for by the project owner after a study of what keeps players of cooking games interested. Until now a shift had nothing to aim for
(D-016 named this as its weak point).

| Option | Pros | Cons |
|---|---|---|
| **A. Three optional goals per shift, a star and 15 coins each; boosters for coins** | Something to aim for; nothing to lose; coins stay useful after every upgrade is bought | One more screen before a shift |
| B. Numbered levels that need stars to go on | Proven in other games | Players get stuck; the owner decided against levels (D-016) |
| C. Boosters for diamonds, or offered after missing a goal | More income | Pushes players to pay at the moment they are disappointed; against Constitution Art. 1 |

**Chosen: A.**

- **Targets** depend on the chef level only and stop growing (320 coins, 17 dishes, combo 12). Simulated calm player, one tap every
  1.2 seconds, 200 shifts each: all three stars in more than 60% of the shifts at levels 1, 3, 5, 8 and 30, without elite upgrades or
  boosters. `FairPlayTests` checks this. Real players make more mistakes than the simulation, so look at this again after the closed test.
- **Goals are chosen from the experience**, so closing and reopening the game does not give other goals.
- **Stars pay coins only.** No experience and no diamonds, so food is still unlocked by cooking.
- **Booster prices:** Extra Time 120, Cool Stove 60, Cookies 60. Twenty more seconds earn a calm player about 65 coins, or 100 with
  every coin upgrade. Extra Time costs more than that, so nobody has to buy it every shift; `BoosterTests` checks this.
- **Double Coins was left out:** paying coins to win coins is either always right or always wrong.
- **The coins for boosters are saved only when the shift ends**, so a crash or a closed game never costs them.

---

## D-019 — Recipes, machines and three new foods

A simulated player used to own every coin upgrade after 20 to 25 shifts, about 35 minutes of cooking. After that coins bought nothing.

| Option | Pros | Cons |
|---|---|---|
| **A. Five levels for every dish and machine, and more foods** | Many small steps; the choice of what to sell matters | More cards to look through |
| B. Raise the prices of the four old upgrades | No work | The same content, only slower |
| C. A second restaurant now | Feels biggest | Needs a whole new set of art first |

**Chosen: A.** Simulated with the cheapest upgrade always bought first:

| | Fast player (tap every 0.6 s) | Calm player (tap every 1.2 s) |
|---|---|---|
| Onion rings, taco, pizza unlocked after shift | 13, 26, 44 | 16, 33, 57 |
| Every coin upgrade owned after shift | about 100 (2.5 hours) | about 130 (3.2 hours) |

`FairPlayTests` checks that everything can be earned by playing only, that it lasts at least 100 shifts, and that a calm player never goes
six shifts without buying something in their first 100.

- **Machines do not cook two at once.** That is what the elite Double Stove does; a coin version would make it worthless for people who paid.
- **Machines also add a coin to their food.** Speed alone changed the earnings by almost nothing, and nobody should pay for that.
- **At most five dishes on the menu.** The counter has no room for eight. When a sixth is unlocked it waits, and the player is told.
- **The coin goal now grows to 450** (it was 320, D-018), because better recipes made it too easy. Goals still depend on the chef level only.
- Saves from older versions keep everything. If such a player already has more than five dishes unlocked, the newest ones start off the menu.

**Adding a dish later:** as in D-016; its upgrade and its machine's upgrade then appear by themselves.

---

## D-020 — A daily gift and three daily tasks

Asked for by the project owner. Until now nothing in the game was a reason to come back tomorrow.

| Option | Pros | Cons |
|---|---|---|
| **A. A row of seven gifts that waits for the player, and three tasks a day** | A small reason to come back; nothing to lose | Less pressure than a streak, so probably a weaker pull |
| B. A streak that starts again after a missed day | The strongest pull | Punishes people for having a life; against Constitution Art. 1 |
| C. Daily gifts for watching an ad | More income | The gift no longer feels like one |

**Chosen: A.**

- **Gifts:** 30, 40, 50, 60, 80, 100 and 150 coins, the last one with 5 diamonds. A whole week is worth one to two shifts.
- **Tasks** pay 40 coins each and 2 diamonds for all three. They pay by themselves at the end of a shift, so nobody loses a reward by
  forgetting to collect it before midnight. A simulated calm player finishes all three within four shifts on more than 85 of 100 days.
- **Diamonds:** playing three shifts every day gives about 19 a week from gifts and tasks, so an elite upgrade (80) about once a month.
- **Content still lasts:** with gifts, all tasks and three fast shifts a day there is something left to buy after three weeks. `FairPlayTests` checks this.
- **The date comes from the phone**, because the game works offline. Someone can change the date to get more gifts. That only affects their
  own game, and a stricter rule would lock out people whose phone once had a wrong date. Look at this again if scores are ever compared online.
- **The core never reads the date** (Constitution Art. 5): the game passes a day number to `Daily.BeginDay`.
- **The screen opens by itself once a day**, after the tutorial and never before the first shift.

---

## D-021 — Painted pictures made with Google Gemini

The project owner wanted the look of a finished commercial game. The pictures drawn by code (`art/sprites.mjs`) were clean but flat.

| Option | Pros | Cons |
|---|---|---|
| **A. Painted pictures made by the owner with Gemini, cleaned by a script** | Rich look, free, one style for everything | AI-made art may have weak copyright protection; stores and players may ask about it |
| B. Hire an artist | Clear ownership, best control | Costs money before the game earns any |
| C. Buy a finished art pack | Fast, clear licence | Other games look the same; must match our foods |
| D. Keep the drawn pictures | No work | Does not look like a finished game |

**Chosen: A.** The owner's prompts describe our own foods and people and do not name or show other games.

- **How it works:** source pictures on a magenta background go to `art/incoming/`. `node art/import.mjs` cuts them out, splits the customer
  sheets into faces and writes game-sized pictures to `art/painted/`. `node art/build.mjs` then uses a painted picture instead of the drawn one
  with the same name. Anything without a painted picture keeps its drawn one, so the game always works.
- **The sources are not in git** (about 200 MB). The finished pictures are. The owner keeps a backup of the sources.
- **Still drawn:** onion rings, taco, pizza, their ingredients and the oven, plus buttons, panels and small symbols.
- **Before the store release:** check Google's current terms for using Gemini pictures in a paid game, and answer store questions about AI-made content truthfully.

## D-022 — One deep counter seen from above

The kitchen looked like a row of separate boxes with small food, many labels and much empty space. The project owner asked for a layout that looks like a real kitchen, in an indoor burger and pizza café instead of on a street.

| Option | Pros | Cons |
|---|---|---|
| **A. One counter seen from above: machines built in, all dishes on one mat with matching plates, ingredients in drawers in front** | Food is the biggest and brightest thing; room for three plates per dish; new dishes fit in as a new column | Machines need new pictures from above; no names under the ingredients |
| B. Keep the boxes, only make them prettier | Little work | Still reads as a menu, not as a kitchen |
| C. A kitchen that scrolls sideways | Any number of big machines | Food burns out of sight, which is unfair (Constitution Art. 1) |

**Chosen: A.** Each dish gets three places instead of two (this changes D-014), which makes the game a little easier because more can be cooked ahead.
Drinks are different: their cups stand at the cola machine and the blender, and are filled there, so the mat is only for food.
Columns and drawers share the width of the screen, so the same code fits phones and tablets.
All parts are our own drawings and our own arrangement; no other game's pictures were used.

## D-023 — Painted café, with the trays on the counter

The project owner painted the café, the counter, the machines, the ingredient trays and the missing foods with Gemini. This builds on D-021 and D-022.

| Option | Pros | Cons |
|---|---|---|
| **A. The painted trays stand on the counter, which reaches to the bottom of the screen** | The trays are seen from above, as the counter is; ingredients are bigger without a frame around them | The cupboard doors are only visible on tall screens |
| B. Keep the drawers of D-022 and put the painted trays into them | Smaller change | A tray in a drawer is a box in a box, and the food gets small |

**Chosen: A.** The cola machine was painted turned to the side. `art/import.mjs` makes its front straight, so that the three cups can stand under the three taps.
The cups there are small, so a tap on an empty cup serves a full one of the same drink next to it.
Missing pictures are requested from the project owner and not replaced by made-up ones (Constitution Art. 8, added at the owner's request so that no effort goes into pictures the owner can make).
