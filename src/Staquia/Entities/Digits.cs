namespace Nona9614.Staquia;

/// <summary>
/// A number of any base, stored by the index of each digit: the index <c>0</c> is the least significant digit and
/// negative indexes are fractional digits; <see cref="Lower" /> and <see cref="Upper" /> are the indexes of the least
/// and the most significant digit.
/// </summary>
/// <remarks>
/// The digits live in a fixed array where a digit that was never set is <c>0</c>, like the Rust crate, so a copy is one
/// array copy. The methods that change its shape (in <see cref="NumberShape" />) keep the exact semantics of the
/// JavaScript, Rust and Python ones, because the positions must be identical in every language.
/// </remarks>
internal sealed class Digits
{
    /// <summary>The number of slots, enough for every index the algorithms reach with positions of up to
    /// <see cref="Constants.MaxLength" /> digits (from about <c>-MaxLength - 1</c> to <c>2 * MaxLength + 2</c>).</summary>
    internal const int Capacity = 128;

    /// <summary>The slot of the index <c>0</c>.</summary>
    internal const int Offset = 48;

    private readonly int[] _map = new int[Capacity];

    /// <summary>The index of the least significant digit.</summary>
    internal int Lower { get; set; }

    /// <summary>The index of the most significant digit.</summary>
    internal int Upper { get; set; }

    /// <summary>The digit at an index; a digit outside the capacity reads as <c>0</c>.</summary>
    internal int this[int index]
    {
        get
        {
            var slot = index + Offset;
            return slot is >= 0 and < Capacity ? _map[slot] : 0;
        }
        set
        {
            var slot = index + Offset;
            if (slot is >= 0 and < Capacity)
            {
                _map[slot] = value;
            }
            else if (value != 0)
            {
                // The capacity covers every index the algorithms reach with valid systems
                throw new InvalidOperationException($"The digit index {index} is out of the capacity.");
            }
        }
    }

    /// <summary>The number with these digits, the most significant first, at the indexes <c>length - 1</c> to
    /// <c>0</c>.</summary>
    internal static Digits FromDigits(IReadOnlyList<int> digits)
    {
        var number = new Digits { Upper = digits.Count - 1 };
        for (var i = 0; i < digits.Count; i++)
        {
            number[digits.Count - 1 - i] = digits[i];
        }

        return number;
    }

    /// <summary>A copy with only the digits inside the bounds (JavaScript <c>clone</c>).</summary>
    internal Digits Copy()
    {
        var number = new Digits { Lower = Lower, Upper = Upper };
        for (var i = Lower; i <= Upper; i++)
        {
            number[i] = this[i];
        }

        return number;
    }

    /// <summary>The digits from the most to the least significant, for tests and debugging.</summary>
    public override string ToString()
    {
        var digits = new List<int>();
        for (var i = Upper; i >= Lower; i--)
        {
            digits.Add(this[i]);
        }

        return $"Digits([{string.Join(", ", digits)}], lower={Lower})";
    }
}
