namespace Nona9614.Staquia;

/// <summary>
/// Any error of the position functions (<c>Start</c>, <c>Next</c>, <c>Previous</c>, <c>Core</c>, <c>Forge</c>):
/// <see cref="SystemOverflowError" />, <see cref="ThresholdReachedError" />, <see cref="CollisionRiskError" />,
/// <see cref="SystemMismatchError" /> or <see cref="InvalidCharacterError" />.
/// </summary>
public abstract record PositionError : StaquiaError
{
    /// <summary>The position the error is about; <see langword="null" /> only for an
    /// <see cref="InvalidCharacterError" />.</summary>
    public abstract Position? Position { get; }

    /// <summary>Whether the error still carries a valid position (<see cref="ThresholdReachedError" /> and
    /// <see cref="CollisionRiskError" />): a warning to space the positions again soon, the position can be used.</summary>
    public bool IsWarning => this is ThresholdReachedError or CollisionRiskError;
}

/// <summary>
/// There is no valid position to create: the positions must be spaced again (<c>LexicalList.Repair</c>).
/// </summary>
/// <remarks>
/// <para>The new position would be longer than the max length <c>ln + lz</c> of the system (<see cref="Direction" /> is
/// <see langword="null" />): <see cref="Position" /> is the position that caused it, up to the first digit beyond the
/// limit, and <see cref="Length" /> its full length.</para>
/// <para>Or <c>Next</c> was asked for an <c>N</c> that is already the last value, or <c>Previous</c> for one that is
/// already the first value (<see cref="Direction" /> tells which): <see cref="Position" /> is the reference
/// position.</para>
/// </remarks>
/// <param name="Position">The position that caused it.</param>
/// <param name="Length">The length of the position.</param>
/// <param name="Limit">The max length of the system, <c>ln + lz</c>.</param>
/// <param name="Direction">The direction that has no value left, or <see langword="null" /> for a position that is too
/// long.</param>
public sealed record SystemOverflowError(Position Position, int Length, int Limit, Direction? Direction = null) : PositionError
{
    /// <inheritdoc />
    public override Position Position { get; } = Position;

    /// <inheritdoc />
    public override string Message => Direction switch
    {
        null => $"The position \"{Position}{(Length > Position!.Length ? "..." : "")}\" caused an overflow as its length '{Length}' is bigger than the allowed system length '{Limit}'.",
        Nona9614.Staquia.Direction.Next => $"The position \"{Position}\" has no next value as its 'n' section is already the last value of the system.",
        _ => $"The position \"{Position}\" has no previous value as its 'n' section is already the first value of the system.",
    };
}

/// <summary>
/// A new position <b>reached</b> the threshold length of the system: an early warning before the overflow. The
/// position is still valid and comes inside the error, so it can be used, but it is time to space the positions again
/// (<c>LexicalList.Repair</c>).
/// </summary>
/// <param name="Position">The new position, valid.</param>
/// <param name="Length">Its length.</param>
/// <param name="Threshold">The threshold length of the system.</param>
public sealed record ThresholdReachedError(Position Position, int Length, int Threshold) : PositionError
{
    /// <inheritdoc />
    public override Position Position { get; } = Position;

    /// <inheritdoc />
    public override string Message => $"The position \"{Position}\" with '{Length}' reached the threshold '{Threshold}'.";
}

/// <summary>
/// The random digits of the noise don't fit whole in <c>ln + lz</c>. The position is valid and keeps the order, but
/// with only <see cref="Random" /> random digits, so it is more likely to be equal to a position created at the same
/// time by another client. A warning, like <see cref="ThresholdReachedError" />: space the positions again.
/// </summary>
/// <param name="Position">The new position, valid.</param>
/// <param name="Random">How many random digits fit.</param>
public sealed record CollisionRiskError(Position Position, int Random) : PositionError
{
    /// <inheritdoc />
    public override Position Position { get; } = Position;

    /// <inheritdoc />
    public override string Message => $"The position \"{Position}\" only has room for {Random} of its random digits, so it is more likely to collide with a position created at the same time.";
}

/// <summary>
/// The position was created by a system with a different configuration (<c>zero</c>, <c>first</c>, <c>last</c> or
/// <c>ln</c>). Each configuration gives the digits a different meaning, so mixing them would create invalid positions.
/// Systems with the same configuration share positions.
/// </summary>
/// <param name="Position">The position of the other system.</param>
public sealed record SystemMismatchError(Position Position) : PositionError
{
    /// <inheritdoc />
    public override Position Position { get; } = Position;

    /// <inheritdoc />
    public override string Message => $"The position \"{Position}\" was created by a system with a different configuration, positions of different systems can't be mixed.";
}

/// <summary>
/// The string has a character that is not a digit of the system. Check positions coming from outside (an API, a form)
/// with <c>Forge</c> before storing them.
/// </summary>
/// <param name="Text">The string.</param>
/// <param name="Index">The index of the first invalid character, in UTF-16 units like JavaScript (the same as the
/// character index for every valid position).</param>
/// <param name="Digits">The digits of the system, in words.</param>
public sealed record InvalidCharacterError(string Text, int Index, string Digits) : PositionError
{
    /// <summary>Always <see langword="null" />: the string has no position.</summary>
    public override Position? Position => null;

    /// <summary>The invalid character.</summary>
    public char Character => Text[Index];

    /// <inheritdoc />
    public override string Message => $"The character '{Character}' at index {Index} of \"{Text}\" is not a digit of the system ({Digits}).";
}
