# Constitution

These are the non-negotiable principles for this project. When a rule in `RULES.md` or an
instruction in `AGENTS.md` conflicts with this file, this file wins.
Changing this file needs a pull request that explains why.

## Article 1 — The player is treated fairly
Every level must be winnable without spending money. No rule may hide information
the player needs to understand why they failed.

## Article 2 — Game rules live in plain C#
All game rules (cooking, serving, scoring, levels, upgrades) live in `SizzleStreet.Core`,
which must not reference `UnityEngine`. Unity scripts only read input, call the core, and draw the result.
This keeps rules fast to test and portable.

## Article 3 — Tests come first
No rule enters `SizzleStreet.Core` without a failing test written before it (red → green → refactor).
A pull request that lowers the number of passing tests, or merges with a failing test, is rejected.

## Article 4 — Expected failures are values, not exceptions
Things a player can cause (wrong dish, station busy, not enough coins) return a result with an error code.
Exceptions are only for programmer mistakes (null arguments, negative time steps).

## Article 5 — Determinism
Core logic never reads the clock or a random source directly. Time is passed in as `Tick(deltaSeconds)`,
and randomness (when added) must take a seed. The same inputs always give the same outputs.

## Article 6 — Security and privacy
No secrets, keys or tokens in the repository, logs or build output. The MVP collects no personal data.
Any future analytics or backend must be opt-in and documented in `DECISIONS.md` before it is built.

## Article 7 — Humans own decisions
AI assistants may propose code and options, but every significant choice is recorded in `DECISIONS.md`
with the alternatives considered, and every merged change is reviewed by a human.

## Article 8 — Ask for missing pictures, do not make them up
The project owner makes the game's pictures. When a picture is missing or not good enough, an AI assistant
tells the owner which one is needed (file name, what it shows, and the prompt) and does not spend effort on
drawing or faking a replacement. Cutting out, resizing and placing the owner's pictures is fine.
