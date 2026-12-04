namespace Nona.Staquia;

/// <summary>Reads a list of positioned items in order, without changing it. <see cref="LexicalList{TId, TItem}" />
/// implements it.</summary>
/// <typeparam name="TId">The type of the ids.</typeparam>
/// <typeparam name="TItem">The type of the values.</typeparam>
public interface IListReader<TId, TItem> : IReadOnlyList<LexicalItem<TId, TItem>>
    where TId : notnull
{
    /// <summary>The first item, <see langword="null" /> when the list is empty.</summary>
    LexicalItem<TId, TItem>? First { get; }

    /// <summary>The last item, <see langword="null" /> when the list is empty.</summary>
    LexicalItem<TId, TItem>? Last { get; }

    /// <summary>The selected item, if any.</summary>
    LexicalItem<TId, TItem>? Selected { get; }

    /// <summary>The item with this id, <see langword="null" /> when there is none.</summary>
    LexicalItem<TId, TItem>? Find(TId id);

    /// <summary>The item with this id, if there is one.</summary>
    bool TryGet(TId id, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out LexicalItem<TId, TItem>? item);

    /// <summary>Whether an item has this id.</summary>
    bool Contains(TId id);

    /// <summary>Selects the item with this id; <see langword="false" /> when there is none.</summary>
    bool Select(TId id);

    /// <summary>Clears the selection.</summary>
    void Deselect();

    /// <summary>The items from the last to the first.</summary>
    IEnumerable<LexicalItem<TId, TItem>> Reversed();
}
