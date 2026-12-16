# PROMPTS.md

## 1. A weak prompt and its improved version

### Weak prompt

> Make a game like Cooking Madness in Unity.

Why it's weak:
- It asks for a copy of an existing commercial game (legal and originality problem).
- No scope: which features, which platform, how big?
- No constraints: no tests, no architecture, no definition of done.
- The AI has to guess, so it would produce a large, untested pile of MonoBehaviours.

### Improved prompt

> I'm building an **original** time-management cooking game for Android/iOS in Unity + C#
> (same genre as Cooking Madness, but our own name, art and recipes).
>
> Start with the game rules only, as a plain C# library (`netstandard2.1`, C# 9, **no UnityEngine references**)
> so it can be unit tested with `dotnet test` in GitHub Actions without a Unity license.
>
> Scope for this step: cooking stations (cooking → ready → burnt), customers with patience,
> serving with order matching, coins/tips/combo, timed levels with 1–3 stars, and a kitchen upgrade shop.
>
> Rules:
> - Follow `CONSTITUTION.md`, `AGENTS.md` and `RULES.md`.
> - TDD: write NUnit tests for each use case in `PRD.md`, including each error flow, and show them failing before writing code.
> - Player mistakes return result objects with an error enum; only programmer errors throw.
> - Time is passed in as `Tick(double deltaSeconds)`; don't read the clock.
>
> Done when: at least 20 tests pass, and every use case error flow has a test.

## 2. A mistake the AI made, and how it was caught

### The mistake

Floating-point time is a classic bug in games: adding `0.1` ten times gives `0.9999999999999999`, not `1.0`,
so a 1-second timer can miss its deadline. The AI knew this and added a tolerance (`TimeMath.Epsilon`) to the code,
plus a test meant to guard it:

```csharp
// 30 ticks of 0.1s must equal 3s
var station = NewGrill();            // cookSeconds: 3
for (var i = 0; i < 30; i++) station.Tick(0.1);
Assert.That(station.State, Is.EqualTo(StationState.Ready));
```

The test passed, and the AI was about to move on.

### How it was caught

We asked: *"Would this test fail if the bug came back?"* To check, we did a quick **mutation test** —
temporarily set `Epsilon = 0` (removing the fix) and ran the suite.

**All 40 tests still passed.** The test couldn't fail: by luck of rounding, thirty `0.1`s add up to
`3.0000000000000013` — *more* than 3 — so the station became Ready with or without the fix.

A short script listed which tick counts actually fall short (`8, 9, 10, 11, 47, …`). The test was changed to a
1-second cook time with 10 ticks of `0.1`, and a matching test was added for the level timer.
With `Epsilon = 0` both tests now fail; with the fix in place all 41 pass.

### Lesson

A green test only proves something if it can also go red. For any test that guards a fix, break the fix
on purpose once and confirm the test fails. This step is now part of the workflow in `AGENTS.md`.

## 3. Other AI assumptions that needed correcting

- **"Create the repo on your GitHub"** — the AI's plan assumed it could create the GitHub repository.
  Checking `gh auth status` first showed the session had no valid GitHub token, so the repo was built locally
  and is pushed once the human creates the empty repository. Lesson: check access before promising an external action.
- **Blue-green for a mobile app** — the assignment asked for a blue-green plan, but on review it doesn't fit an
  app installed through app stores. The README explains why and uses staged rollouts for the app, keeping
  blue-green for the future backend (see `DECISIONS.md` D-003).
