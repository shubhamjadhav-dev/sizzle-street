# AGENTS.md

Instructions for AI coding agents (Claude Code, Copilot, Cursor, etc.) working in this repository.
Read `CONSTITUTION.md` first, then `RULES.md`. This file says *how to work*; those say *what must hold*.

## Project map

| Path | What it is |
|---|---|
| `src/SizzleStreet.Core/` | Pure C# game rules (netstandard2.1, no UnityEngine) |
| `unity/Assets/Scripts/` | Unity screens and input; compiled by Unity, not by `dotnet` |
| `src/package.json` | Makes `src/` a local Unity package |
| `tests/SizzleStreet.Core.Tests/` | NUnit tests for the core (net8.0) |
| `unity/` | Unity project. Commit `.meta` files; never commit `Library/`, `Temp/`, `Logs/` |
| `art/` | Artwork source. Drawn pictures: edit `sprites.mjs`. Painted pictures: put the source in `art/incoming/` (not in git) and run `node art/import.mjs`; never edit `art/painted/` by hand. Then run `node art/build.mjs`; never edit the PNGs in `unity/Assets/Resources/Art/` by hand |
| `audio/` | Sound source. Edit `sounds.mjs`, then run `node audio/build.mjs`; never edit the WAVs in `unity/Assets/Resources/Sounds/` by hand |
| `.github/workflows/tests.yml` | CI: runs the tests on every pull request |
| `PRD.md` | Problem, users, features, use cases |
| `DECISIONS.md` | Options considered and choices made |
| `research/cooking-madness/` | Case study and master plan. **Before planning new features, read `game-plan/GAME_PLAN.md`**; update its progress table with the work |

## Commands

```bash
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
```

## Workflow for every change

1. Find the use case in `PRD.md` the change belongs to. If there is none, stop and ask.
2. Write or update a test that fails for the right reason. Run it and see it fail.
3. Write the smallest code that makes it pass. Run the full test suite.
   For a test that guards a bug fix, break the fix on purpose once and confirm the test goes red (see `PROMPTS.md`).
4. Refactor only with all tests green.
5. If you chose between real alternatives, add an entry to `DECISIONS.md`.
6. Keep the change scoped to what was asked. Do not reformat unrelated files.

## Things agents must not do

- Do not add `using UnityEngine;` (or any Unity type) to `src/SizzleStreet.Core`.
- Do not read `DateTime.Now`, `Time.time` or `Random` inside the core (see Constitution Art. 5).
- Do not delete, skip (`[Ignore]`) or weaken a test to make the build pass.
- Do not commit secrets, `.env` files, signing keys or keystores.
- Do not push to `main` directly or merge your own pull request.
- Do not copy names, art, characters, music or levels from existing commercial games.

## When unsure

Say so in the pull request description instead of guessing, and list the assumption you made.
