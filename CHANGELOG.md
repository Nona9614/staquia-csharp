# Staquia (C#) Changelog

Select a version below to view the changelog history:

- [Staquia 0.4.0](#v040) **Current**
- [Staquia 0.3.0](#v030)
- [Staquia 0.2.0](#v020)
- [Staquia 0.1.0](#v010)

## V0.4.0

The same positions as 0.3.0, the JavaScript library 0.10.0, the Rust crate 0.6.0, the Python package 0.2.0, the Java library 0.3.0, the Swift package 0.2.0 and the Go module 0.1.0.

- `Result<T, TError>` gets the helpers of Rust's `Result`: `Map`, `MapErr`, `AndThen`, `OrElse`, `UnwrapOr`, `UnwrapOrElse`, `IsOkAnd`, `IsErrAnd`, `Inspect` and `InspectErr`, like the JavaScript library 0.10.0. On a `default` result the ones that need its error throw an `InvalidOperationException`, like `Match`.

## V0.3.0

The same positions as 0.2.0, the JavaScript library 0.9.0, the Rust crate 0.5.0, the Python package 0.1.2, the Java library 0.2.0, the Swift package 0.2.0 and the Go module 0.1.0.

- `list.MoveTo(id, after, before)` takes optional neighbors (`int?`, or a nullable reference id), as they come from a request: it picks `Move`, `MoveAfter` or `MoveBefore`.
- README: the shared database section and package table, which id `Repair` takes when the move goes to the top.
- The not-ordered error of `Load` names the two positions as they were received, and tells first to check that the database compares positions byte by byte (Postgres: `COLLATE "C"`): rows read with `ORDER BY position` come out of order with a wrong collation, and `untrusted: true` would hide that. Before, it only suggested `untrusted: true`.
- README: the retry when two users move into the same gap (roll back, read again, move again); a position never equals a string, compare `ToString()`.

## V0.2.0

**Breaking:** the namespace is now `Nona.Staquia` (it was `Nona9614.Staquia`). Replace `using Nona9614.Staquia;` with `using Nona.Staquia;`; the package is still `Staquia` and the positions are the same.

- **Interfaces, like the JavaScript library:** `Staquia` implements `IForger`, `ISpacer`, `IOverflowVerifier` and `IConfigurableNoise<Staquia>`, and `LexicalList<TId, TItem>` implements `IListReader`, `IListEditor` and `IListSpacer`, so code can depend on them and swap the implementation. Nothing changes for code that uses the classes.
- Inside, the system is given to the forgers and the modules through interfaces (`IComplexSystem` with `INumberSystem` and `IAlgorithms`, `IDigits` for the numbers) instead of the classes, and the lists create their positions through `IForger` and `ISpacer`. The positions are the same.
- The package has the Staquia icon, and the README and the API reference show it.

## V0.1.0

The first version: the same positions as the JavaScript library 0.8.0, the Rust crate 0.3.1 and the Python package 0.1.1.

- **Systems:** `Staquia.Create(zero, first, last, ln, lz, threshold, noise)` and `FromCharacters(characters, ...)` (a `CreateException`, an `ArgumentException`, for an invalid configuration, with the same rules and messages as the other languages), `TryCreate` and `TryFromCharacters` that return the `CreateError` instead, and the presets `Default`, `Alphabet`, `Ascii`, `UrlSafe` and `Base36` with named overrides. A system is immutable and safe to share between threads.
- **Positions:** `Start`, `Next`, `Previous`, `Core`, `Forge` and `FromDigits` return a `Result<Position, PositionError>`; `Position` is an immutable value that compares and hashes like its string. `Spread`, `StackRoom`, `HasOverflow`, `IsThresholdReached`, `IsCollisionRisk` and `Owns`.
- **Results and errors:** `Result<T, TError>` is a struct with `TryGetValue`, `Match`, `Expect` and `Unwrap` (a last resort); the errors are records (`SystemOverflowError`, `ThresholdReachedError`, `CollisionRiskError`, `SystemMismatchError`, `InvalidCharacterError`, `LexicalError`, `CreateError`) that match in `switch` patterns. A move to C# unions is planned once they are standard (likely .NET 12).
- **Lists:** `LexicalList<TId, TItem>` for values that implement `IPositioned<TId>` or with the functions that read them: `AddLast`, `AddFirst`, `Move`, `MoveAfter`, `MoveBefore`, `Remove`, `Load` (trusted or `untrusted`), `Sort` (stable), `Rebalance` and `Repair`, with items linked like `LinkedListNode`.
- **Noise:** `Noise.Off`, `Low` and `High`, SplitMix64 per thread seeded from `RandomNumberGenerator`, `Staquia.NoiseSeed(seed)` for tests, and `Deterministic()` / `Noisy()`.
- **Package:** `netstandard2.0` and `net10.0`, zero dependencies, nullable annotations, XML docs, SourceLink and deterministic builds; tested on .NET 10 and on .NET Framework 4.8. The API reference is built with DocFX, and releases are published by GitHub Actions with NuGet trusted publishing (no API key).
- **Tests:** the JavaScript specs ported with the same names, every README example compiled and run, and the cross-language fixtures replayed: 33,229 positions, 12,712 list operations and 7,334 seeded noisy operations, identical to JavaScript.
