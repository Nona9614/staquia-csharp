namespace Nona.Staquia;

/// <summary>The arithmetic of a system in its own base (JavaScript's <c>IAlgorithms</c>). <see cref="NumberSystem" />
/// implements it with the functions of <see cref="Algorithms" />, which take the base explicitly.</summary>
internal interface IAlgorithms
{
    /// <summary>The number plus one unit; <paramref name="trim" /> drops the trailing zeroes.</summary>
    IDigits After(IDigits value, bool trim);

    /// <summary>The number minus one unit; <paramref name="trim" /> drops the trailing zeroes.</summary>
    IDigits Before(IDigits value, bool trim);

    /// <summary>A number between two others.</summary>
    IDigits Between(IDigits before, IDigits after, bool roundUp);

    /// <summary>The shortest number between two that only differ in their last digits.</summary>
    IDigits Diverge(IDigits first, IDigits second);

    /// <summary><paramref name="left" /> minus <paramref name="right" />, and whether it is negative.</summary>
    (IDigits Difference, bool Negative) Substract(IDigits left, IDigits right);

    /// <summary>The sum of two numbers.</summary>
    IDigits Add(IDigits left, IDigits right);

    /// <summary>The number divided by an integer.</summary>
    IDigits Divide(IDigits number, int divisor);
}
