namespace Nona.Staquia;

/// <summary>The configuration of a system and the lengths derived from it (JavaScript's <c>INumberSystem</c>). The
/// aggregates read the system through this interface, never through <see cref="NumberSystem" />.</summary>
internal interface INumberSystem
{
    /// <summary>The meaning of the digits: the characters and <c>ln</c>.</summary>
    Signature Signature { get; }

    /// <summary>The number of digits, the zero included.</summary>
    int Base { get; }

    /// <summary>The length of <c>N</c>.</summary>
    int Ln { get; }

    /// <summary>The maximum length of <c>Z</c>.</summary>
    int Lz { get; }

    /// <summary>The maximum length of a position, <c>ln + lz</c>.</summary>
    int LMax { get; }

    /// <summary>The threshold factor, from 0 to 1.</summary>
    double Factor { get; }

    /// <summary>The length that reaches the threshold, <c>ceil((1 - factor) * lmax)</c>.</summary>
    int LThreshold { get; }

    /// <summary>The random digits at the end of every new position.</summary>
    Noise Noise { get; }

    /// <summary>The number of random digits, from <see cref="Noise" />.</summary>
    int Lr { get; }

    /// <summary>The digits of <c>Z</c> left for the order, <c>lz - lr</c>.</summary>
    int Lu { get; }
}
