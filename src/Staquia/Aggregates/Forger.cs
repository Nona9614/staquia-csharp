namespace Nona9614.Staquia;

/// <summary>The functions that create positions: the ones of the deterministic forger, also used by the noisy one
/// before it adds the random digits.</summary>
internal static class Forger
{
    /// <summary>The <c>N</c> section of a position as a number.</summary>
    internal static Digits NOf(Position position) => Digits.FromDigits(position.N);

    /// <summary>The position with these digits and measured length: an overflow above <c>lmax</c>, a threshold warning
    /// from <c>lthreshold</c>.</summary>
    internal static PositionResult Result(NumberSystem system, int length, int[] digits)
    {
        if (length > system.LMax)
        {
            var cut = new Position(system.Signature, digits.Take(system.LMax + 1).ToArray(), length);
            return PositionResult.Err(new SystemOverflowError(cut, length, system.LMax));
        }

        var position = new Position(system.Signature, digits, length);
        return length >= system.LThreshold
            ? PositionResult.Err(new ThresholdReachedError(position, length, system.LThreshold))
            : PositionResult.Ok(position);
    }

    /// <summary>The error of a position of another system: its digits mean something else.</summary>
    internal static SystemMismatchError? Verify(NumberSystem system, Position position) =>
        position.Signature == system.Signature ? null : new SystemMismatchError(position);

    /// <summary>The position of a number of the algorithms (JavaScript <c>from</c>).</summary>
    internal static PositionResult Compose(NumberSystem system, Digits number)
    {
        var length = Math.Max(number.Upper - number.Lower + 1, 0);
        var ln = system.Ln;
        var n = new Digits { Upper = ln - 1 };
        var z = new Digits();
        if (length > ln)
        {
            var offset = number.Upper - n.Upper;
            for (var i = ln - 1; i >= 0; i--)
            {
                n[i] = number[i + offset];
            }

            var remaining = offset - number.Lower;
            z.Upper = remaining - 1;
            for (var k = 0; k < remaining; k++)
            {
                z[remaining - 1 - k] = number[offset - 1 - k];
            }
        }
        else if (length == ln)
        {
            for (var i = number.Upper; i >= number.Lower; i--)
            {
                n[i] = number[i];
            }
        }
        else
        {
            var offset = ln - length;
            for (var i = ln - 1; i >= offset; i--)
            {
                n[i] = number[i - offset];
            }
        }

        var digits = new List<int>(ln + z.Upper + 1);
        for (var i = ln - 1; i >= 0; i--)
        {
            digits.Add(n[i]);
        }

        for (var i = z.Upper; i >= 0; i--)
        {
            digits.Add(z[i]);
        }

        return Result(system, length, [.. digits]);
    }

    /// <summary>The position of its digits, <c>N</c> followed by <c>Z</c>, the most significant first.</summary>
    internal static PositionResult FromDigits(NumberSystem system, IReadOnlyList<int> values)
    {
        var signature = system.Signature;
        for (var index = 0; index < values.Count; index++)
        {
            if (values[index] < 0 || values[index] >= system.Base)
            {
                var text = new string([.. values.Select(d => d >= 0 && d < system.Base ? signature.Character(d) : '�')]);
                return PositionResult.Err(new InvalidCharacterError(text, index, signature.Describe()));
            }
        }

        if (values.Count > system.LMax)
        {
            var cut = new Position(signature, values.Take(system.LMax + 1).ToArray(), values.Count);
            return PositionResult.Err(new SystemOverflowError(cut, values.Count, system.LMax));
        }

        return Compose(system, Digits.FromDigits(values));
    }

    /// <summary>The position of a string, checking that every character is a digit of the system.</summary>
    internal static PositionResult Forge(NumberSystem system, string text)
    {
        var signature = system.Signature;
        var ln = signature.Ln;
        var codes = new int[Math.Max(text.Length, ln + 1)];
        for (var index = 0; index < text.Length; index++)
        {
            if (signature.Code(text[index]) is not { } code)
            {
                return PositionResult.Err(new InvalidCharacterError(text, index, signature.Describe()));
            }

            codes[index] = code;
        }

        // A short string (codes has room for ln + 1 digits): N is completed with zeroes to the right, Z is a single zero
        return Result(system, text.Length, codes);
    }

    /// <summary>The first position of a list: the middle digit repeated in the whole <c>N</c>.</summary>
    internal static PositionResult Start(NumberSystem system)
    {
        var signature = system.Signature;
        var middle = signature.Code(signature.Middle()) ?? 0;
        var digits = new int[signature.Ln + 1];
        for (var i = 0; i < signature.Ln; i++)
        {
            digits[i] = middle;
        }

        return Result(system, signature.Ln, digits);
    }

    /// <summary>The position right after another: <c>N + 1</c>.</summary>
    internal static PositionResult Next(NumberSystem system, Position reference)
    {
        if (Verify(system, reference) is { } mismatch)
        {
            return PositionResult.Err(mismatch);
        }

        // N has a fixed size, so its leading zeroes must be kept (no trim)
        var after = Algorithms.After(system.Base, NOf(reference), false);
        // A carry beyond the fixed N size means N was already the last value
        return after.Upper >= system.Ln
            ? PositionResult.Err(new SystemOverflowError(reference, reference.Length, system.LMax, Direction.Next))
            : Compose(system, after);
    }

    /// <summary>The position right before another: <c>N - 1</c>.</summary>
    internal static PositionResult Previous(NumberSystem system, Position reference)
    {
        if (Verify(system, reference) is { } mismatch)
        {
            return PositionResult.Err(mismatch);
        }

        return reference.N.All(digit => digit == 0)
            ? PositionResult.Err(new SystemOverflowError(reference, reference.Length, system.LMax, Direction.Previous))
            : Compose(system, Algorithms.Before(system.Base, NOf(reference), false));
    }

    /// <summary>A position between two others, in either order: the room of <c>N</c> first, then <c>Z</c>.</summary>
    internal static PositionResult Core(NumberSystem system, Position before, Position after)
    {
        var mismatch = Verify(system, before) ?? Verify(system, after);
        if (mismatch is not null)
        {
            return PositionResult.Err(mismatch);
        }

        if (before > after)
        {
            (before, after) = (after, before);
        }

        // Not enough room in N (a difference below 2): use the Z section
        var (difference, _) = Algorithms.Substract(system.Base, NOf(before), NOf(after));
        var number = difference.Upper == 0 && difference[0] < 2
            ? Algorithms.Diverge(system.Base, Composer.Raw(before), Composer.Raw(after))
            : Algorithms.Between(system.Base, NOf(before), NOf(after), true);
        return Compose(system, number);
    }
}
