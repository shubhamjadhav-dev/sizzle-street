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
