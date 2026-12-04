# Staquia for .NET

Short lexicographic positions for ordered lists: moving an item writes one row. Zero dependencies, for
`netstandard2.0` and `net10.0`, and the same positions as the JavaScript, Rust and Python libraries.

- Start with [`Staquia`](api/Nona9614.Staquia.Staquia.yml) (a number system and its positions) and
  [`LexicalList<TId, TItem>`](api/Nona9614.Staquia.LexicalList-2.yml) (a list that keeps the positions of your objects
  in sync).
- Every operation that can fail returns a [`Result<T, TError>`](api/Nona9614.Staquia.Result-2.yml), with the error as
  a record that derives from [`StaquiaError`](api/Nona9614.Staquia.StaquiaError.yml).
- The guides (how positions work, using them in a database, error handling) are at the
  [documentation site](https://nona9614.github.io/staquia/#view=get-started&lang=csharp), and the examples in the
  [README](https://github.com/Nona9614/staquia-csharp#readme).

```bash
dotnet add package Staquia
```
