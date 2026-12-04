namespace Nona.Staquia;

/// <summary>Gives positions to many items at once: loading, sorting, spacing again and repairing.
/// <see cref="LexicalList{TId, TItem}" /> implements it.</summary>
/// <typeparam name="TId">The type of the ids.</typeparam>
/// <typeparam name="TItem">The type of the values.</typeparam>
public interface IListSpacer<TId, TItem>
    where TId : notnull
{
    /// <summary>Replaces the items with these values, read in order; <paramref name="untrusted" /> checks, sorts and
    /// fixes their stored positions.</summary>
    Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Load(IEnumerable<TItem> values, bool untrusted = false);

    /// <summary>Sorts the items (stable) and gives them new positions.</summary>
    Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Sort(Comparison<TItem> comparison);

    /// <summary>Sorts the items (stable) and gives them new positions.</summary>
    Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Sort(IComparer<TItem> comparer);

    /// <summary>Spaces every item again, keeping their order.</summary>
    Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Rebalance();

    /// <summary>Spaces the items around one again, reaching further when they don't fit.</summary>
    Result<IReadOnlyList<LexicalItem<TId, TItem>>, LexicalError> Repair(TId id, int reach = LexicalList<TId, TItem>.DefaultReach);
}
