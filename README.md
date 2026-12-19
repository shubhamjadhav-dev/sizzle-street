# Sizzle Street

A time-management cooking game for Android, built with **Unity + C#**, with its own art, sounds and music.
Cook food before it burns, serve customers before they lose patience, earn coins, and watch your restaurant grow.

[![Tests](https://github.com/shubhamjadhav-dev/sizzle-street/actions/workflows/tests.yml/badge.svg?branch=main)](https://github.com/shubhamjadhav-dev/sizzle-street/actions/workflows/tests.yml)

![The kitchen during a shift with all five foods: two customers have part of their orders while fries cook](docs/images/kitchen.png)

![The start screen with coins, diamonds, the chef level, the kitchen upgrades and the Open kitchen button](docs/images/start.png)

## Play it on an Android phone

You need Android 8.0 or newer and a 64-bit (ARM64) phone.

1. Download the `.apk` file from the [Releases page](https://github.com/shubhamjadhav-dev/sizzle-street/releases).
2. Open the file on your phone. Android will ask you to allow installing apps from your browser or file manager.
3. Open **Sizzle Street**. A short practice round shows you how to play.

This is an early test version, not yet on Google Play. It works offline. Ads only play when you ask for one for a small reward, and nothing is sent to the ad service unless you agree first.

## How to play

1. Look at what each customer wants. The bar next to the order is their patience.
2. Tap the ingredients in the drawers at the bottom. Patties and sausages go on the grill, potatoes into the fryer, and buns straight onto a plate.
3. When the food says **READY!**, tap it. It goes to its own plate. Each dish has three plates, so you can cook ahead. Cola is poured at its own machine, and smoothies at the blender. Wait too long and it burns.
4. Tap finished food to serve it. In a big order you can serve each dish as soon as it is ready, and get paid for it.
5. A shift lasts 90 seconds and has three goals. Each goal you reach gives a star and 15 coins. You keep everything you earn, and there is nothing to lose. Before a shift you can add boosters for coins, such as 20 more seconds.
6. Coins buy kitchen upgrades. Tap **Elite** for stronger ones that cost diamonds; you never need them to play. Cooking also gives experience, and a higher chef level unlocks hot dogs, cola, smoothies, onion rings, tacos and pizza. Every recipe and machine can be improved.
7. Tap **Today** for the gift of the day and three small tasks. The gift is never lost if you miss a day.
8. Tap **Menu** to choose what your restaurant sells.

Serve quickly for bigger tips, and serve several dishes in a row for a combo.

## Status

| Part | State |
|---|---|
| Shifts with goals and stars, boosters, chef level, own menu, recipe, machine and elite upgrades, daily gift and tasks, saved progress | Done |
| Tutorial, art, sounds and music | Done |
| Android | Test version, tried on one Android 15 phone |
| iOS | Planned, not built yet |
| Rewarded ads and diamond packs | Work with test ads and a test store; not set up with real accounts yet (`DECISIONS.md` D-015) |

## Open the project in Unity

1. Install [Unity Hub](https://unity.com/download) and Unity **6000.7.0f1**. Tick **Android Build Support** if you want to build the app.
2. Clone this repository.
3. In Unity Hub, choose **Add project from disk** and pick the `unity` folder.
4. Open `Assets/Scenes/SampleScene` and press **▶ Play**.

To build the Android app, use the menu **Sizzle Street → Build Android test app**. The result is `unity/Builds/SizzleStreet-test.apk`.

New to Unity? [`docs/UNITY_GUIDE.md`](docs/UNITY_GUIDE.md) explains everything step by step.

## Repository layout

| Path | Purpose |
|---|---|
| `src/package.json` | Makes `src/` a local Unity package ("Install package from disk") |
| `src/SizzleStreet.Core/` | Engine-free game rules (netstandard2.1, C# 9 — works in Unity 2021.3+) |
| `unity/Assets/Scripts/` | The screens you see: start, menu, kitchen, results and diamond shop |
| `art/` | Artwork source; `node art/import.mjs` cleans new painted pictures, `node art/build.mjs` writes the PNGs the game uses |
| `audio/` | Sound source; `node audio/build.mjs` turns it into the WAVs the game uses |
| `tests/SizzleStreet.Core.Tests/` | NUnit tests for the rules (335 tests, written first) |
| `docs/UNITY_GUIDE.md` | Step-by-step Unity guide for beginners |
| `unity/` | The Unity project (Universal 2D template, Unity 6000.7.0f1) |
| `PRD.md` | Problem, users, features, use cases with error flows |
| `CONSTITUTION.md`, `AGENTS.md`, `RULES.md`, `CLAUDE.md` | Principles and rules for humans and AI agents |
| `DECISIONS.md` | Options considered and what was chosen |
| `PROMPTS.md` | Prompt improvements and an AI mistake that was caught |
| `.github/workflows/tests.yml` | Runs the tests on every pull request |
| `.github/dependabot.yml` | Weekly dependency updates (NuGet + GitHub Actions) |

## Run the tests

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet test --configuration Release
```

## How the rules and Unity fit together

The game rules in `src/` know nothing about Unity, so they can be tested quickly without it. The Unity project already
includes `src/` as a local package and compiles the same source files the tests use (see `DECISIONS.md` D-005).

Unity scripts drive the rules, e.g. `station.Tick(Time.deltaTime)` in `Update()`, and read `station.State` to pick what to draw.

## Deployment plan (blue-green)

### Do we need blue-green for a mobile game?

**Not for the app itself.** Blue-green means running two identical live environments and switching all
traffic from the old one (blue) to the new one (green) instantly, with instant rollback. A mobile app doesn't
work that way: the binary is installed on each player's phone through Google Play / the App Store,
store review takes hours to days, and you cannot pull an installed version back.

**Right now the game has no server of its own**, so there is nothing to blue-green deploy. What we use instead:

| What | Strategy |
|---|---|
| Android app | Play Console **staged rollout**: internal test → closed test → 1% → 5% → 20% → 50% → 100%, watching crash-free rate (≥ 99.5%) at each step. **Halt rollout** if it drops. |
| iOS app | TestFlight → App Store **phased release** (7 days), **pause** if crash-free rate drops. |
| Risky features | Ship behind a remote-config flag, off by default; turn on gradually; turn off without a new build. |
| Rollback | Stores can't roll back installs: halt the rollout and ship a hotfix with a higher version code. |

### When blue-green *does* apply: the future backend

When we add a backend (leaderboards, cloud save, remote config), it will use blue-green:

1. **Two environments**, *blue* (live) and *green* (idle), each a container service behind one load balancer / API gateway (e.g. `api.example.com`).
2. **Deploy** the new version to *green*. Run smoke tests and the API contract tests against green's private URL.
3. **Backward compatibility:** old app versions stay installed for months, so green must still serve every API version that supported app builds use. Database changes follow *expand → migrate → contract*, so blue and green can share one database.
4. **Switch** the load balancer from blue to green (optionally 10% → 50% → 100%).
5. **Watch** error rate and latency for 30 minutes. If they cross the alert threshold, **switch back to blue** (one change, under a minute).
6. **Keep blue** unchanged until the next release; it becomes the next idle environment.

## Contributing

Read `AGENTS.md` before contributing. Every change goes through a pull request, needs green CI, and a test written first.

## License

No license has been chosen yet, so please ask before reusing the code, art or sounds.
The font Lilita One is under the [SIL Open Font License](unity/Assets/Resources/Fonts/LilitaOne-OFL.txt).
