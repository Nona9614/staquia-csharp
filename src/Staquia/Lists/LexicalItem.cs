namespace Nona9614.Staquia;

/// <summary>
/// A value of a <see cref="LexicalList{TId, TItem}" /> with its position and its neighbors, like a
/// <see cref="LinkedListNode{T}" />. The list returns it from its operations: <see cref="Value" /> is your object (its
/// position string is always <see cref="Position" />), <see cref="Previous" /> and <see cref="Next" /> the items around
/// it. Only the list changes it.
/// </summary>
/// <typeparam name="TId">The type of the ids.</typeparam>
/// <typeparam name="TItem">The type of the values.</typeparam>
public sealed class LexicalItem<TId, TItem>
    where TId : notnull
{
    internal LexicalItem(TId id, TItem value, Position position)
    {
        Id = id;
        Value = value;
        Position = position;
    }

    /// <summary>The id of the value.</summary>
    public TId Id { get; }

    /// <summary>Your object.</summary>
    public TItem Value { get; }

    /// <summary>The position of the item.</summary>
    public Position Position { get; internal set; }

    /// <summary>The item before it, <see langword="null" /> for the first one.</summary>
    public LexicalItem<TId, TItem>? Previous { get; internal set; }

    /// <summary>The item after it, <see langword="null" /> for the last one.</summary>
    public LexicalItem<TId, TItem>? Next { get; internal set; }

    /// <summary>The id and the position, for logs and debugging.</summary>
    public override string ToString() => $"LexicalItem {{ Id = {Id}, Position = {Position} }}";
}
