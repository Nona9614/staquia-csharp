namespace Nona.Staquia;

/// <summary>Why a <c>LexicalList</c> operation failed, the <see cref="LexicalError.Kind" /> of a
/// <see cref="LexicalError" />.</summary>
public enum LexicalErrorKind
{
    /// <summary>The item, or a neighbor passed to <c>Move</c>, is not in the list.</summary>
    NotFound,

    /// <summary>The neighbors passed to <c>Move</c> are not next to each other, or one is the item itself.</summary>
    NotAdjacent,

    /// <summary>A position could not be created (threshold or overflow), is empty or invalid, or <c>Move</c> got no
    /// neighbor to create it from.</summary>
    Position,

    /// <summary>An item whose id is <see langword="null" />.</summary>
    InvalidId,

    /// <summary>An item with an id that is already in the list.</summary>
    DuplicateId,

    /// <summary><c>Load</c> received items that are not sorted by position.</summary>
    NotOrdered,
}

/// <summary>
/// A <c>LexicalList</c> operation failed: <see cref="Kind" /> tells why and <see cref="Id" /> is the item that caused
/// it, if any. When an operation returns an error, neither the list nor your objects were changed, so it is safe to fix
/// the cause and try again. When a position caused it, <see cref="Cause" /> is that <see cref="PositionError" />.
/// </summary>
/// <param name="Kind">Why the operation failed.</param>
/// <param name="Message">What failed and how to fix it.</param>
/// <param name="Id">The id of the item that caused it, if any.</param>
/// <param name="Cause">The position error behind a <see cref="LexicalErrorKind.Position" /> error, if any.</param>
public sealed record LexicalError(LexicalErrorKind Kind, string Message, object? Id = null, PositionError? Cause = null) : StaquiaError
{
    /// <inheritdoc />
    public override string Message { get; } = Message;

    /// <summary>A position could not be created.</summary>
    internal static LexicalError FromPosition(PositionError error, object? id = null) =>
        new(LexicalErrorKind.Position, error.Message, id, error);

    /// <summary>There is no item with this id.</summary>
    internal static LexicalError NotFound(object? id) =>
        new(LexicalErrorKind.NotFound, $"The item was not found using the id {Show(id)}.", id);

    /// <summary>The id is already in the list.</summary>
    internal static LexicalError DuplicateId(object id) =>
        new(LexicalErrorKind.DuplicateId, $"The item id {Show(id)} already exists in the list.", id);

    /// <summary>The item id is <see langword="null" />.</summary>
    internal static LexicalError InvalidId() => new(LexicalErrorKind.InvalidId, "The item id can't be null.");

    /// <summary><c>Move</c> received no neighbor, so there is no position to create (<c>Position</c>, like
    /// JavaScript).</summary>
    internal static LexicalError MissingNeighbors(object id) =>
        new(LexicalErrorKind.Position, $"At least the item before or after must be provided to move the item (id: {Show(id)}).", id);

    /// <summary><c>Move</c> received the item itself as a neighbor.</summary>
    internal static LexicalError SelfNeighbor(object id) =>
        new(LexicalErrorKind.NotAdjacent, $"The item (id: {Show(id)}) can't be moved next to itself.", id);

    /// <summary>The neighbors given to <c>Move</c> are not next to each other (with one neighbor: it is not an
    /// end).</summary>
    internal static LexicalError NotAdjacent(object id, object? after, object? before)
    {
        var message = (after, before) switch
        {
            (not null, not null) => $"The item before (id: {Show(after)}) and the item after (id: {Show(before)}) are not adjacent.",
            (not null, null) => $"The item before (id: {Show(after)}) is not the last item, an item after must be provided.",
            _ => $"The item after (id: {Show(before)}) is not the first item, an item before must be provided.",
        };
        return new(LexicalErrorKind.NotAdjacent, message, id);
    }

    /// <summary><c>Load</c> received an item without a valid position.</summary>
    internal static LexicalError InvalidPosition(object id, string position, PositionError? reason)
    {
        var why = reason is null ? "The position is empty." : reason.Message;
        return new(
            LexicalErrorKind.Position,
            $"The item (id: {Show(id)}) has the invalid position {Show(position)}. {why} Load it with untrusted: true to repair it.",
            id,
            reason);
    }

    /// <summary><c>Load</c> received positions that are not in ascending order.</summary>
    internal static LexicalError NotOrdered(int index, object previousId, string previous, object id, string position) =>
        new(
            LexicalErrorKind.NotOrdered,
            $"The positions are not in ascending order (index {index}: id {Show(id)} {Show(position)} is not after id {Show(previousId)} {Show(previous)}). Check that the database compares positions byte by byte (Postgres: COLLATE \"C\"); if the rows really are unsorted, load them with untrusted: true to sort and repair them.",
            id);

    /// <summary>An id or a string as it reads in C#: strings quoted.</summary>
    private static string Show(object? value) => value switch
    {
        null => "null",
        string text => $"\"{text}\"",
        _ => Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? "null",
    };
}
