namespace Nona.Staquia;

/// <summary>
/// <c>MoveTo</c>: a move whose neighbors may be missing, as they come from a request (a drop at the top has no item
/// before it). It picks <c>Move</c>, <c>MoveAfter</c> or <c>MoveBefore</c> for you.
/// </summary>
/// <example>
/// <code>
/// // PUT /tasks/3/position { "after": 1, "before": null }: to the end, after 1
/// var moved = list.MoveTo(3, request.After, request.Before);
/// </code>
/// </example>
public static class LexicalListMoves
{
    /// <summary>Moves an item between <paramref name="after" /> and <paramref name="before" />, either of which may be
    /// <c>null</c>: only <paramref name="after" /> moves it to the end, only <paramref name="before" /> to the start.
    /// Both <c>null</c> fails with a <see cref="LexicalErrorKind.Position" /> error, as <c>Move</c> with no neighbor.</summary>
    public static Result<LexicalItem<TId, TItem>, LexicalError> MoveTo<TId, TItem>(
        this LexicalList<TId, TItem> list, TId id, TId? after, TId? before)
        where TId : struct =>
        list.Move(id, after.HasValue, after.GetValueOrDefault(), before.HasValue, before.GetValueOrDefault());

    /// <summary>Moves an item between <paramref name="after" /> and <paramref name="before" />, either of which may be
    /// <c>null</c>: only <paramref name="after" /> moves it to the end, only <paramref name="before" /> to the start.
    /// Both <c>null</c> fails with a <see cref="LexicalErrorKind.Position" /> error, as <c>Move</c> with no neighbor.</summary>
    public static Result<LexicalItem<TId, TItem>, LexicalError> MoveTo<TId, TItem>(
        this LexicalList<TId, TItem> list, TId id, TId? after, TId? before)
        where TId : class =>
        list.Move(id, after is not null, after!, before is not null, before!);
}
