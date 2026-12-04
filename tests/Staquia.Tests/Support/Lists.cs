namespace Nona9614.Staquia.Tests.Support;

/// <summary>A row of the list tests.</summary>
public sealed class Value(int id, string position = "") : IPositioned<int>
{
    public int Id { get; } = id;

    public string Position { get; set; } = position;
}

/// <summary>A row whose id can be null, for the invalid id tests.</summary>
public sealed class Named(string? id) : IPositioned<string>
{
    public string Id { get; } = id!;

    public string Position { get; set; } = "";
}

/// <summary>Helpers of the list tests: the port of the Rust and Python list support (the JavaScript list specs).
/// Tests unwrap results freely: a failure there is a failed test.</summary>
internal static class Lists
{
    internal static Staquia SpecSystem() => Staquia.Create('!', 'a', 'z', 4, 12, 0.15);

    internal static LexicalList<int, Value> New() => new(SpecSystem());

    internal static LexicalList<int, Value> Create(params int[] ids)
    {
        var items = New();
        foreach (var id in ids)
        {
            items.AddLast(new Value(id)).Unwrap();
        }

        return items;
    }

    /// <summary>The position string <paramref name="offset" /> places after <c>Start</c>.</summary>
    internal static string PositionAt(int offset)
    {
        var sut = SpecSystem();
        var current = sut.Start().Unwrap();
        for (var i = 0; i < offset; i++)
        {
            current = sut.Next(current).Unwrap();
        }

        return current.ToString();
    }

    /// <summary>Moves with optional neighbors, like the JavaScript <c>move(id, previous?, next?)</c>.</summary>
    internal static Result<LexicalItem<int, Value>, LexicalError> MoveTo(LexicalList<int, Value> items, int id, int? after, int? before) =>
        (after, before) switch
        {
            ({ } a, { } b) => items.Move(id, a, b),
            ({ } a, null) => items.MoveAfter(id, a),
            (null, { } b) => items.MoveBefore(id, b),
            _ => throw new ArgumentException("A neighbor is needed."),
        };

    internal static void AssertLexicalError<T>(Result<T, LexicalError> result, LexicalErrorKind expected)
    {
        Assert.True(result.IsErr, $"A failure of type '{expected}' was expected but the operation succeeded.");
        Assert.Equal(expected, result.Error.Kind);
    }

    internal static List<string> Positions(LexicalList<int, Value> items) => [.. items.Select(item => item.Position.ToString())];

    internal static List<int> Order(LexicalList<int, Value> items) => [.. items.Select(item => item.Value.Id)];

    /// <summary>The links, the iteration in both directions, the indexes and the order of the positions agree.</summary>
    internal static void AssertLinks(LexicalList<int, Value> items, params int[] expected)
    {
        Assert.Equal(expected.Length, items.Count);
        if (expected.Length == 0)
        {
            Assert.Null(items.First);
            Assert.Null(items.Last);
            Assert.Empty(items);
            return;
        }

        Assert.Equal((expected[0], expected[expected.Length - 1]), (items.First!.Id, items.Last!.Id));
        Assert.Null(items.First.Previous);
        Assert.Null(items.Last.Next);
        var forward = new List<int>();
        for (var walker = items.First; walker is not null && forward.Count <= expected.Length; walker = walker.Next)
        {
            forward.Add(walker.Id);
        }

        Assert.Equal(expected, forward);
        var backward = new List<int>();
        for (var walker = items.Last; walker is not null && backward.Count <= expected.Length; walker = walker.Previous)
        {
            backward.Add(walker.Id);
        }

        backward.Reverse();
        Assert.Equal(expected, backward);
        Assert.Equal(expected, items.Select(item => item.Id));
        Assert.Equal(Enumerable.Reverse(expected), items.Reversed().Select(item => item.Id));
        for (var index = 0; index < expected.Length; index++)
        {
            Assert.Equal(expected[index], items[index].Id);
            Assert.Same(items[index], items.Find(expected[index]));
        }

        var every = items.ToList();
        Assert.All(every, item => Assert.Equal(item.Position.ToString(), item.Value.Position));
        for (var i = 1; i < every.Count; i++)
        {
            Assert.True(string.CompareOrdinal(every[i - 1].Position.ToString(), every[i].Position.ToString()) < 0);
            Assert.True(every[i - 1].Position < every[i].Position);
        }
    }

    /// <summary>Moves new items into the gap after <paramref name="anchor" /> until it is full: the last item placed
    /// and the one that failed.</summary>
    internal static (int Placed, int Failed) Exhaust(LexicalList<int, Value> items, int anchor, int following)
    {
        var previous = anchor;
        for (var id = 1000; id < 2000; id++)
        {
            items.AddLast(new Value(id)).Unwrap();
            var moved = items.Move(id, previous, following);
            if (moved.IsErr)
            {
                Assert.Equal(LexicalErrorKind.Position, moved.Error.Kind);
                return (previous, id);
            }

            previous = id;
        }

        throw new InvalidOperationException("The gap was never exhausted.");
    }
}

/// <summary>mulberry32, the generator of the JavaScript tests.</summary>
internal sealed class Mulberry32(uint seed)
{
    private uint _state = seed;

    internal double Next()
    {
        unchecked
        {
            _state += 0x6D2B79F5;
            var seed = _state;
            var t = (seed ^ (seed >> 15)) * (1 | seed);
            t = (t + ((t ^ (t >> 7)) * (61 | t))) ^ t;
            return (t ^ (t >> 14)) / 4294967296.0;
        }
    }

    internal int Pick(IReadOnlyList<int> values) => values[(int)(Next() * values.Count)];
}
