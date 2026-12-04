namespace Nona9614.Staquia;

/// <summary>The random digits of each <see cref="Noise" /> level.</summary>
internal static class NoiseLevels
{
    /// <summary>The random digits of a level: 0, 1 or 2 (<c>lr</c> of the number system).</summary>
    internal static int Digits(this Noise noise) => noise switch
    {
        Noise.Low => 1,
        Noise.High => 2,
        _ => 0,
    };

    /// <summary>The name of a level in the messages, the same in every language: <c>off</c>, <c>low</c> or
    /// <c>high</c>.</summary>
    internal static string Name(this Noise noise) => noise switch
    {
        Noise.Low => "low",
        Noise.High => "high",
        _ => "off",
    };
}
