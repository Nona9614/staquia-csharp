namespace Nona9614.Staquia;

internal static partial class Algorithms
{
    /// <summary>The middle of two aligned numbers. It has one fractional digit (index <c>-1</c>) when the half is not
    /// exact, unless <paramref name="roundUp" /> allows rounding it up and there is room for it.</summary>
    internal static Digits Half(int numberBase, Digits before, Digits after, bool roundUp)
    {
        var value = new Digits { Lower = -1, Upper = before.Upper };
        // JavaScript works with halves (x.5), these are doubled to stay integers
        var trailing2 = 0;
        for (var i = value.Upper; i >= value.Lower; i--)
        {
            var q2 = after[i] + before[i] + trailing2;
            var m2 = q2 % 2;
            value[i] = (q2 - m2) / 2;
            trailing2 = m2 * numberBase;
        }

        var hasDecimals = value[-1] != 0;
        var (difference, negative) = Substract(numberBase, after, before);
        var roundable = !negative && !(difference.Upper == 0 && difference[0] < 3);
        if (!hasDecimals)
        {
            value[-1] = 0;
            value.Lower = 0;
        }
        else if (roundUp && roundable)
        {
            value[-1] = 0;
            value.Lower = 0;
            value[0]++;
        }

        ResolveOverflow(numberBase, value);
        return value;
    }
}
