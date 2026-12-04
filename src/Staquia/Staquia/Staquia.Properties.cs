namespace Nona9614.Staquia;

public sealed partial class Staquia
{
    /// <summary>The character of the zero digit.</summary>
    public char Zero => System.Signature.Zero;

    /// <summary>The character of the first digit.</summary>
    public char First => System.Signature.First;

    /// <summary>The character of the last digit.</summary>
    public char Last => System.Signature.Last;

    /// <summary>The characters of a set, <see langword="null" /> for a range (also a set of consecutive
    /// characters).</summary>
    public string? Characters => System.Signature.Characters;

    /// <summary>The character of the middle digit, the one repeated by <see cref="Start" />.</summary>
    public char Middle => System.Signature.Middle();

    /// <summary>The number of digits, the zero included.</summary>
    public int Base => System.Base;

    /// <summary>The fixed length of <c>N</c>.</summary>
    public int Ln => System.Ln;

    /// <summary>The maximum length of <c>Z</c>.</summary>
    public int Lz => System.Lz;

    /// <summary>The threshold factor, from 0 to 1.</summary>
    public double Threshold => System.Factor;

    /// <summary>The maximum length of a position, <c>ln + lz</c>: the size of the database column.</summary>
    public int MaxLength => System.LMax;

    /// <summary>The length that reaches the threshold, <c>ceil((1 - threshold) * MaxLength)</c>.</summary>
    public int ThresholdLength => System.LThreshold;

    /// <summary>How many random digits end every new position.</summary>
    public Noise Noise => System.Noise;

    /// <summary>Whether the system creates its positions without the random digits (no noise, or
    /// <see cref="Deterministic" />).</summary>
    public bool IsDeterministic => _forger == DeterministicForger.Instance;

    /// <summary>Whether both systems have the same configuration (characters, lengths, threshold and noise).</summary>
    public bool Equals(Staquia? other) => other is not null && System.Equals(other.System);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Staquia other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => System.GetHashCode();

    /// <summary>The configuration, for logs and debugging.</summary>
    public override string ToString()
    {
        var digits = Characters is { } characters
            ? $"Characters = \"{characters}\""
            : $"Zero = '{Zero}', First = '{First}', Last = '{Last}'";
        var threshold = Threshold.ToString(global::System.Globalization.CultureInfo.InvariantCulture);
        return $"Staquia {{ {digits}, Ln = {Ln}, Lz = {Lz}, Threshold = {threshold}, Noise = {Noise} }}";
    }
}
