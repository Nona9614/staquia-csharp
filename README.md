# Staquia for .NET

Short lexicographic positions for ordered lists: moving an item writes one row.

> **Work in progress.** This is the C# version of [staquia](https://github.com/Nona9614/staquia-js), being ported from the
> JavaScript library (0.8.0), the [Rust crate](https://github.com/Nona9614/staquia-rust) (0.3.1) and the
> [Python package](https://github.com/Nona9614/staquia-python) (0.1.1). It is not on NuGet yet.

- Zero dependencies, for `netstandard2.0` (also .NET Framework 4.6.1+) and `net10.0`.
- The same positions as the JavaScript, Rust and Python libraries, checked with more than 50,000 recorded operations.

Staquia gives every item of a list a short string **position**: sorting the positions gives the order of the list. When
an item is moved only **its own** position changes, so a reordered list stored in a database writes one row.

The guides are at the [documentation site](https://nona9614.github.io/staquia/#view=get-started&lang=csharp).

## License

[MIT](LICENCE)
