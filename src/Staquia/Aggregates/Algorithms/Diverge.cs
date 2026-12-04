namespace Nona9614.Staquia;

internal static partial class Algorithms
{
    /// <summary>The middle of two fractions, as short as possible.</summary>
    internal static Digits Diverge(int numberBase, Digits first, Digits second)
    {
        var (smaller, bigger, repeated) = CompactNumbers(first.Copy(), second.Copy(), HalfMode.Diverge);
        var value = Clean(Half(numberBase, smaller, bigger, true), smaller, bigger);
        value.Stack(repeated);
        return value;
    }
}
