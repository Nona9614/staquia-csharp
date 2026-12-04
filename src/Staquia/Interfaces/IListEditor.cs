namespace Nona.Staquia;

/// <summary>Adds, moves and removes items, writing the new position into each changed value.
/// <see cref="LexicalList{TId, TItem}" /> implements it.</summary>
/// <typeparam name="TId">The type of the ids.</typeparam>
/// <typeparam name="TItem">The type of the values.</typeparam>
public interface IListEditor<TId, TItem>
    where TId : notnull
{
    /// <summary>Adds a value at the end.</summary>
    Result<LexicalItem<TId, TItem>, LexicalError> AddLast(TItem value);

    /// <summary>Adds a value at the start.</summary>
    Result<LexicalItem<TId, TItem>, LexicalError> AddFirst(TItem value);

    /// <summary>Removes the item with this id and returns its value.</summary>
    Result<TItem, LexicalError> Remove(TId id);

    /// <summary>Moves an item between two neighbors.</summary>
    Result<LexicalItem<TId, TItem>, LexicalError> Move(TId id, TId after, TId before);

    /// <summary>Moves an item right after another.</summary>
    Result<LexicalItem<TId, TItem>, LexicalError> MoveAfter(TId id, TId after);

    /// <summary>Moves an item right before another.</summary>
    Result<LexicalItem<TId, TItem>, LexicalError> MoveBefore(TId id, TId before);

    /// <summary>The position a value added at the start would get.</summary>
    PositionResult Head();

    /// <summary>The position a value added at the end would get.</summary>
    PositionResult Tail();

    /// <summary>Removes every item.</summary>
    void Clear();
}
