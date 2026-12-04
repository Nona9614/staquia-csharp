namespace Nona9614.Staquia;

public sealed partial class LexicalList<TId, TItem>
{
    /// <summary>Moves an item right after <paramref name="after" /> and right before <paramref name="before" />: only
    /// its position changes, it is the row to save. Both neighbors must be next to each other once the item leaves its
    /// place; an item that is already there doesn't change.</summary>
    public Result<LexicalItem<TId, TItem>, LexicalError> Move(TId id, TId after, TId before) => Move(id, true, after, true, before);

    /// <summary>Moves an item to the end, right after <paramref name="after" />, which must be the last item once the
    /// item leaves its place.</summary>
    public Result<LexicalItem<TId, TItem>, LexicalError> MoveAfter(TId id, TId after) => Move(id, true, after, false, default!);

    /// <summary>Moves an item to the start, right before <paramref name="before" />, which must be the first item once
    /// the item leaves its place.</summary>
    public Result<LexicalItem<TId, TItem>, LexicalError> MoveBefore(TId id, TId before) => Move(id, false, default!, true, before);

    private Result<LexicalItem<TId, TItem>, LexicalError> Move(TId id, bool hasAfter, TId after, bool hasBefore, TId before)
    {
        if (Find(id) is not { } item)
        {
            return Failed(LexicalError.NotFound(id));
        }

        LexicalItem<TId, TItem>? left = null;
        LexicalItem<TId, TItem>? right = null;
        if (hasAfter && (left = Find(after)) is null)
        {
            return Failed(LexicalError.NotFound(after));
        }

        if (hasBefore && (right = Find(before)) is null)
        {
            return Failed(LexicalError.NotFound(before));
        }

        if (CheckPlace(item, left, right) is { } error)
        {
            return Failed(error);
        }

        // Already in the requested place, nothing to do
        if (item.Previous == left && item.Next == right)
        {
            return Result<LexicalItem<TId, TItem>, LexicalError>.Ok(item);
        }

        var result = left is not null && right is not null
            ? System.Core(left.Position, right.Position)
            : left is not null ? System.Next(left.Position) : System.Previous(right!.Position);
        if (!result.TryGetValue(out var position, out var positionError))
        {
            return Failed(LexicalError.FromPosition(positionError, id));
        }

        // Unlinks the item from its place and wires it into the new one
        Unlink(item);
        item.Previous = left;
        item.Next = right;
        if (left is not null)
        {
            left.Next = item;
        }
        else
        {
            First = item;
        }

        if (right is not null)
        {
            right.Previous = item;
        }
        else
        {
            Last = item;
        }

        Reposition(item, position);
        return Result<LexicalItem<TId, TItem>, LexicalError>.Ok(item);
    }

    /// <summary>Why the item can't go between these neighbors, <see langword="null" /> if it can. The adjacency is
    /// checked as if the item was already unlinked from its place.</summary>
    private static LexicalError? CheckPlace(LexicalItem<TId, TItem> item, LexicalItem<TId, TItem>? left, LexicalItem<TId, TItem>? right)
    {
        if (left is null && right is null)
        {
            return LexicalError.MissingNeighbors(item.Id);
        }

        if (left == item || right == item)
        {
            return LexicalError.SelfNeighbor(item.Id);
        }

        var adjacent = left is not null
            ? (left.Next == item ? item.Next : left.Next) == right
            : (right!.Previous == item ? item.Previous : right.Previous) is null;
        return adjacent ? null : LexicalError.NotAdjacent(item.Id, left is null ? null : left.Id, right is null ? null : right.Id);
    }

    private static Result<LexicalItem<TId, TItem>, LexicalError> Failed(LexicalError error) =>
        Result<LexicalItem<TId, TItem>, LexicalError>.Err(error);
}
