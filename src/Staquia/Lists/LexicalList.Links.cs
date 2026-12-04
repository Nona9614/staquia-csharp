namespace Nona9614.Staquia;

public sealed partial class LexicalList<TId, TItem>
{
    /// <summary>Adds a value at the end of the list, with the position after the last one (JavaScript
    /// <c>push</c>). Only the new item gets a position: it is the row to insert.</summary>
    public Result<LexicalItem<TId, TItem>, LexicalError> AddLast(TItem value) => Add(value, last: true);

    /// <summary>Adds a value at the start of the list, with the position before the first one (JavaScript
    /// <c>unshift</c>).</summary>
    public Result<LexicalItem<TId, TItem>, LexicalError> AddFirst(TItem value) => Add(value, last: false);

    /// <summary>Removes an item and gives its value back. No other item changes: the row to delete is the only
    /// one.</summary>
    public Result<TItem, LexicalError> Remove(TId id)
    {
        if (Find(id) is not { } item)
        {
            return Result<TItem, LexicalError>.Err(LexicalError.NotFound(id));
        }

        _items.Remove(id);
        Unlink(item);
        if (Selected == item)
        {
            Selected = null;
        }

        return Result<TItem, LexicalError>.Ok(item.Value);
    }

    /// <summary>Removes every item.</summary>
    public void Clear()
    {
        _items.Clear();
        (First, Last, Selected) = (null, null, null);
    }

    private Result<LexicalItem<TId, TItem>, LexicalError> Add(TItem value, bool last)
    {
        var id = _id(value);
        if (id is null)
        {
            return Result<LexicalItem<TId, TItem>, LexicalError>.Err(LexicalError.InvalidId());
        }

        if (_items.ContainsKey(id))
        {
            return Result<LexicalItem<TId, TItem>, LexicalError>.Err(LexicalError.DuplicateId(id));
        }

        if (!(last ? Tail() : Head()).TryGetValue(out var position, out var error))
        {
            return Result<LexicalItem<TId, TItem>, LexicalError>.Err(LexicalError.FromPosition(error, id));
        }

        var item = Wrap(id, value, position);
        if (last)
        {
            item.Previous = Last;
            if (Last is not null)
            {
                Last.Next = item;
            }
            else
            {
                First = item;
            }

            Last = item;
        }
        else
        {
            item.Next = First;
            if (First is not null)
            {
                First.Previous = item;
            }
            else
            {
                Last = item;
            }

            First = item;
        }

        _items[id] = item;
        return Result<LexicalItem<TId, TItem>, LexicalError>.Ok(item);
    }

    /// <summary>Joins the neighbors of an item that leaves its place.</summary>
    private void Unlink(LexicalItem<TId, TItem> item)
    {
        if (item.Previous is not null)
        {
            item.Previous.Next = item.Next;
        }
        else
        {
            First = item.Next;
        }

        if (item.Next is not null)
        {
            item.Next.Previous = item.Previous;
        }
        else
        {
            Last = item.Previous;
        }

        (item.Previous, item.Next) = (null, null);
    }
}
