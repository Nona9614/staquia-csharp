namespace Nona9614.Staquia;

/// <summary>The positions of many values at once: the order of untrusted rows, filling the missing positions, or
/// spacing every one again. Always deterministic.</summary>
internal static class Spacing
{
    /// <summary>The order of untrusted rows and their positions: sorted by position (stable), the rows without one at
    /// the end; equal positions keep the first one, the others get <see langword="null" /> (a new position after
    /// it).</summary>
    internal static (int[] Order, Position?[] Positions) Repaired(Position?[] originals)
    {
        var positioned = Enumerable.Range(0, originals.Length).Where(i => originals[i] is not null).OrderBy(i => originals[i]!);
        var order = positioned.Concat(Enumerable.Range(0, originals.Length).Where(i => originals[i] is null)).ToArray();
        var positions = order.Select(i => originals[i]).ToArray();
        Position? kept = null;
        for (var k = 0; k < positions.Length; k++)
        {
            if (positions[k] is { } position)
            {
                if (kept is not null && position == kept)
                {
                    positions[k] = null;
                }
                else
                {
                    kept = position;
                }
            }
        }

        return (order, positions);
    }

    /// <summary>Gives a position to every <see langword="null" /> between the ones that have it, without changing
    /// those; <see langword="false" /> if they don't fit. A run between two positions is filled by halves, so the new
    /// positions stay as short as possible.</summary>
    internal static bool Fill(NumberSystem system, Position?[] positions)
    {
        var i = 0;
        while (i < positions.Length)
        {
            if (positions[i] is not null)
            {
                i++;
                continue;
            }

            // The run of entries without position is [i, j)
            var j = i;
            while (j < positions.Length && positions[j] is null)
            {
                j++;
            }

            var left = i > 0 ? positions[i - 1] : null;
            var right = j < positions.Length ? positions[j] : null;
            var filled = left is not null && right is not null
                ? Bisect(system, positions, i, j, left, right)
                : Stack(system, positions, i, j, left, right);
            if (!filled)
            {
                return false;
            }

            i = j;
        }

        return true;
    }

    /// <summary>Gives every entry a new position, stacked from <c>Start</c>: the error if they don't fit.</summary>
    internal static PositionError? Respace(NumberSystem system, Position?[] positions)
    {
        var result = Forger.Start(system);
        for (var i = 0; i < positions.Length; i++)
        {
            if (!result.TryGetValue(out var position, out var error))
            {
                return error;
            }

            positions[i] = position;
            if (i + 1 < positions.Length)
            {
                result = Forger.Next(system, position);
            }
        }

        return null;
    }

    private static bool Bisect(NumberSystem system, Position?[] positions, int start, int end, Position left, Position right)
    {
        if (start >= end)
        {
            return true;
        }

        var middle = (start + end) >> 1;
        if (!Forger.Core(system, left, right).TryGetValue(out var core, out _))
        {
            return false;
        }

        positions[middle] = core;
        return Bisect(system, positions, start, middle, left, core) && Bisect(system, positions, middle + 1, end, core, right);
    }

    /// <summary>Fills <c>[start, end)</c> with stacked positions: before <paramref name="right" />, or after
    /// <paramref name="left" /> (from <c>Start</c> without either).</summary>
    private static bool Stack(NumberSystem system, Position?[] positions, int start, int end, Position? left, Position? right)
    {
        if (right is not null)
        {
            var reference = right;
            for (var k = end - 1; k >= start; k--)
            {
                if (!Forger.Previous(system, reference).TryGetValue(out var previous, out _))
                {
                    return false;
                }

                positions[k] = reference = previous;
            }

            return true;
        }

        var result = left is not null ? Forger.Next(system, left) : Forger.Start(system);
        for (var k = start; k < end; k++)
        {
            if (!result.TryGetValue(out var position, out _))
            {
                return false;
            }

            positions[k] = position;
            if (k + 1 < end)
            {
                result = Forger.Next(system, position);
            }
        }

        return true;
    }
}
