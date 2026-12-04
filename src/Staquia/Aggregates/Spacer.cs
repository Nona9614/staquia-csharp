namespace Nona9614.Staquia;

/// <summary>Spacing many positions at once: the room check of <c>Sort</c> and <c>Rebalance</c>, and the spread of
/// <c>Repair</c>.</summary>
internal static class Spacer
{
    /// <summary>Whether <paramref name="count" /> positions can be stacked from <c>Start</c> with <c>Next</c>, without
    /// creating them: the last one is <c>start + (count - 1)</c> in <c>N</c>, one addition of <c>ln</c> digits.</summary>
    /// <returns><see langword="null" /> when they fit, or the error the last <c>Next</c> would return.</returns>
    internal static SystemOverflowError? StackRoom(NumberSystem system, int count)
    {
        var signature = system.Signature;
        var numberBase = (long)system.Base;
        var middle = signature.Code(signature.Middle()) ?? 0;
        var remaining = (long)Math.Max(count - 1, 0);
        var carry = 0L;
        for (var i = 0; i < signature.Ln; i++)
        {
            carry = (middle + (remaining % numberBase) + carry) / numberBase;
            remaining /= numberBase;
        }

        if (carry == 0 && remaining == 0)
        {
            return null;
        }

        // Next stops at the last value of N: every digit is the last one
        var digits = new int[signature.Ln + 1];
        for (var i = 0; i < signature.Ln; i++)
        {
            digits[i] = system.Base - 1;
        }

        var edge = new Position(signature, digits, signature.Ln);
        return new SystemOverflowError(edge, edge.Length, system.LMax, Direction.Next);
    }

    /// <summary><paramref name="count" /> positions spread evenly between <paramref name="left" /> and
    /// <paramref name="right" />, as short as possible; <see langword="null" /> if they don't fit in <c>ln + 2</c>
    /// digits (nor before the threshold).</summary>
    /// <remarks>Each length <c>width</c> is tried from <c>ln + 1</c>: <paramref name="left" /> is read rounded down and
    /// <paramref name="right" /> rounded up, and the gap between them is divided in <c>count + 1</c> equal steps. The
    /// zeroes at the end of <c>Z</c> are removed, keeping one digit, like JavaScript, Rust and Python.</remarks>
    internal static List<Position>? Spread(NumberSystem system, Position left, Position right, int count)
    {
        var ln = system.Ln;
        var limit = Math.Min(Math.Min(ln + 2, Math.Max(system.LThreshold - 1, 0)), system.LMax);
        for (var width = ln + 1; width <= limit; width++)
        {
            var low = Composer.Floor(left, width);
            var high = Composer.Ceil(system.Base, right, width);
            var (gap, _) = Algorithms.Substract(system.Base, high, low);
            var step = Algorithms.Divide(system.Base, gap, count + 1);
            if (step.IsZero())
            {
                continue;
            }

            var current = low;
            var positions = new List<Position>(count);
            for (var i = 0; i < count; i++)
            {
                current = Algorithms.Add(system.Base, current, step);
                var number = current.Copy();
                // The zeroes at the end of Z, keeping one digit
                while (number.Upper > ln && number[0] == 0)
                {
                    number.Shrink(1);
                }

                if (!Forger.Compose(system, number).TryGetValue(out var position, out _))
                {
                    return null;
                }

                positions.Add(position);
            }

            return positions;
        }

        return null;
    }
}
