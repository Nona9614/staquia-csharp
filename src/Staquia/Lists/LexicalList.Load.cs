namespace Nona9614.Staquia;

public sealed partial class LexicalList<TId, TItem>
{
    /// <summary>
    /// Replaces the content of the list with these values: the rows read <c>ORDER BY position</c>. Trusted (the
    /// default), the values must come sorted by valid positions: it only checks them, with one comparison per row.
    /// <paramref name="untrusted" /> repairs them instead: sorts them by position (the values without one go at the
    /// end), gives a new position to the empty, invalid and repeated ones, and spaces every position again if they
    /// don't fit.
    /// </summary>
    /// <returns>The affected items, the rows to save (none for valid rows). On failure nothing changes.</returns>
    public Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Load(IEnumerable<TItem> values, bool untrusted = false)
    {
        var rows = (values ?? throw new ArgumentNullException(nameof(values))).ToList();
        if (CheckIds(rows) is { } idError)
        {
            return Fail(idError);
        }

        // Forges the positions without writing them into the values: nothing must change on failure
        var system = System.System;
        var originals = new Position?[rows.Count];
        for (var i = 0; i < rows.Count; i++)
        {
            var stored = _position(rows[i]) ?? string.Empty;
            PositionError? reason = null;
            if (stored.Length > 0)
            {
                if (Forger.Forge(system, stored).TryGetValue(out var forged, out var forgeError))
                {
                    originals[i] = forged;
                    continue;
                }

                reason = forgeError;
            }

            if (!untrusted)
            {
                return Fail(LexicalError.InvalidPosition(_id(rows[i]), stored, reason));
            }
        }

        int[] order;
        Position?[] positions;
        if (untrusted)
        {
            (order, positions) = Spacing.Repaired(originals);
            if (!Spacing.Fill(system, positions) && Spacing.Respace(system, positions) is { } spaceError)
            {
                return Fail(LexicalError.FromPosition(spaceError));
            }
        }
        else
        {
            order = [.. Enumerable.Range(0, rows.Count)];
            positions = originals;
            for (var i = 1; i < rows.Count; i++)
            {
                if (!(positions[i - 1]! < positions[i]!))
                {
                    return Fail(LexicalError.NotOrdered(i, _id(rows[i - 1]), positions[i - 1]!.ToString(), _id(rows[i]), positions[i]!.ToString()));
                }
            }
        }

        // Everything is valid: replaces the content
        Clear();
        var affected = new List<LexicalItem<TId, TItem>>();
        for (var k = 0; k < order.Length; k++)
        {
            var index = order[k];
            var position = positions[k]!;
            var item = Wrap(_id(rows[index]), rows[index], position);
            if (originals[index] != position)
            {
                affected.Add(item);
            }

            item.Previous = Last;
            if (Last is not null)
            {
                Last.Next = item;
            }
            else
            {
                First = item;
            }

            Last = item;
            _items[item.Id] = item;
        }

        return Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError>.Ok(affected);
    }

    /// <summary>Every row needs an id, and a different one.</summary>
    private LexicalError? CheckIds(List<TItem> rows)
    {
        var ids = new HashSet<TId>();
        foreach (var row in rows)
        {
            var id = _id(row);
            if (id is null)
            {
                return LexicalError.InvalidId();
            }

            if (!ids.Add(id))
            {
                return LexicalError.DuplicateId(id);
            }
        }

        return null;
    }

    private static Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Fail(LexicalError error) =>
        Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError>.Err(error);
}
