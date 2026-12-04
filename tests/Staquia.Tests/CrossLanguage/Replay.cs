namespace Nona9614.Staquia.Tests.CrossLanguage;

/// <summary>A row of the list replays.</summary>
public sealed class TaskRow(int id, string position = "") : IPositioned<int>
{
    public int Id { get; } = id;

    public string Position { get; set; } = position;
}

/// <summary>Helpers of the replays: the systems of the fixtures and the encoders of their results, like the
/// JavaScript, Rust and Python ones.</summary>
internal static class Replay
{
    internal static IEnumerable<string[]> Rows(string name) =>
        File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", name)).Select(line => line.Split('\t'));

    /// <summary>The systems of <c>tests/fixtures/shared.ts</c>, by index, without noise.</summary>
    internal static Staquia FixtureSystem(string index) => index switch
    {
        "0" => Staquia.Create('!', 'a', 'z', 5, 15, 0.15),
        "1" => Staquia.Create('!', 'a', 'z', 4, 12, 0.15),
        "2" => Staquia.Create('!', '°', 'ұ', 5, 15, 0.15),
        "3" => Staquia.Create('!', 'a', 'z', 2, 3, 0.15),
        "4" => Staquia.Create('0', '1', '9', 3, 6, 0.3),
        "5" => Staquia.Create('!', 'a', 'c', 3, 8, 0.1),
        "6" => Staquia.Create('!', 'a', 'z', 1, 31, 0),
        "7" => Staquia.Ascii(noise: Noise.Off),
        "8" => Staquia.UrlSafe(noise: Noise.Off),
        "9" => Staquia.Base36(noise: Noise.Off),
        "10" => Staquia.FromCharacters("0bcdfghjklmnpqrstvwxyz", 3, 8, 0.1),
        _ => throw new ArgumentException(index),
    };

    /// <summary>The position string, or the kind of error, like the JavaScript <c>encode</c>.</summary>
    internal static string Encode(PositionResult result) => result.TryGetValue(out var position, out var error)
        ? position.ToString()
        : error switch
        {
            ThresholdReachedError threshold => $"!threshold:{threshold.Position}",
            CollisionRiskError risk => $"!collision:{risk.Position}:{risk.Random}",
            SystemOverflowError => "!overflow",
            InvalidCharacterError invalid => $"!invalid:{invalid.Index}",
            SystemMismatchError => "!mismatch",
            _ => throw new InvalidOperationException(error.Message),
        };

    /// <summary>The kind of a list error as JavaScript writes it.</summary>
    internal static string Kind(LexicalErrorKind kind) => kind switch
    {
        LexicalErrorKind.NotFound => "not-found",
        LexicalErrorKind.NotAdjacent => "not-adjacent",
        LexicalErrorKind.Position => "position",
        LexicalErrorKind.InvalidId => "invalid-id",
        LexicalErrorKind.DuplicateId => "duplicate-id",
        _ => "not-ordered",
    };

    internal static string Outcome<T>(Result<T, LexicalError> result) => result.IsOk ? "ok" : $"err:{Kind(result.Error.Kind)}";

    /// <summary>The sorted ids of the affected items, or the kind of the error.</summary>
    internal static string Affected(Result<IReadOnlyList<LexicalItem<int, TaskRow>>, LexicalError> result) => result.IsOk
        ? "ok:" + string.Join(",", result.Value.Select(item => item.Id).OrderBy(id => id))
        : $"err:{Kind(result.Error.Kind)}";

    /// <summary>The ids and positions of the list; the value always holds the same position as the item.</summary>
    internal static string State(LexicalList<int, TaskRow> items)
    {
        Assert.All(items, item => Assert.Equal(item.Position.ToString(), item.Value.Position));
        return string.Join(",", items.Select(item => $"{item.Id}={item.Position}"));
    }

    /// <summary>A move with optional neighbors (<c>"id,after,before"</c>). Without either, C# has no call to make (the
    /// compiler requires a neighbor): it is the error JavaScript returns.</summary>
    internal static string Move(LexicalList<int, TaskRow> items, string arguments)
    {
        var parts = arguments.Split(',');
        var id = int.Parse(parts[0], global::System.Globalization.CultureInfo.InvariantCulture);
        int? after = parts[1].Length > 0 ? int.Parse(parts[1], global::System.Globalization.CultureInfo.InvariantCulture) : null;
        int? before = parts[2].Length > 0 ? int.Parse(parts[2], global::System.Globalization.CultureInfo.InvariantCulture) : null;
        return (after, before) switch
        {
            ({ } a, { } b) => Outcome(items.Move(id, a, b)),
            ({ } a, null) => Outcome(items.MoveAfter(id, a)),
            (null, { } b) => Outcome(items.MoveBefore(id, b)),
            _ => items.Contains(id) ? "err:position" : "err:not-found",
        };
    }

    internal static int Int(string text) => int.Parse(text, global::System.Globalization.CultureInfo.InvariantCulture);
}
