namespace Nona9614.Staquia;

internal static partial class Algorithms
{
    /// <summary><c>left - right</c>, as its magnitude and whether it is negative.</summary>
    internal static (Digits Difference, bool Negative) Substract(int numberBase, Digits left, Digits right)
    {
        var result = new Digits();
        left = left.Copy();
        var x = right.Lower;
        while (x <= right.Upper)
        {
            var value = left[x] - right[x];
            if (value < 0)
            {
                left[x + 1]--;
                value += numberBase;
            }

            result[x] = value;
            x++;
        }

        result.Upper = x - 1;
        var negative = left[x] == -1;
        if (negative)
        {
            result.Upper = x;
            // The complement: base ^ x - result
            var restore = new Digits();
            restore[x] = 1;
            for (var i = 0; i <= x; i++)
            {
                var value = restore[i] - result[i];
                if (value < 0)
                {
                    restore[i + 1]--;
                    value += numberBase;
                }

                result[i] = value;
            }
        }

        result.Compact();
        return (result, negative);
    }
}
