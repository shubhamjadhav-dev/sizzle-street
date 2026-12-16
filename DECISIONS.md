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
