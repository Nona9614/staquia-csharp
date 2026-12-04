namespace Nona9614.Staquia;

/// <summary>The checks of a position against a system.</summary>
internal static class Verifier
{
    /// <summary>Whether the position is longer than the maximum length of the system.</summary>
    internal static bool HasOverflow(NumberSystem system, Position position) => position.Measured > system.LMax;

    /// <summary>Whether the position reached the threshold length of the system.</summary>
    internal static bool IsThresholdReached(NumberSystem system, Position position) => position.Measured >= system.LThreshold;

    /// <summary>Whether the position was created by a system with the same signature.</summary>
    internal static bool Owns(NumberSystem system, Position position) => position.Signature == system.Signature;
}
