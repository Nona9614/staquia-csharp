namespace Nona.Staquia;

/// <summary>The functions that change the length of a number, mounted on <see cref="Digits" /> as extensions.</summary>
internal static class NumberShape
{
    /// <summary>Removes the most significant digit.</summary>
    internal static void Pop(this IDigits number)
    {
        number[number.Upper] = 0;
        number.Upper--;
    }

    /// <summary>Removes the zeroes at the left; a number of only zeroes becomes the single digit <c>0</c>.</summary>
    internal static void Compact(this IDigits number)
    {
        var upper = number.Upper;
        var n = number.Upper;
        while (n >= number.Lower && number[n] == 0)
        {
            number[n] = 0;
            upper--;
            n--;
        }

        if (upper < 0)
        {
            number.Lower = 0;
            upper = 0;
            number[0] = 0;
        }

        number.Upper = upper;
    }

    /// <summary>Adds <paramref name="size" /> zeroes at the left.</summary>
    internal static void Expand(this IDigits number, int size)
    {
        var upper = number.Upper;
        number.Upper = upper + size;
        for (var i = upper + 1; i <= upper + size; i++)
        {
            number[i] = 0;
        }
    }

    /// <summary>Shifts the digits from the index <c>0</c> by <paramref name="size" /> and fills the gap with zeroes.</summary>
    /// <remarks>It always shifts from the index <c>0</c> (not from <c>Lower</c>), like JavaScript, Rust and Python, so
    /// the positions stay identical in every language.</remarks>
    internal static void Extend(this IDigits number, int size)
    {
        var upper = number.Upper;
        number.Upper = upper + size;
        for (var n = upper; n >= 0; n--)
        {
            number[n + size] = number[n];
        }

        for (var n = 0; n < size; n++)
        {
            number[n] = 0;
        }
    }

    /// <summary>Writes the digits of <paramref name="other" /> at the left of this number.</summary>
    internal static void Stack(this IDigits number, IDigits other)
    {
        var upper = number.Upper;
        for (var i = other.Lower; i <= other.Upper; i++)
        {
            upper++;
            number[upper] = other[i];
        }

        number.Upper = upper;
    }

    /// <summary>Removes the <paramref name="size" /> least significant digits, the opposite of <see cref="Extend" />:
    /// the number divided by <c>base ^ size</c>, rounded down. Shrinking every digit leaves the single digit
    /// <c>0</c>.</summary>
    internal static void Shrink(this IDigits number, int size)
    {
        if (size <= 0)
        {
            return;
        }

        var upper = number.Upper;
        for (var n = number.Lower; n <= upper - size; n++)
        {
            number[n] = number[n + size];
        }

        for (var n = Math.Max(upper - size + 1, number.Lower); n <= upper; n++)
        {
            number[n] = 0;
        }

        number.Upper = Math.Max(upper - size, number.Lower);
    }

    /// <summary>The number of digits between both bounds, <c>0</c> for an empty number (<c>Upper &lt; Lower</c>).</summary>
    internal static int Length(this IDigits number) => Math.Max(number.Upper - number.Lower + 1, 0);

    /// <summary>Whether the number is the single digit zero.</summary>
    internal static bool IsZero(this IDigits number) => number.Upper == 0 && number.Lower == 0 && number[0] == 0;
}
