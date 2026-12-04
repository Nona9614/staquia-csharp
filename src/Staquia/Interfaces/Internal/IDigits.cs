namespace Nona.Staquia;

/// <summary>
/// A number of any base, stored by the index of each digit: the index <c>0</c> is the least significant digit and
/// negative indexes are fractional digits. The algorithms, the composer and the noise work on this interface (like
/// JavaScript's <c>IDigits</c>); <see cref="Digits" /> implements it, and the shape operations are in
/// <see cref="NumberShape" />.
/// </summary>
internal interface IDigits
{
    /// <summary>The index of the least significant digit.</summary>
    int Lower { get; set; }

    /// <summary>The index of the most significant digit.</summary>
    int Upper { get; set; }

    /// <summary>The digit at an index; a digit never set reads as <c>0</c>.</summary>
    int this[int index] { get; set; }

    /// <summary>A copy with only the digits inside the bounds (JavaScript <c>clone</c>).</summary>
    IDigits Copy();
}
