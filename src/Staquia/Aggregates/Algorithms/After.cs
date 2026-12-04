namespace Nona9614.Staquia;

internal static partial class Algorithms
{
    /// <summary><c>value + 1</c>; <paramref name="trim" /> removes the leading zeroes first.</summary>
    internal static Digits After(int numberBase, Digits value, bool trim)
    {
        var number = value.Copy();
        number[0]++;
        if (trim)
        {
            number.Compact();
        }

        number.Expand(1);
        ResolveOverflow(numberBase, number);
        if (number[number.Upper] == 0)
        {
            number.Pop();
        }

        return number;
    }
}
