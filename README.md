<img src="https://nona9614.github.io/staquia/brand/staquia.svg" alt="" width="72" align="right" />

# Staquia for .NET

[![NuGet](https://img.shields.io/nuget/v/Staquia.svg)](https://www.nuget.org/packages/Staquia)
[![CI](https://github.com/Nona9614/staquia-csharp/actions/workflows/ci.yml/badge.svg)](https://github.com/Nona9614/staquia-csharp/actions/workflows/ci.yml)
[![API](https://img.shields.io/badge/API-reference-blue.svg)](https://nona9614.github.io/staquia-csharp/api/Nona.Staquia.html)
![targets](https://img.shields.io/badge/.NET-netstandard2.0%20%7C%20net10.0-blue.svg)
![dependencies](https://img.shields.io/badge/dependencies-0-brightgreen.svg)
[![license](https://img.shields.io/badge/license-MIT-blue.svg)](#license)

Short lexicographic positions for ordered lists: moving an item writes one row.

- Zero dependencies, for `netstandard2.0` (also .NET Framework 4.6.1+) and `net10.0`, with nullable annotations, XML docs and SourceLink.
- Nothing throws for a failed operation: every one returns a `Result` you check, with the error as a record you can match.
- The same positions in all seven languages, checked with more than 50,000 recorded operations.

Staquia is a configurable, zero dependency, lexicographic **position** algorithm. It solves the reinsertion and sorting problem of long lists: every item stores a short string position, and sorting those strings gives the order of the list.

When an item is moved, only **its own** position changes, the surrounding items never need to be updated. This makes it ideal for lists and tables stored in a database, where reordering one row should mean writing one row.

To have a full detailed explanation you can go to the [documentation site](https://nona9614.github.io/staquia/#view=get-started&lang=csharp) (how positions work, using them in a database, error handling), and every type and member is in the [API reference](https://nona9614.github.io/staquia-csharp/api/Nona.Staquia.html).

<!-- stq:begin libraries -->
This package is the C# version of Staquia, which exists in seven languages. For the same system and operations all of them create **the same positions**, so an ASP.NET server can read and write the positions stored by a JavaScript app. The tests of the repository replay more than 50,000 operations recorded with the JavaScript library and assert the same strings.

| Language | Package | Latest version |
| -------- | ------- | -------------- |
| JavaScript | [staquia on npm](https://www.npmjs.com/package/staquia) | [![latest JavaScript version](https://img.shields.io/npm/v/staquia?label=npm)](https://www.npmjs.com/package/staquia) |
| Rust | [staquia on crates.io](https://crates.io/crates/staquia) | [![latest Rust version](https://img.shields.io/crates/v/staquia?label=crates.io)](https://crates.io/crates/staquia) |
| Python | [staquia on PyPI](https://pypi.org/project/staquia/) | [![latest Python version](https://img.shields.io/pypi/v/staquia?label=PyPI)](https://pypi.org/project/staquia/) |
| C# (this one) | [Staquia on NuGet](https://www.nuget.org/packages/Staquia) | [![latest C# version](https://img.shields.io/nuget/v/Staquia?label=NuGet)](https://www.nuget.org/packages/Staquia) |
| Java | [io.github.nona9614:staquia on Maven Central](https://central.sonatype.com/artifact/io.github.nona9614/staquia) | [![latest Java version](https://img.shields.io/maven-metadata/v?metadataUrl=https%3A%2F%2Frepo1.maven.org%2Fmaven2%2Fio%2Fgithub%2Fnona9614%2Fstaquia%2Fmaven-metadata.xml&label=Maven%20Central)](https://central.sonatype.com/artifact/io.github.nona9614/staquia) |
| Swift | [staquia-swift (Swift Package Manager)](https://github.com/Nona9614/staquia-swift) | [![latest Swift version](https://img.shields.io/github/v/tag/Nona9614/staquia-swift?sort=semver&label=tag)](https://github.com/Nona9614/staquia-swift) |
| Go | [github.com/Nona9614/staquia-go](https://pkg.go.dev/github.com/Nona9614/staquia-go) | [![latest Go version](https://img.shields.io/github/v/tag/Nona9614/staquia-go?sort=semver&label=tag)](https://pkg.go.dev/github.com/Nona9614/staquia-go) |
<!-- stq:end libraries -->

- [Install](#install)
- [Quick start](#quick-start)
- [How positions work](#how-positions-work)
- [Creating a system](#creating-a-system) (and [presets](#presets))
- [Positions](#positions)
- [Results and errors](#results-and-errors)
- [Lexical list](#lexical-list)
- [Storing positions in a database](#storing-positions-in-a-database)
- [Concurrent edits (noise)](#concurrent-edits-noise)
- [Differences with JavaScript](#differences-with-javascript)

## Install

```bash
dotnet add package Staquia
```

## Quick start

Any class with an `Id` and a `Position` string works: implement `IPositioned<TId>`, or pass the functions that read them (for an EF Core entity you don't want to change, see [Lexical list](#lexical-list)).

```csharp
using Nona.Staquia;

var tasks = new LexicalList<int, TaskRow>(Staquia.Alphabet());

// Every operation returns a Result: TryGetValue gives the value, or what failed
foreach (var (id, title) in new[] { (1, "Write"), (2, "Review"), (3, "Publish") })
{
    if (!tasks.AddLast(new TaskRow { Id = id, Title = title }).TryGetValue(out _, out var error))
        Console.WriteLine(error.Message); // for example a repeated id
}

// Moves "Publish" between "Write" and "Review": only its position changes, save this one row
if (tasks.Move(3, after: 1, before: 2).TryGetValue(out var moved, out var moveError))
    Console.WriteLine($"{moved.Value.Title} is the only row to save");
else
    Console.WriteLine(moveError.Message); // for example a gap with no room left

public sealed class TaskRow : IPositioned<int>
{
    public int Id { get; init; }
    public string Title { get; init; } = "";
    public string Position { get; set; } = "";
}
```

Every new position ends with one random digit, the low noise of the presets (see [Concurrent edits](#concurrent-edits-noise)): `"mmmmm"`, `"mmmmn"` and `"mmmmo"` with a random letter each, and the moved task a position between the first two.

## How positions work

A system has a zero character and a range of characters from `first` to `last`: they are the digits of a number system of base `(last - first) + 2`. A position is a number written with those digits, split in two sections:

- `N`, of a fixed length `ln`: stacking an item before or after the list adds or subtracts `1` here, so positions never get longer.
- `Z`, of up to `lz` digits: moving an item between two adjacent positions takes the middle value here, one digit longer.

Positions compare exactly as their strings, so a database sorts them with a plain `ORDER BY position`. Moving items again and again into the same gap makes positions grow: the system warns at the **threshold** length and fails at the **overflow** length, and the list can then be repaired around that item (`Repair`, only the positions near it spaced again) or rebalanced (every position spaced again).

## Creating a system

```csharp
// The alphabet: '!' is 0, 'a' is 1 and 'z' is 26, a base 27 system
var alphabet = Staquia.Create('!', 'a', 'z', ln: 5, lz: 15, threshold: 0.15);
Console.WriteLine((alphabet.Base, alphabet.MaxLength, alphabet.ThresholdLength)); // (27, 20, 17)
```

`Create` checks the configuration once and throws a `CreateException` (an `ArgumentException`) when it breaks a rule, the same rules and messages as the other libraries:

- the characters are not `zero < first <= last`, or one is a surrogate (the range can't include `U+D800` to `U+DFFF`), so C#, JavaScript, Rust, Python, UTF-8 and UTF-16 compare them in the same order,
- `ln` or `lz` is below `1`, or `ln + lz` is above `32` (`Staquia.LengthLimit`),
- the threshold factor is not from `0` to `1`,
- the noise doesn't leave 2 digits of `lz` for the order.

A configuration written by hand can only fail by a bug, so `Create` is enough. For one that comes from your settings or your users, `TryCreate` gives the `CreateError` instead:

```csharp
if (Staquia.TryCreate('!', 'a', 'z', settings.Ln, settings.Lz, 0.15, out var system, out var error))
    UseSystem(system);
else
    Console.WriteLine(error.Message); // "The lengths must be ln >= 1, lz >= 1 and ln + lz <= 32 (got ln = 0, lz = 15)."
```

### Presets

Ready to use systems, no parameters to choose. Change any of them with named arguments: `Staquia.UrlSafe(ln: 6, noise: Noise.High)` (an invalid change throws a `CreateException`).

| Preset | Characters | Base | Start | Pick it when |
| --- | --- | --- | --- | --- |
| `Staquia.Ascii()` | `!` + printable ASCII from `#` to `~` without `'`, `\` and `` ` `` | 90 | `PPPPP!` | you want plain ASCII: the most compact per byte, nothing to escape in JSON, SQL or logs |
| `Staquia.UrlSafe()` | `-`, `0`-`9`, `A`-`Z`, `_`, `a`-`z` | 64 | `VVVVV-` | positions go in URLs, file names or HTML ids |
| `Staquia.Base36()` | `0`-`9`, `a`-`z` | 36 | `iiiii0` | the column is case insensitive (SQL Server's and MySQL's defaults) or keys must be alphanumeric |
| `Staquia.Alphabet()` | `!` + `a`-`z` | 27 | `mmmmm!` | you want to read them in logs and docs (every example here uses it) |
| `Staquia.Default()` | `!` + `°` to `ұ` | 1027 | `ʰʰʰʰʰ!` | the shortest in characters (PostgreSQL `varchar(n)` counts characters) |

Every preset has `ln = 5`, `lz = 20` (positions up to 25 characters, a `varchar(25)` column), a threshold of `0.15` and low noise. The start positions of the table are without the noise.

Any other set of characters works too, not only a range: `Staquia.FromCharacters(characters, ln, lz, threshold)` takes the zero followed by every digit, sorted by their code.

```csharp
// The digits without the vowels: '0' is the zero, base 22
var noVowels = Staquia.FromCharacters("0bcdfghjklmnpqrstvwxyz", 5, 15, 0.15);
```

A system is immutable and safe to share between threads: create one when your app starts and reuse it.

## Positions

```csharp
var system = Staquia.Create('!', 'a', 'z', 5, 15, 0.15);

// Every function returns a Result: check it to get the position, or what failed
if (system.Start().TryGetValue(out var start, out var error)                // the middle digit, as much room before as after
    && system.Next(start).TryGetValue(out var after, out error)
    && system.Core(start, after).TryGetValue(out var core, out error))      // between both, in either order
{
    Console.WriteLine($"{start} {core} {after}"); // mmmmm! mmmmmn mmmmn!
}
else
{
    Console.WriteLine(error.Message);
}

// From a stored string; shorter strings are completed with zeroes to the right
var forged = system.Forge("xy");
Console.WriteLine(forged.IsOk ? forged.Value.ToString() : forged.Error.Message); // xy!!!!
```

A `Position` is an immutable value: its digits and the meaning of them (the characters of its system and `ln`), with no reference to the system, so it can be compared (`<`, `>`, `==`), hashed and shared freely. `ToString()` is the value to store and `Length` its length. A position never equals a string (`position.Equals("mmmmm")` is just `false`): compare `position.ToString() == "mmmmm"`. `position.N`, `position.Z` and `position.Digits` give its digits, and `system.FromDigits(digits)` creates a position back from them. To add your own methods, write extension methods.

## Results and errors

Every operation that can fail returns a `Result<T, TError>`: an Ok with its `Value`, or an Err with its `Error`. Check it with `TryGetValue`, `IsOk` or `Match`, and handle the error: it tells what failed and how to fix it.

The errors are records that derive from `StaquiaError`, so a `switch` matches the ones you handle:

```csharp
var message = system.Forge("abC") switch
{
    { IsOk: true } result => $"valid {result.Value}",
    { Error: InvalidCharacterError { Index: var index } } => $"not a digit at {index}",
    { Error: var other } => other.Message,
};
Console.WriteLine(message); // not a digit at 2

// A threshold warning still has a valid position: use it, and repair the list soon
var position = system.Forge(new string('m', 17)) switch
{
    { IsOk: true } result => result.Value,
    { Error: ThresholdReachedError warning } => warning.Position,
    _ => null,
};
```

| Error | When |
| --- | --- |
| `InvalidCharacterError` | `Forge` found a character that is not a digit of the system (`Index`, `Character`) |
| `SystemOverflowError` | the position would be longer than `ln + lz` (`Length`, `Limit`), or `Next` of the last value of `N` / `Previous` of the first one (`Direction`) |
| `ThresholdReachedError` | the position reached the threshold: it is still valid (`Position`) but the list should be repaired |
| `CollisionRiskError` | the random digits of the noise didn't fit whole: the position is valid (`Position`) but more likely to collide |
| `SystemMismatchError` | the position was created by a system with another configuration |
| `LexicalError` | an operation of a list failed: its `Kind` tells why, `Id` is the item and `Cause` the position error behind it |
| `CreateError` | the configuration of a system breaks a rule (`Kind`), in `TryCreate` and inside a `CreateException` |

`PositionError` is the base of the position errors, and its `IsWarning` tells the two that still carry a valid position. When a failure can only be a bug in your code, `Expect("why it can't fail")` returns the value or throws a `StaquiaException` with your message and the error. `Unwrap()` throws without saying why: keep it as a last resort, for scripts and tests.

The helpers of Rust's `Result` run on their own case and pass the other one along, so they need no check first:

| Helper | On an Ok | On an Err |
| ------ | -------- | --------- |
| `Map(fn)` | changes the value | passes the error along |
| `MapErr(fn)` | passes the value along | changes the error, like into one of your app |
| `AndThen(fn)` | calls the next operation that can fail | passes the error along, `fn` is not called |
| `OrElse(fn)` | passes the value along | recovers with an operation that can fail |
| `UnwrapOr(fallback)`, `UnwrapOrElse(fn)` | the value | the fallback, without throwing |
| `IsOkAnd(fn)`, `IsErrAnd(fn)` | `fn(value)`, `false` | `false`, `fn(error)` |
| `Inspect(fn)`, `InspectErr(fn)` | calls `fn` with the value | calls `fn` with the error |

```csharp
var text = system.Next(position).Map(next => next.ToString()).UnwrapOr("");
var second = system.Start().AndThen(system.Next); // stops at the first error
if (system.Next(position).IsErrAnd(error => error is SystemOverflowError)) Repair();
```

## Lexical list

`LexicalList<TId, TItem>` keeps the order of your values and their positions in sync, as a doubly linked list of items found by their id. Every operation writes the new position into the changed values and returns them: in the usual case only one, the only row to save. When an operation fails, neither the list nor your values change.

| Member | |
| --- | --- |
| `AddLast(value)` / `AddFirst(value)` | adds at the end / start |
| `Move(id, after, before)` | moves between two neighbors, only the moved item changes |
| `MoveAfter(id, after)` / `MoveBefore(id, before)` | moves to the end, after the last item / to the start, before the first one |
| `MoveTo(id, after?, before?)` | the neighbors from a request, either one `null`: picks `Move`, `MoveAfter` or `MoveBefore` |
| `Remove(id)` | removes the item and gives its value back |
| `Load(values)` | loads rows already sorted by position (any `IEnumerable`, like a query), verified and not changed |
| `Load(values, untrusted: true)` | loads rows and repairs them: sorted, duplicates and invalid positions given new ones |
| `Sort(comparison)` / `Sort(comparer)` | sorts (stable) and spaces every position again from the start |
| `Rebalance()` | spaces every position again keeping the order |
| `Repair(id, reach: 8)` | spaces again only the positions around an item, to retry after its gap is full |
| `Head()` / `Tail()` | the position a new item would get at the start / end |
| `Count`, `foreach`, `Reversed()`, `list[i]`, `Find(id)`, `TryGet(id, out item)`, `Contains(id)`, `First`, `Last`, LINQ | reading |
| `Select(id)` / `Deselect()` / `Selected` | the selected item, cleared when it is removed |

Each `LexicalItem` has the `Id`, your `Value`, its `Position` and its `Previous` and `Next` items, like a `LinkedListNode<T>`. For a class you don't want to change, pass the functions that read the id and the position and write it:

```csharp
var list = new LexicalList<int, TaskEntity>(
    Staquia.Ascii(),
    id: task => task.Id,
    position: task => task.Position,
    setPosition: (task, position) => task.Position = position);
```

When a move fails because its gap is full, repair the positions around it and move again:

```csharp
var result = list.Move(id, after, before);
if (result.IsErr && result.Error.Kind == LexicalErrorKind.Position
    && list.Repair(after).TryGetValue(out var repaired, out _))
{
    SaveAll(repaired.Select(item => item.Value)); // usually 17 rows or fewer, in one transaction
    result = list.Move(id, after, before);
}
```

`Repair` takes any item next to the full gap: the item before it, or the one after it when the move goes to the top and there is no item before it.

## Storing positions in a database

<!-- stq:begin database -->
Store the position in a text column and always read the rows `ORDER BY position`. The database **must compare the positions byte by byte** (a binary collation), otherwise its order won't match the library order: many collations ignore symbols like the `!` zero, or the letter case.

| Database   | Binary collation                                            |
| ---------- | ----------------------------------------------------------- |
| PostgreSQL | `COLLATE "C"` or `COLLATE "POSIX"`                          |
| MySQL      | `utf8mb4_bin`                                               |
| SQL Server | `Latin1_General_100_BIN2_UTF8` (or any `_BIN2` collation)   |
| SQLite     | `BINARY` (the default)                                      |
| MongoDB    | The default string comparison, without a `collation` option |

```sql
-- PostgreSQL
CREATE TABLE tasks (
  id       serial PRIMARY KEY,
  list_id  integer NOT NULL,
  title    text NOT NULL,
  position varchar(25) COLLATE "C" NOT NULL,
  -- One position per list, checked at the end of the transaction
  CONSTRAINT tasks_position UNIQUE (list_id, position) DEFERRABLE INITIALLY DEFERRED
);
```

`varchar(25)` holds every position of the presets. Check the collation once when you create the table: `SELECT collation_name FROM information_schema.columns WHERE table_name = 'tasks' AND column_name = 'position'` must name a binary collation (empty means the database default, which is rarely binary). A wrong collation fails late, at the first position with a `!`: loading the rows returns a `LexicalErrorKind.NotOrdered` error that shows both positions. `untrusted: true` would hide it and rewrite positions on every load, so fix the collation instead.

Only PostgreSQL can defer the unique check to the end of the transaction. SQLite (drop `COLLATE` and `DEFERRABLE`, keep a plain `UNIQUE (list_id, position)`), MySQL and SQL Server check it row by row or statement by statement, so a `Repair` or `Rebalance` saved row by row can fail: a new position may still belong to a row saved a moment later. Save those rows in two steps in the same transaction: first `UPDATE tasks SET position = CONCAT(' ', id) WHERE id IN (...)` (on SQLite write `' ' || id`: `CONCAT` only exists since SQLite 3.44), then the new positions.

Two users who move items into the same gap at the same time can get the same position (noise makes it rare). The unique constraint rejects the second write: roll back, read the rows again and repeat the move with the new neighbors.

Read the rows `ORDER BY position` into a list with `Load(rows)`, and save only the rows each operation returns. A new row has no id until the `INSERT`, so take its position first, `list.Tail()` for the end or `list.Head()` for the top, and let the database give the id: `INSERT INTO tasks (list_id, title, position) VALUES (...) RETURNING id`. The [Database chapter](https://nona9614.github.io/staquia/#view=database&lang=csharp) has the tables for SQLite, MySQL and SQL Server, the ORM recipes and how to migrate an integer order column.
<!-- stq:end database -->

With EF Core, the same column in the model. EF Core can't declare a deferrable constraint, so on PostgreSQL it goes in the migration, `migrationBuilder.Sql("ALTER TABLE tasks ADD CONSTRAINT tasks_position UNIQUE (list_id, position) DEFERRABLE INITIALLY DEFERRED")`, and the other providers get a unique index:

```csharp
modelBuilder.Entity<TaskEntity>(task =>
{
    var position = task.Property(t => t.Position).HasMaxLength(25);
    switch (Database.ProviderName)
    {
        case "Npgsql.EntityFrameworkCore.PostgreSQL":
            position.UseCollation("C"); // the constraint is in the migration
            break;
        case "Microsoft.EntityFrameworkCore.SqlServer":
            position.UseCollation("Latin1_General_100_BIN2_UTF8");
            task.HasIndex(t => new { t.ListId, t.Position }).IsUnique();
            break;
        default: // SQLite: BINARY is the default collation
            task.HasIndex(t => new { t.ListId, t.Position }).IsUnique();
            break;
    }
});
```

## Concurrent edits (noise)

When two clients move an item into the same gap at the same time, both get the **same** position and the unique constraint of the database rejects one of the writes. With `noise` every new position ends with random digits, so both writes succeed. The default system and the presets have **low** noise; `Create` and `FromCharacters` have none unless you pass it:

```csharp
var system = Staquia.Default(noise: Noise.High);
var start = system.Start();
Console.WriteLine(start.IsOk ? start.Value.Length : 0); // 7: N and two random digits
```

| Noise | Random digits | Collision odds of two clients (default system) | Moves into one gap (default system) |
| --- | --- | --- | --- |
| `Noise.Off` (`Create`) | 0 | always the same position | 160 to 176 |
| `Noise.Low` (presets) | 1 | 1 in 1,026 | about 100 to 158 |
| `Noise.High` | 2 | 1 in about a million | about 98 to 150 |

- The two items keep an arbitrary but **stable** order: the strings never change, so every client and every `ORDER BY` sees the same one.
- Positions still sort as **plain strings**: the random digits never make a position pass its neighbor, and a position never ends with the zero.
- When the random digits don't fit whole a `CollisionRiskError` is returned with the valid position: `Repair` the list.
- Only `Start`, `Next`, `Previous` and `Core` (and so `AddLast`, `AddFirst` and `Move`) are noisy. `Rebalance`, `Sort`, `Load` and `Repair` stay deterministic.
- `system.Deterministic()` returns the same system without the random digits, `Noisy()` with them again.

The random digits come from **SplitMix64**, the same generator as the JavaScript, Rust and Python libraries, with one state per thread seeded from the operating system (`RandomNumberGenerator`), so you never need to seed it. `Staquia.NoiseSeed(42)` seeds the current thread and gives the same digits on every run and the same positions as the other languages, for tests. Never give every client the same seed (a constant or the clock), or they all draw the same digits and collide again.

## Interfaces

Like the JavaScript library, the API is split in interfaces, so your code can depend on what it uses and swap the implementation (a fake or a decorator in your tests):

- `Staquia` implements `IForger` (`Start`, `Next`, `Previous`, `Core`, `Forge`, `FromDigits`), `ISpacer` (`Spread`, `StackRoom`), `IOverflowVerifier` (`HasOverflow`, `IsThresholdReached`) and `IConfigurableNoise<Staquia>` (`Deterministic`, `Noisy`, `IsDeterministic`).
- `LexicalList<TId, TItem>` implements `IListReader` (finding, selecting and reading in order), `IListEditor` (adding, moving and removing) and `IListSpacer` (`Load`, `Sort`, `Rebalance`, `Repair`).

```csharp
// Depends on IForger only: the system in production, anything that implements it in a test
public sealed class Ordering(IForger forger)
{
    public string? Between(Position before, Position after) =>
        forger.Core(before, after).TryGetValue(out var position, out _) ? position.ToString() : null;
}
```

## Differences with JavaScript

The logic and the positions are the same; the API follows .NET conventions:

- PascalCase and the names of `LinkedList<T>`: `AddLast` / `AddFirst` instead of `push` / `unshift`, `Remove(id)` instead of `delete`, `Find(id)` and `TryGet`, `list[i]` instead of `at`, enumeration and LINQ instead of `toArray()`, `Select(id)` / `Deselect()`.
- `Move(id, after, before)`, `MoveAfter(id, after)` and `MoveBefore(id, before)` instead of the optional neighbors of `move(id, previous?, next?)`: a move always has a neighbor, checked by the compiler. `MoveTo(id, after?, before?)` takes them optional, for a request where either may be missing.
- `LexicalItem.Previous` and `Next` are the neighbor items, like `LinkedListNode<T>`, instead of their ids.
- `Load(rows, untrusted: true)` instead of `set` and `setUntrusted`; `Sort(comparison)` is stable; `Load`, `Sort`, `Rebalance` and `Repair` return the affected items.
- `Create` and `FromCharacters` throw a `CreateException` (an `ArgumentException`) for an invalid configuration, like any invalid argument in .NET; `TryCreate` and `TryFromCharacters` return the `CreateError` instead. The presets take named arguments: `Staquia.Ascii(noise: Noise.High)`.
- A system is immutable: `Deterministic()` and `Noisy()` return a system instead of switching the same one.
- The errors are records: `OverflowError` is `SystemOverflowError` (`OverflowException` is a .NET exception), and `LexicalError.Kind` is an enum (`LexicalErrorKind.NotFound`).
- `Result` is a struct with `TryGetValue`, `Match`, `Expect`, `Unwrap` and the helpers (`Map`, `MapErr`, `AndThen`, `OrElse`, `UnwrapOr`...); a `default` result is neither Ok nor an error, and the helpers that need its error throw.
- `position.Length` is the length of the stored string (`"mmmmm!"` is 6); JavaScript's `position.length` is the length measured when the position was created, which doesn't count the zeroes that complete it (5). The checks use that measured length in every language.

## Running the tests

```bash
dotnet test -f net10.0
```

The tests of the JavaScript library are ported with the same names (`tests/Staquia.Tests/Unit`, `Systems`, `Lists`, `Behavior`), and every example of this README is compiled and run by `Docs/ReadmeTests.cs`. CI also runs every test on .NET Framework 4.8, through the `netstandard2.0` build.

`tests/Staquia.Tests/CrossLanguage` replays the operations recorded in `tests/Staquia.Tests/Fixtures/*.tsv` with the JavaScript library: 33,229 positions, 12,712 list operations and 7,334 seeded noisy operations, all identical. To record them again, from the `javascript/` folder of the staquia repository:

```bash
node_modules/.bin/tsx ../rust/tests/fixtures/generate.ts
```

and copy `rust/tests/fixtures/*.tsv` to `csharp/tests/Staquia.Tests/Fixtures/`.

## License

[MIT](LICENCE)
