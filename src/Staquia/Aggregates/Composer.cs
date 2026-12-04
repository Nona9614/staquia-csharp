namespace Nona9614.Staquia;

/// <summary>The conversions between positions and the numbers of the algorithms.</summary>
internal static class Composer
{
    /// <summary>Every digit of a position as a number.</summary>
    internal static Digits Raw(Position position) => Digits.FromDigits(position.RawDigits);

    /// <summary>A position as an integer of <paramref name="width" /> digits, rounded down: completed with zeroes when
    /// it is shorter, and without the digits after <paramref name="width" /> when it is longer.</summary>
    internal static Digits Floor(Position position, int width)
    {
        var length = position.Length;
        var number = Raw(position);
        if (width >= length)
        {
            number.Extend(width - length);
        }
        else
        {
            number.Shrink(length - width);
        }

        return number;
    }

    /// <summary>A position as an integer of <paramref name="width" /> digits, rounded up: its <see cref="Floor" />,
    /// plus one when a digit after <paramref name="width" /> is not a zero.</summary>
    internal static Digits Ceil(int numberBase, Position position, int width)
    {
        var number = Floor(position, width);
        var length = position.Length;
        if (width >= length)
        {
            return number;
        }

        // The floor scaled back to the whole position: equal when every dropped digit is a zero
        var scaled = number.Copy();
        scaled.Extend(length - width);
        return NumberCompare.Compare(scaled, Raw(position)) == 0 ? number : Algorithms.After(numberBase, number, false);
    }
}
