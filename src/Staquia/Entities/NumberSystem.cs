namespace Nona9614.Staquia;

/// <summary>The characters, lengths and noise of a system, with the lengths derived from them. Built only by
/// <see cref="TryCreate" />, which checks the configuration, so every system that exists is valid. Immutable: it keeps
/// the state only, the functions that use it are in the aggregates.</summary>
internal sealed class NumberSystem : IEquatable<NumberSystem>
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

    internal Signature Signature { get; }

    /// <summary>The maximum length of <c>Z</c>.</summary>
    internal int Lz { get; }

    /// <summary>The threshold factor, from 0 to 1.</summary>
    internal double Factor { get; }

    /// <summary>The length that reaches the threshold, <c>ceil((1 - factor) * lmax)</c>.</summary>
    internal int LThreshold { get; }

    internal Noise Noise { get; }

    /// <summary>The number of digits, the zero included.</summary>
    internal int Base { get; }

    /// <summary>The length of <c>N</c>.</summary>
    internal int Ln => Signature.Ln;

    /// <summary>The maximum length of a position, <c>ln + lz</c>.</summary>
    internal int LMax => Signature.Ln + Lz;

    /// <summary>The random digits at the end of every new position.</summary>
    internal int Lr => Noise.Digits();

    /// <summary>The digits of <c>Z</c> left for the order, <c>lz - lr</c>.</summary>
    internal int Lu => Lz - Lr;

    /// <summary>A system whose digits are the <c>zero</c> and every character from <c>first</c> to <c>last</c>, or the
    /// characters of a set; <see langword="null" /> with the error when the configuration breaks a rule.</summary>
    internal static NumberSystem? TryCreate(Signature signature, int lz, double threshold, Noise noise, out CreateError? error)
    {
        error = Definition.VerifyLengths(signature.Ln, lz, threshold) ?? Definition.VerifyNoise(lz, noise);
        return error is null ? new NumberSystem(signature, lz, threshold, noise) : null;
    }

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
