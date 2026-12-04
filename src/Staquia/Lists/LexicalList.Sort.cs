namespace Nona9614.Staquia;

public sealed partial class LexicalList<TId, TItem>
{
    /// <summary>Sorts the values (stable) and stacks new positions from <c>Start</c>. Every position is spaced
    /// again, so the affected items can be many: save them in one transaction. All or nothing: the room for every
    /// position is checked first.</summary>
    /// <returns>The affected items, the rows to save.</returns>
    public Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Sort(Comparison<TItem> comparison)
    {
        _ = comparison ?? throw new ArgumentNullException(nameof(comparison));
        // OrderBy is stable, List.Sort is not
        return Space([.. this.OrderBy(item => item.Value, Comparer<TItem>.Create(comparison))]);
    }

    /// <summary>Sorts the values with a comparer (stable), like <see cref="Sort(Comparison{TItem})" />.</summary>
    public Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Sort(IComparer<TItem> comparer)
    {
        _ = comparer ?? throw new ArgumentNullException(nameof(comparer));
        return Space([.. this.OrderBy(item => item.Value, comparer)]);
    }

    /// <summary>Spaces every position again keeping the order: the full repair when the list is crowded. All or
    /// nothing, the room is checked first.</summary>
    /// <returns>The affected items, the rows to save.</returns>
    public Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Rebalance() => Space([.. this]);

    /// <summary>Gives these items, in this order, positions stacked from <c>Start</c>.</summary>
    private Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Space(List<LexicalItem<TId, TItem>> items)
    {
        var affected = new List<LexicalItem<TId, TItem>>();
        if (items.Count == 0)
        {
            return Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError>.Ok(affected);
        }

        var system = System.System;
        if (!Forger.Start(system).TryGetValue(out var position, out var startError))
        {
            return Fail(LexicalError.FromPosition(startError));
        }

        // Checked without creating every position at once: a list of millions of items would hold them twice
        if (Spacer.StackRoom(system, items.Count) is { } room)
        {
            return Fail(LexicalError.FromPosition(room));
        }

        for (var k = 0; k < items.Count; k++)
        {
            if (k > 0)
            {
                // Can't fail: StackRoom verified that every next fits
                position = Forger.Next(system, position).Unwrap();
            }

            var item = items[k];
            if (item.Position != position)
            {
                Reposition(item, position);
                affected.Add(item);
            }

            item.Previous = k > 0 ? items[k - 1] : null;
            item.Next = k + 1 < items.Count ? items[k + 1] : null;
        }

        (First, Last) = (items[0], items[items.Count - 1]);
        return Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError>.Ok(affected);
    }
}
