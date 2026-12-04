using System.Collections;

namespace Nona.Staquia;

/// <summary>
/// A list that keeps the order of your values and their positions in sync, as a doubly linked list of items found by
/// their id. Every operation writes the new position into the changed values and returns them: in the usual case only
/// one, the only row to save. Nothing throws: the operations return a <see cref="Result{T, TError}" />, and when one
/// fails neither the list nor your values change.
/// </summary>
/// <remarks>It is a read-only list of <see cref="LexicalItem{TId, TItem}" /> in order, so LINQ works on it; indexing walks
/// the list (<c>O(n)</c>), <see cref="Find" /> is <c>O(1)</c>. Not thread-safe, like <see cref="List{T}" />.</remarks>
/// <typeparam name="TId">The type of the ids.</typeparam>
/// <typeparam name="TItem">The type of the values.</typeparam>
/// <example><code>
/// var list = new LexicalList&lt;int, TaskRow&gt;(Staquia.Ascii()); // TaskRow implements IPositioned&lt;int&gt;
/// list.Load(rows).Expect("rows read ORDER BY position");
/// if (list.Move(3, after: 1, before: 2).TryGetValue(out var moved, out var error)) Save(moved.Value);
/// </code></example>
public sealed partial class LexicalList<TId, TItem> : IListReader<TId, TItem>, IListEditor<TId, TItem>, IListSpacer<TId, TItem>
    where TId : notnull
{
    /// <summary>The items on each side of the repaired one that <see cref="Repair" /> spaces again first.</summary>
    public const int DefaultReach = 8;

    private readonly Dictionary<TId, LexicalItem<TId, TItem>> _items;
    private readonly Func<TItem, TId> _id;
    private readonly Func<TItem, string?> _position;
    private readonly Action<TItem, string> _write;

    /// <summary>A list of values that implement <see cref="IPositioned{TId}" />.</summary>
    /// <exception cref="ArgumentException"><typeparamref name="TItem" /> doesn't implement
    /// <see cref="IPositioned{TId}" />: use the constructor that takes the functions.</exception>
    public LexicalList(Staquia system)
        : this(
            system,
            item => Positioned(item).Id,
            item => Positioned(item).Position,
            (item, position) => Positioned(item).Position = position)
    {
        if (!typeof(IPositioned<TId>).IsAssignableFrom(typeof(TItem)))
        {
            throw new ArgumentException(
                $"{typeof(TItem).Name} doesn't implement IPositioned<{typeof(TId).Name}>: pass the functions that read its id and position.",
                nameof(system));
        }
    }

    /// <summary>A list of any values, with the functions that read their id and position and write the position.</summary>
    /// <param name="system">The system that creates the positions.</param>
    /// <param name="id">Reads the id of a value.</param>
    /// <param name="position">Reads the stored position of a value (when the list loads the rows).</param>
    /// <param name="setPosition">Writes a new position into a value.</param>
    public LexicalList(Staquia system, Func<TItem, TId> id, Func<TItem, string?> position, Action<TItem, string> setPosition)
    {
        System = system ?? throw new ArgumentNullException(nameof(system));
        _id = id ?? throw new ArgumentNullException(nameof(id));
        _position = position ?? throw new ArgumentNullException(nameof(position));
        _write = setPosition ?? throw new ArgumentNullException(nameof(setPosition));
        _items = [];
    }

    /// <summary>The system that creates the positions.</summary>
    public Staquia System { get; }

    /// <summary>The number of items.</summary>
    public int Count => _items.Count;

    /// <summary>The first item, <see langword="null" /> for an empty list.</summary>
    public LexicalItem<TId, TItem>? First { get; private set; }

    /// <summary>The last item, <see langword="null" /> for an empty list.</summary>
    public LexicalItem<TId, TItem>? Last { get; private set; }

    /// <summary>The selected item, for user interfaces; removing it deselects it.</summary>
    public LexicalItem<TId, TItem>? Selected { get; private set; }

    /// <summary>The item at this index: it walks the list from the nearest end, <c>O(n)</c>.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The index is outside the list.</exception>
    public LexicalItem<TId, TItem> this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "The index is outside the list.");
            }

            var fromStart = index < Count / 2;
            var item = fromStart ? First! : Last!;
            for (var steps = fromStart ? index : Count - 1 - index; steps > 0; steps--)
            {
                item = fromStart ? item.Next! : item.Previous!;
            }

            return item;
        }
    }

    /// <summary>The item with this id, <see langword="null" /> if there is none.</summary>
    public LexicalItem<TId, TItem>? Find(TId id) => id is not null && _items.TryGetValue(id, out var item) ? item : null;

    /// <summary>The item with this id, in one check.</summary>
    public bool TryGet(TId id, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out LexicalItem<TId, TItem>? item)
    {
        item = Find(id);
        return item is not null;
    }

    /// <summary>Whether an item has this id.</summary>
    public bool Contains(TId id) => Find(id) is not null;

    /// <summary>Selects the item with this id; an id that is not in the list deselects.</summary>
    /// <returns>Whether an item is selected.</returns>
    public bool Select(TId id)
    {
        Selected = Find(id);
        return Selected is not null;
    }

    /// <summary>Deselects the selected item.</summary>
    public void Deselect() => Selected = null;

    /// <summary>The position before the first item, the one <see cref="AddFirst" /> gives (<c>Start</c> for an empty
    /// list).</summary>
    public PositionResult Head() => First is { } first ? System.Previous(first.Position) : System.Start();

    /// <summary>The position after the last item, the one <see cref="AddLast" /> gives (<c>Start</c> for an empty
    /// list).</summary>
    public PositionResult Tail() => Last is { } last ? System.Next(last.Position) : System.Start();

    /// <summary>The items from the last to the first.</summary>
    public IEnumerable<LexicalItem<TId, TItem>> Reversed()
    {
        for (var item = Last; item is not null; item = item.Previous)
        {
            yield return item;
        }
    }

    /// <summary>The items in order.</summary>
    public IEnumerator<LexicalItem<TId, TItem>> GetEnumerator()
    {
        for (var item = First; item is not null; item = item.Next)
        {
            yield return item;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static IPositioned<TId> Positioned(TItem item) => (IPositioned<TId>)item!;

    /// <summary>Gives an item a new position, writing it into the value too.</summary>
    private void Reposition(LexicalItem<TId, TItem> item, Position position)
    {
        _write(item.Value, position.ToString());
        item.Position = position;
    }

    /// <summary>Wraps a value in a new item, writing its position into the value.</summary>
    private LexicalItem<TId, TItem> Wrap(TId id, TItem value, Position position)
    {
        _write(value, position.ToString());
        return new LexicalItem<TId, TItem>(id, value, position);
    }
}
