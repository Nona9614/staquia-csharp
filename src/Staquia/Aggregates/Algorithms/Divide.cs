namespace Nona9614.Staquia;

internal static partial class Algorithms
{
    /// <summary><c>number / divisor</c> of an integer by a positive integer, rounded down and without leading
    /// zeroes.</summary>
    internal static Digits Divide(int numberBase, Digits number, int divisor)
    {
        var quotient = new Digits { Upper = number.Upper };
        var remainder = 0L;
        for (var n = number.Upper; n >= 0; n--)
        {
            var dividend = (remainder * numberBase) + number[n];
            quotient[n] = (int)(dividend / divisor);
            remainder = dividend % divisor;
        }

        quotient.Compact();
        return quotient;
    }
}
