namespace Nona.Staquia;

internal static partial class Algorithms
{
    /// <summary>The middle of two integers.</summary>
    internal static IDigits Between(int numberBase, IDigits before, IDigits after, bool roundUp)
    {
        var (smaller, bigger, repeated) = CompactNumbers(before.Copy(), after.Copy(), HalfMode.Between);
        var value = Half(numberBase, smaller, bigger, roundUp);
        value.Stack(repeated);
        return value;
    }
}
