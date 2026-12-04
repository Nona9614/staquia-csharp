namespace Nona9614.Staquia;

/// <summary>The arithmetic of the positions, one function per file, the same as the JavaScript, Rust and Python
/// algorithms: the positions must be identical in every language.</summary>
internal static partial class Algorithms
{
    /// <summary><c>left + right</c> of two integers. The result keeps the length of the longest one (its leading zeroes
    /// too), and grows one digit only when the sum carries beyond it.</summary>
    internal static Digits Add(int numberBase, Digits left, Digits right)
    {
        var total = new Digits();
        var upper = Math.Max(left.Upper, right.Upper);
        var carry = 0;
        for (var n = 0; n <= upper; n++)
        {
            var digit = left[n] + right[n] + carry;
            carry = digit >= numberBase ? 1 : 0;
            total[n] = digit - (carry * numberBase);
        }

        total.Upper = upper;
        if (carry != 0)
        {
            total.Upper++;
            total[total.Upper] = carry;
        }

        return total;
    }
}
