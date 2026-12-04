namespace Nona9614.Staquia;

/// <summary>How <see cref="Algorithms.CompactNumbers" /> aligns two numbers of different lengths.</summary>
internal enum HalfMode
{
    /// <summary>Adds zeroes at the left of the shorter number (integers).</summary>
    Between,

    /// <summary>Adds zeroes at the right of the shorter number (fractions).</summary>
    Diverge,
}
