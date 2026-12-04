namespace Nona9614.Staquia;

/// <summary>The random digits at the end of the new positions of a system with noise, used by its noisy forger. The
/// random digits only ever go into <c>Z</c>, after the digits of the deterministic position.</summary>
internal static class Jitter
{
    /// <summary><c>Z</c> followed by the random digits that fit in <c>lz</c> (up to <c>lr</c>). The last random digit
    /// is never the zero, so a position never ends with it.</summary>
    internal static Digits Pollute(NumberSystem system, Digits z)
    {
        var count = Math.Min(system.Lr, Math.Max(system.Lz - z.Length(), 0));
        var polluted = z.Copy();
        polluted.Extend(count);
        // From the most significant random digit to the last one
        for (var n = count - 1; n >= 0; n--)
        {
            var last = n == 0;
            var choices = last ? system.Base - 1 : system.Base;
            // random * choices could round up to choices when random is very close to 1
            var digit = Math.Min((int)(NoiseRandom.Next() * choices), choices - 1);
            polluted[n] = last ? digit + 1 : digit;
        }

        return polluted;
    }

    /// <summary>The position with this <c>N</c> and this deterministic <c>Z</c>, polluted. When the random digits don't
    /// fit whole the position is returned inside a <see cref="CollisionRiskError" />.</summary>
    internal static PositionResult Assemble(NumberSystem system, Digits n, Digits z)
    {
        var polluted = Pollute(system, z);
        var count = polluted.Length() - z.Length();
        var ln = system.Ln;
        var digits = new List<int>(ln + polluted.Length());
        for (var i = ln - 1; i >= 0; i--)
        {
            digits.Add(n[i]);
        }

        for (var i = polluted.Upper; i >= polluted.Lower; i--)
        {
            digits.Add(polluted[i]);
        }

        var result = Forger.Result(system, ln + polluted.Length(), [.. digits]);
        return count == system.Lr ? result : AsCollisionRisk(result, count);
    }

    /// <summary>A stacked position (<c>Start</c>, <c>Next</c>, <c>Previous</c>) with its <c>Z</c> replaced by the
    /// random digits. Its <c>N</c> doesn't change, and the zero that ends a stacked position becomes the noise.</summary>
    internal static PositionResult Stacked(NumberSystem system, PositionResult exact) =>
        Usable(exact) is { } position ? Assemble(system, Forger.NOf(position), new Digits { Upper = -1 }) : exact;

    /// <summary>A position between two others that ends with the random digits (the noisy <c>Core</c>);
    /// <see langword="null" /> when not even one random digit fits.</summary>
    /// <remarks>The deterministic part <c>U</c> is the shortest integer of <c>width</c> digits (from <c>ln</c>) whose
    /// suffixes are all between both positions: from the ceiling of <c>before</c> to the floor of <c>after</c>
    /// (excluded). <c>U</c> is the middle of that range, so it is never the start of <c>after</c>, and any random digits
    /// after it keep the order of the strings.</remarks>
    internal static PositionResult? Between(NumberSystem system, Position before, Position after)
    {
        var mismatch = Forger.Verify(system, before) ?? Forger.Verify(system, after);
        if (mismatch is not null)
        {
            return PositionResult.Err(mismatch);
        }

        var (low, high) = before > after ? (after, before) : (before, after);
        var ln = system.Ln;
        // At least one random digit must fit: width < lmax
        for (var width = ln; width < system.LMax; width++)
        {
            var first = Composer.Ceil(system.Base, low, width);
            var end = Composer.Floor(high, width);
            if (NumberCompare.Compare(end, first) <= 0)
            {
                continue;
            }

            var middle = Algorithms.Between(system.Base, first, end, true);
            // Rounded down when the middle is not exact: still before the end
            if (middle.Lower < 0)
            {
                middle[-1] = 0;
                middle.Lower = 0;
            }

            if (middle.Upper < width - 1)
            {
                middle.Expand(width - 1 - middle.Upper);
            }

            // N is the first ln digits, the deterministic Z the rest
            var n = middle.Copy();
            n.Shrink(width - ln);
            Digits z;
            if (width > ln)
            {
                z = middle.Copy();
                for (var i = 0; i < ln; i++)
                {
                    z.Pop();
                }
            }
            else
            {
                z = new Digits { Upper = -1 };
            }

            return Assemble(system, n, z);
        }

        return null;
    }

    /// <summary>Whether the random digits can't fit whole after this position: its measured length is above
    /// <c>ln + lu</c>. Always <see langword="false" /> without noise (<c>lu = lz</c>).</summary>
    internal static bool IsCollisionRisk(NumberSystem system, Position position) => position.Measured > system.Ln + system.Lu;

    /// <summary>The valid position of a result: its value, or the position of a threshold warning.</summary>
    internal static Position? Usable(PositionResult result) =>
        result.TryGetValue(out var position, out var error) ? position : (error as ThresholdReachedError)?.Position;

    /// <summary>The valid position of a result as a collision risk with <paramref name="random" /> random digits.</summary>
    internal static PositionResult AsCollisionRisk(PositionResult result, int random) =>
        Usable(result) is { } position ? PositionResult.Err(new CollisionRiskError(position, random)) : result;
}
