namespace Nona9614.Staquia;

internal static partial class Algorithms
{
    /// <summary>The middle of two integers.</summary>
    internal static Digits Between(int numberBase, Digits before, Digits after, bool roundUp)
    {
        var (smaller, bigger, repeated) = CompactNumbers(before.Copy(), after.Copy(), HalfMode.Between);
        var value = Half(numberBase, smaller, bigger, roundUp);
        value.Stack(repeated);
        return value;
    }
}
