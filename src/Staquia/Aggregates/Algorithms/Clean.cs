namespace Nona.Staquia;

internal static partial class Algorithms
{
    /// <summary>Removes the least significant digits of <paramref name="value" /> that are not needed to keep it between
    /// <paramref name="before" /> and <paramref name="after" />.</summary>
    internal static IDigits Clean(IDigits value, IDigits before, IDigits after)
    {
        var n = value.Upper;
        var unset = value.Lower - 1;
        var beforeIndex = unset;
        var afterIndex = unset;
        // The first digit, from the most significant, where value leaves one of its neighbors
        while (n >= value.Lower)
        {
            if (before[n] < value[n])
            {
                beforeIndex = n;
            }

            if (value[n] < after[n])
            {
                afterIndex = n;
            }

            if (beforeIndex != unset || afterIndex != unset)
            {
                break;
            }

            n--;
        }

        if (beforeIndex == unset && afterIndex == unset)
        {
            return value;
        }

        // Then the first digit where it leaves the other one
        if (afterIndex == unset)
        {
            while (n >= value.Lower && value[n] >= after[n])
            {
                n--;
            }
        }
        else
        {
            while (n >= value.Lower && before[n] >= value[n])
            {
                n--;
            }
        }

        if (n < value.Lower)
        {
            return value;
        }

        var number = new Digits { Upper = value.Upper - n + value.Lower, Lower = value.Lower };
        for (var i = value.Upper; i >= n; i--)
        {
            number[i - n + value.Lower] = value[i];
        }

        return number;
    }
}
