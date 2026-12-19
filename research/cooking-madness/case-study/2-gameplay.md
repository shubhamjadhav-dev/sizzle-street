# 2. Gameplay and rules ("the algorithm")

Pictures: `images/2-gameplay/`. The game's code is not public. Labels: **[F]** = published numbers (fan wiki and guides, made by players in 2018–2023, so not guaranteed), **[S]** = seen in pictures/video, **[I]** = our own conclusion.

## The loop inside a level
1. Customers walk in, usually 2–4 at once [S], each with a speech bubble of 1–3 items and a green patience bar.
2. Tap raw food → free cooking slot → a small ring shows progress → ready → a red ring/flame before it burns [S].
3. Tap cooked food → first free plate. Tap a topping → a plate that lacks it. Drinks fill by themselves [F].
4. Tap a finished dish → it flies to a customer who wants it. **No dragging anywhere** [F].
5. Coins are added at once. Every served customer may give a "like" if still happy.
6. The level ends when the customers (or the seconds) run out. Reaching the target early allows ending early [F].

Tapping food that nobody can use throws it away, which matters for "no food in the bin" goals [F].

## Numbers
| Rule | Value |
|---|---|
| Customer patience | 20 s (was 22 s before April 2022) [F] |
| Cooking time, level 1/2/3 machine | about 4.05 / 3.02 / 2.25 s in restaurant 1, 7 / 5 / 3 s in restaurant 2 [F] |
| Pieces per machine, level 1/2/3 | 2/3/4 (first grill), later 1/2/3 [F] |
| Plates per dish, level 1/2/3 | 2/3/4, later 1/2/3 [F] |
| Combo | bar with 5 parts and a short timer; best combo = 5; booster makes the timer 4.5 s longer [F/S] |
| Patience gift (pudding) | gives patience back to all customers [F] |
| "Hurry up!" | at 3 seconds left; "Last one!" at the last customer [F] |

**What upgrades really do [I]:** the first grill goes from 2 per 4.05 s to 4 per 2.25 s = **3.6 times faster**. A steak with everything goes from 14 to 26 coins = **1.9 times the money**. Speed helps more, but both are needed for coin goals.

## Level structure
- Every level number has **three parts** (3-1, 3-2, 3-3). Each part is its own short round with its own goal and gives one star.
- Exactly **one of the three hides a key**. Our count over the published guide: 250 levels, 250 keys. Keys open the next restaurant.
- Stars pay 1, 3 and 5 diamonds; the part with the key pays none [F].
- Restaurant 1 has 15 levels, restaurant 2 has 25, later ones 40 [F].

## How goals are built (our analysis of 750 goals, levels 1–250)

| Levels | Coins | Dishes | Likes | With time limit | No burn | No bin | Lose nobody | No extra rule | Middle coin goal |
|---|---|---|---|---|---|---|---|---|---|
| 1–15 | 58% | 22% | 20% | 13% | 11% | 9% | 9% | **60%** | 360 |
| 16–40 | 60% | 20% | 20% | 24% | 23% | 20% | 15% | 29% | 380 |
| 41–80 | 55% | 25% | 20% | 30% | 27% | 24% | 24% | 18% | 500 |
| 81–120 | 56% | 27% | 18% | **36%** | 20% | 31% | 28% | 15% | 705 |
| 121–160 | 47% | 31% | 23% | 31% | 13% | 26% | 29% | 23% | 730 |
| 161–210 | 47% | 26% | 27% | 24% | 20% | 26% | 23% | 24% | 605 |
| 211–250 | 48% | 26% | 27% | 21% | 23% | 28% | 20% | 23% | 640 |

The recipe:
1. **One main goal** (coins : dishes : likes ≈ 5 : 3 : 2) **plus at most one extra rule** (no burn / no bin / lose nobody) and sometimes a time limit of 30–125 s.
2. Extra rules are rare at first (40% of goals) and normal from level 41 (80%).
3. **Saw-tooth, not a ramp.** Difficulty drops back at each new restaurant: level 16 asks for 550 coins, level 25 for 100–190; level 210 asks for 69 dishes, level 211 for 8. New food always starts easy.
4. Speed needed in timed dish goals: middle value **0.53 dishes per second**, hardest 0.83.

## Pacing of new things
- Restaurant 1: level 1 steak + beer, 2 lettuce, 5 tomato, 8 onion sauce, 12 tomato sauce.
- Restaurant 2: level 16 burger + juice, 18 fish, 20 lemon, 23 sauce, 27 cheese, 31 soup, 36 vegetables.
- So **something new every 2–5 levels**, and most new things are *toppings*, which make the same dish harder without new machines.

## Boosters
| Booster | Effect | Price |
|---|---|---|
| Instant cook | everything cooks at once | 3 for 100 diamonds |
| Super cooker | nothing burns | 3 for 100 |
| Double profit | coins ×2 | 3 for 100 |
| Pudding | patience back for all | 3 for 75 |
| More time (+30 s) / +3 customers / second chance | offered after failing | 3 for 200, or 67 once |
| Combo extender, helping hand | later additions | pass and events |
| Cupcake | feed one customer; bakes by itself on the map over time | free, slow |

## Compared with our game
| | Cooking Madness | Ours today |
|---|---|---|
| Dishes per second asked for | 0.53 (up to 0.83) | about 0.1–0.2 (9–17 dishes in 90 s) |
| Customers at once | 2–4 | up to 3 |
| Patience | 20 s | 25 s + 5 s per extra dish |
| Toppings | 2–4 per main dish | none |
| Slots per machine | grow from 1–2 to 3–4 | 1 per machine (2 grills) |
| Goals | 1 goal + rule, can fail | 3 goals, never fail |

**The biggest gaps are toppings, pace and visible machine growth**, not pictures any more.
