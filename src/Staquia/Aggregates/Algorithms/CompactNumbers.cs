namespace Nona.Staquia;

internal static partial class Algorithms
{
    /// <summary>Aligns both numbers, orders them and moves their common most significant digits apart.</summary>
    /// <returns>Both numbers without their common digits (they are changed in place, pass copies to keep the
    /// originals) and the common digits, the most significant first.</returns>
    internal static (IDigits Smaller, IDigits Bigger, IDigits Repeated) CompactNumbers(IDigits first, IDigits second, HalfMode mode)
    {
        var diff = first.Upper - second.Upper;
        var (shorter, size) = diff < 0 ? (first, -diff) : (second, diff);
        if (size != 0)
        {
            if (mode == HalfMode.Between)
            {
                shorter.Expand(size);
            }
            else
            {
                shorter.Extend(size);
            }
        }

        var (smaller, bigger) = NumberCompare.Compare(first, second) > 0 ? (second, first) : (first, second);
        // The common digits, from the most significant
        var codes = new List<int>();
        var index = smaller.Upper;
        while (index > -1 && smaller[index] == bigger[index])
        {
            codes.Add(smaller[index]);
            smaller.Pop();
            bigger.Pop();
            index--;
        }

        var repeated = new Digits { Upper = codes.Count - 1 };
        for (var i = 0; i < codes.Count; i++)
        {
            repeated[repeated.Upper - i] = codes[i];
        }

        return (smaller, bigger, repeated);
    }
}
