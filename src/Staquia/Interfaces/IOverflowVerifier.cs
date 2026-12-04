namespace Nona.Staquia;

/// <summary>Checks the length of a position against the limits of its system. <see cref="Staquia" /> implements
/// it.</summary>
public interface IOverflowVerifier
{
    /// <summary>Whether the position is longer than the maximum length of the system.</summary>
    bool HasOverflow(Position position);

    /// <summary>Whether the position reached the threshold: valid, but the list should be spaced again soon.</summary>
    bool IsThresholdReached(Position position);
}
