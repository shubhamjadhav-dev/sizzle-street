# RULES.md — coding rules

Concrete, checkable rules for humans and AI agents. The principles behind them are in `CONSTITUTION.md`.

## C# style
- C# 9 (the highest version Unity 2021.3+ supports fully). Nullable reference types enabled.
- One public type per file; file name = type name.
- `PascalCase` for types, methods and properties; `_camelCase` for private fields; `camelCase` for locals.
- Prefer `sealed` classes and read-only properties. Mutate state only through methods.
- No `public` fields. No static mutable state.

## Game rules (core)
- Time is in seconds, as `double`. Every `Tick(double deltaSeconds)` throws `ArgumentOutOfRangeException` for negative, NaN or infinite values.
- Comparisons of accumulated time use a small tolerance (`TimeMath.Epsilon`) so that many small ticks behave the same as one big one.
- Coins are `int` and never negative.
- Player-caused failures return a result type with an error enum (`StartResult`, `ServeResult`, `PurchaseResult`, …). Never throw for them.
- Validate constructor arguments and throw `ArgumentException`/`ArgumentNullException` with the parameter name.

## Tests
- NUnit. Test class = `<TypeUnderTest>Tests`. Test name = `Method_Condition_ExpectedResult`.
- One behaviour per test, Arrange / Act / Assert.
- Every error flow in `PRD.md` has at least one test.
- Tests must not depend on wall-clock time, file system or network.

## Git and pull requests
- Branch from `main`; open a pull request; CI must be green before merge.
- Commit messages: imperative mood, ≤ 72 characters in the subject line.
- Dependabot pull requests are reviewed like any other change.

## Security
- Never log or hardcode secrets. Signing keys and store credentials live only in CI secrets.
- Treat save files and remote config as untrusted input: validate before use.
