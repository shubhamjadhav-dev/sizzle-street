# Sizzle Street (working title)

An original time-management cooking game for Android and iOS, built with **Unity + C#**.
Cook ingredients before they burn, serve customers before they lose patience, earn coins, and upgrade your kitchen.

> Status: game rules (`SizzleStreet.Core`) are done and tested, and the game is playable in the Unity Editor (6000.7.0f1) with its own art. It also installs and opens on an Android 15 phone; full play-testing there is next.
> Progress is saved on the device. A short tutorial teaches the game, and it has its own sounds and music. Monetisation is next.
>
> **New to Unity? Start with [`docs/UNITY_GUIDE.md`](docs/UNITY_GUIDE.md).**

## Repository layout

| Path | Purpose |
|---|---|
| `src/package.json` | Makes `src/` a local Unity package ("Install package from disk") |
| `src/SizzleStreet.Core/` | Engine-free game rules (netstandard2.1, C# 9 — works in Unity 2021.3+) |
| `unity/Assets/Scripts/` | The screens you see: shop, kitchen and results |
| `art/` | Artwork source; `node art/build.mjs` turns it into the PNGs the game uses |
| `tests/SizzleStreet.Core.Tests/` | NUnit tests for the rules (141 tests, written first) |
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

## Using the core in Unity

`src/` is a local Unity package. In Unity: **Window → Package Manager → + → Install package from disk → `src/package.json`**.
Unity then compiles the same source files the tests use (see `DECISIONS.md` D-005). Full walkthrough: `docs/UNITY_GUIDE.md`.

Unity scripts drive the rules, e.g. `station.Tick(Time.deltaTime)` in `Update()`, and read `station.State` to pick what to draw.

## Deployment plan (blue-green)

### Do we need blue-green for a mobile game?

**Not for the app itself.** Blue-green means running two identical live environments and switching all
traffic from the old one (blue) to the new one (green) instantly, with instant rollback. A mobile app doesn't
work that way: the binary is installed on each player's phone through Google Play / the App Store,
store review takes hours to days, and you cannot pull an installed version back.

**Right now the MVP is fully offline**, so there is nothing to blue-green deploy. What we use instead:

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
