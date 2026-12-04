namespace Nona9614.Staquia;

public sealed partial class LexicalList<TId, TItem>
{
    /// <summary>
    /// Spaces again the positions around an item, keeping the order: the answer to a gap that is full (a
    /// <see cref="LexicalErrorKind.Position" /> error from <c>Move</c>). The item and <paramref name="reach" /> items on
    /// each side of it get positions spread evenly between the two items around them, at most two digits longer than
    /// <c>N</c>; when they don't fit the reach is doubled. A window that reaches an end stacks its positions from the
    /// other side, one that covers the whole list is a <see cref="Rebalance" />.
    /// </summary>
    /// <returns>Only the affected items: the rows to save, in one transaction. All or nothing.</returns>
    public Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Repair(TId id, int reach = DefaultReach)
    {
        if (Find(id) is not { } item)
        {
            return Fail(LexicalError.NotFound(id));
        }

        reach = Math.Max(reach, 0);
        List<LexicalItem<TId, TItem>> window;
        List<Position>? positions;
        while (true)
        {
            window = Window(item, reach);
            var left = window[0].Previous?.Position;
            var right = window[window.Count - 1].Next?.Position;
            if (left is null && right is null)
            {
                return Rebalance();
            }

            positions = PositionsBetween(left, right, window.Count);
            if (positions is not null)
            {
                break;
            }

            reach = Math.Max(reach * 2, 1);
        }

        var affected = new List<LexicalItem<TId, TItem>>();
        for (var k = 0; k < window.Count; k++)
        {
            if (window[k].Position != positions[k])
            {
                Reposition(window[k], positions[k]);
                affected.Add(window[k]);
            }
        }

        return Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError>.Ok(affected);
    }

    /// <summary>The item and <paramref name="reach" /> items on each side of it, in order.</summary>
    private static List<LexicalItem<TId, TItem>> Window(LexicalItem<TId, TItem> item, int reach)
    {
        var before = new List<LexicalItem<TId, TItem>>();
        for (var current = item.Previous; current is not null && before.Count < reach; current = current.Previous)
        {
            before.Add(current);
        }

        before.Reverse();
        before.Add(item);
        var after = 0;
        for (var current = item.Next; current is not null && after < reach; current = current.Next, after++)
        {
            before.Add(current);
        }

        return before;
    }

    /// <summary><paramref name="count" /> positions between two others, or stacked from the one there is;
    /// <see langword="null" /> if they don't fit.</summary>
    private List<Position>? PositionsBetween(Position? left, Position? right, int count)
    {
        var system = System.System;
        if (left is not null && right is not null)
        {
            return Spacer.Spread(system, left, right, count);
        }

        var positions = new List<Position>(count);
        var reference = (left ?? right)!;
        for (var i = 0; i < count; i++)
        {
            var result = left is not null ? Forger.Next(system, reference) : Forger.Previous(system, reference);
            if (!result.TryGetValue(out var position, out _))
            {
                return null;
            }

            positions.Add(reference = position);
        }

        if (left is null)
        {
            positions.Reverse();
        }

        return positions;
    }
}
