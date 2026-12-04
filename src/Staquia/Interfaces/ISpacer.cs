namespace Nona.Staquia;

/// <summary>Plans the positions of many items at once. <see cref="Staquia" /> implements it.</summary>
public interface ISpacer
{
    /// <summary><paramref name="count" /> positions spread evenly between two others, at most 2 digits longer than
    /// <c>N</c>; <see langword="null" /> if they don't fit. Deterministic.</summary>
    IReadOnlyList<Position>? Spread(Position left, Position right, int count);

    /// <summary>Whether <paramref name="count" /> positions fit stacked from <see cref="IForger.Start" />:
    /// <see langword="null" /> when they do, else the error at the edge of <c>N</c>.</summary>
    SystemOverflowError? StackRoom(int count);
}
