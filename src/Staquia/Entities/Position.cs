namespace Nona9614.Staquia;

/// <summary>
/// A position: <c>N</c> (a fixed number of digits) followed by <c>Z</c> (one digit or more), the string an item
/// stores and sorts by.
/// </summary>
/// <remarks>
/// <para><see cref="ToString" /> is the value to store, and positions sort exactly as their strings. A position is an
/// immutable value: it keeps no reference to the system or the list that created it, only the meaning of its digits, so
/// it can be compared, hashed and shared between threads freely.</para>
/// <para>Two positions are equal when they have the same value: the zeroes at the end of <c>Z</c> don't change it
/// (<c>"mmmmm!"</c> and <c>"mmmmm!!"</c> are equal). To add your own methods, write extension methods.</para>
/// </remarks>
public sealed class Position : IComparable<Position>, IEquatable<Position>
{
    private readonly int[] _digits;
    private string? _text;

    internal Position(Signature signature, int[] digits, int measured = -1)
    {
        Signature = signature;
        _digits = digits;
        Measured = measured < 0 ? digits.Length : measured;
    }

    /// <summary>The meaning of the digits: the characters of the system and the length of <c>N</c>.</summary>
    internal Signature Signature { get; }

    /// <summary>The length the threshold and the maximum length of the system are compared with, measured when the
    /// position was created: it doesn't count the zeroes that complete a stacked position or a short string (<c>5</c>
    /// for <c>"mmmmm!"</c>, <c>2</c> for a forged <c>"ab"</c>).</summary>
    internal int Measured { get; }

    /// <summary>Every digit, <c>N</c> followed by <c>Z</c>, the most significant first: the zero character is
    /// <c>0</c>, the first character <c>1</c> and the last one <c>base - 1</c>.</summary>
    public IReadOnlyList<int> Digits => _digits;

    /// <summary>The digits of the <c>N</c> section, the most significant first.</summary>
    public IReadOnlyList<int> N => new ArraySegment<int>(_digits, 0, Math.Min(Signature.Ln, _digits.Length));

    /// <summary>The digits of the <c>Z</c> section, the most significant first: the part that grows when an item is
    /// moved between two others. A stacked position has a single zero digit there.</summary>
    public IReadOnlyList<int> Z
    {
        get
        {
            var ln = Math.Min(Signature.Ln, _digits.Length);
            return new ArraySegment<int>(_digits, ln, _digits.Length - ln);
        }
    }

    /// <summary>The length of the position string, in characters (<c>N</c> plus <c>Z</c>).</summary>
    public int Length => _digits.Length;

    /// <summary>The digits as an array, for the aggregates.</summary>
    internal int[] RawDigits => _digits;

    /// <summary>The string to store.</summary>
    public override string ToString()
    {
        if (_text is null)
        {
            var characters = new char[_digits.Length];
            for (var i = 0; i < _digits.Length; i++)
            {
                characters[i] = Signature.Character(_digits[i]);
            }

            _text = new string(characters);
        }

        return _text;
    }

    /// <inheritdoc />
    public int CompareTo(Position? other) => other is null ? 1 : Ordinal.Compare(this, other);

    /// <inheritdoc />
    public bool Equals(Position? other) => other is not null && Ordinal.Compare(this, other) == 0;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Position other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => Ordinal.Hash(this);

    /// <summary>Whether both positions have the same value.</summary>
    public static bool operator ==(Position? left, Position? right) => left is null ? right is null : left.Equals(right);

    /// <summary>Whether the positions have different values.</summary>
    public static bool operator !=(Position? left, Position? right) => !(left == right);

    /// <summary>Whether <paramref name="left" /> sorts before <paramref name="right" />.</summary>
    public static bool operator <(Position left, Position right) => Compare(left, right) < 0;

    /// <summary>Whether <paramref name="left" /> sorts after <paramref name="right" />.</summary>
    public static bool operator >(Position left, Position right) => Compare(left, right) > 0;

    /// <summary>Whether <paramref name="left" /> sorts before or equals <paramref name="right" />.</summary>
    public static bool operator <=(Position left, Position right) => Compare(left, right) <= 0;

    /// <summary>Whether <paramref name="left" /> sorts after or equals <paramref name="right" />.</summary>
    public static bool operator >=(Position left, Position right) => Compare(left, right) >= 0;

    private static int Compare(Position left, Position right)
    {
#if NETSTANDARD2_0
        if (left is null || right is null)
        {
            throw new ArgumentNullException(left is null ? nameof(left) : nameof(right));
        }
#else
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
#endif
        return Ordinal.Compare(left, right);
    }
}
