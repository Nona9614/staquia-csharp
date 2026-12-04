namespace Nona9614.Staquia;

/// <summary>The order of two numbers.</summary>
internal static class NumberCompare
{
    /// <summary>Compares two numbers aligned by their index <c>0</c>, missing digits are zeroes.</summary>
    /// <returns><c>-1</c>, <c>0</c> or <c>1</c> when <paramref name="left" /> is smaller, equal or bigger, so leading
    /// zeroes don't count (<c>"!!n"</c> equals <c>"!n"</c>) and neither do trailing fractional zeroes.</returns>
    internal static int Compare(Digits left, Digits right)
    {
        var minUpper = Math.Min(left.Upper, right.Upper);
        var maxLower = Math.Max(left.Lower, right.Lower);
        // The digits above the shorter number, compared with zeroes
        for (var n = Math.Max(left.Upper, right.Upper); n > minUpper; n--)
        {
            var order = Order(n <= left.Upper ? left[n] : 0, n <= right.Upper ? right[n] : 0);
            if (order != 0)
            {
                return order;
            }
        }

        // The digits both numbers have
        for (var n = minUpper; n >= maxLower; n--)
        {
            var order = Order(left[n], right[n]);
            if (order != 0)
            {
                return order;
            }
        }

        // The digits below the shorter number, compared with zeroes
        for (var n = maxLower - 1; n >= Math.Min(left.Lower, right.Lower); n--)
        {
            var order = Order(n >= left.Lower ? left[n] : 0, n >= right.Lower ? right[n] : 0);
            if (order != 0)
            {
                return order;
            }
        }

        return 0;
    }

    private static int Order(int left, int right) => left.CompareTo(right) switch
    {
        < 0 => -1,
        > 0 => 1,
        _ => 0,
    };
}
