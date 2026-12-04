namespace Nona9614.Staquia;

internal static partial class Algorithms
{
    /// <summary>Moves to the next index every digit equal to or bigger than the base.</summary>
    internal static void ResolveOverflow(int numberBase, Digits number)
    {
        for (var n = number.Lower; n <= number.Upper; n++)
        {
            if (number[n] >= numberBase)
            {
                number[n] -= numberBase;
                number[n + 1]++;
            }
        }
    }
}
