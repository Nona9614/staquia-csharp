namespace Nona.Staquia;

/// <summary>The characters, lengths and noise of a system, with the lengths derived from them. Built only by
/// <see cref="TryCreate" />, which checks the configuration, so every system that exists is valid. Immutable: it keeps
/// the state only, the functions that use it are in the aggregates.</summary>
internal sealed class NumberSystem : IComplexSystem, IEquatable<NumberSystem>
{
    private NumberSystem(Signature signature, int lz, double factor, Noise noise)
    {
        Signature = signature;
        Lz = lz;
        Factor = factor;
        Noise = noise;
        LThreshold = Definition.ThresholdLength(signature.Ln, lz, factor);
        Base = signature.Base();
    }

    public Signature Signature { get; }

    /// <summary>The maximum length of <c>Z</c>.</summary>
    public int Lz { get; }

    /// <summary>The threshold factor, from 0 to 1.</summary>
    public double Factor { get; }

    /// <summary>The length that reaches the threshold, <c>ceil((1 - factor) * lmax)</c>.</summary>
    public int LThreshold { get; }

    public Noise Noise { get; }

    /// <summary>The number of digits, the zero included.</summary>
    public int Base { get; }

    /// <summary>The length of <c>N</c>.</summary>
    public int Ln => Signature.Ln;

    /// <summary>The maximum length of a position, <c>ln + lz</c>.</summary>
    public int LMax => Signature.Ln + Lz;

    /// <summary>The random digits at the end of every new position.</summary>
    public int Lr => Noise.Digits();

    /// <summary>The digits of <c>Z</c> left for the order, <c>lz - lr</c>.</summary>
    public int Lu => Lz - Lr;

    /// <summary>A system whose digits are the <c>zero</c> and every character from <c>first</c> to <c>last</c>, or the
    /// characters of a set; <see langword="null" /> with the error when the configuration breaks a rule.</summary>
    internal static NumberSystem? TryCreate(Signature signature, int lz, double threshold, Noise noise, out CreateError? error)
    {
        error = Definition.VerifyLengths(signature.Ln, lz, threshold) ?? Definition.VerifyNoise(lz, noise);
        return error is null ? new NumberSystem(signature, lz, threshold, noise) : null;
    }

    /// <inheritdoc />
    public IDigits After(IDigits value, bool trim) => Algorithms.After(Base, value, trim);

    /// <inheritdoc />
    public IDigits Before(IDigits value, bool trim) => Algorithms.Before(Base, value, trim);

    /// <inheritdoc />
    public IDigits Between(IDigits before, IDigits after, bool roundUp) => Algorithms.Between(Base, before, after, roundUp);

    /// <inheritdoc />
    public IDigits Diverge(IDigits first, IDigits second) => Algorithms.Diverge(Base, first, second);

    /// <inheritdoc />
    public (IDigits Difference, bool Negative) Substract(IDigits left, IDigits right) => Algorithms.Substract(Base, left, right);

    /// <inheritdoc />
    public IDigits Add(IDigits left, IDigits right) => Algorithms.Add(Base, left, right);

    /// <inheritdoc />
    public IDigits Divide(IDigits number, int divisor) => Algorithms.Divide(Base, number, divisor);

    /// <inheritdoc />
    public bool Equals(NumberSystem? other) =>
        other is not null && Signature == other.Signature && Lz == other.Lz && Factor.Equals(other.Factor) && Noise == other.Noise;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is NumberSystem other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        unchecked
        {
            return (((((Signature.GetHashCode() * 31) + Lz) * 31) + Factor.GetHashCode()) * 31) + (int)Noise;
        }
    }
}
