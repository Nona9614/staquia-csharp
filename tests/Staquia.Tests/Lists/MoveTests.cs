using static Nona.Staquia.Tests.Support.Lists;
using Named = Nona.Staquia.Tests.Support.Named;

namespace Nona.Staquia.Tests.Lists;

/// <summary>Moving items: the port of the JavaScript list specs, with <c>Move</c>, <c>MoveAfter</c> and
/// <c>MoveBefore</c> for the neighbors.</summary>
public sealed class MoveTests
{
    [Fact(DisplayName = "lexical_list_move_missing: Should fail to move an item that does not exist")]
    public void Missing()
    {
        var items = Create(1, 2);
        AssertLexicalError(items.Move(3, 1, 2), LexicalErrorKind.NotFound);
        AssertLinks(items, 1, 2);
    }

    [Fact(DisplayName = "lexical_list_move_missing_neighbor: Should fail to move when a provided neighbor does not exist")]
    public void Missing_Neighbor()
    {
        var items = Create(1, 2, 3);
        AssertLexicalError(items.Move(1, 5, 6), LexicalErrorKind.NotFound);
        AssertLexicalError(items.Move(1, 3, 6), LexicalErrorKind.NotFound);
        AssertLexicalError(items.Move(3, 5, 1), LexicalErrorKind.NotFound);
        AssertLinks(items, 1, 2, 3);
    }

    [Fact(DisplayName = "lexical_list_move_next_to_itself: Should fail to move an item next to itself")]
    public void Next_To_Itself()
    {
        var items = Create(1, 2, 3);
        AssertLexicalError(items.Move(2, 2, 3), LexicalErrorKind.NotAdjacent);
        AssertLexicalError(items.Move(2, 1, 2), LexicalErrorKind.NotAdjacent);
        AssertLinks(items, 1, 2, 3);
    }

    [Fact(DisplayName = "lexical_list_move_not_adjacent: Should fail to move between two items that are not adjacent")]
    public void Not_Adjacent()
    {
        var items = Create(1, 2, 3, 4);
        var before = Positions(items);
        AssertLexicalError(items.Move(4, 1, 3), LexicalErrorKind.NotAdjacent);
        AssertLexicalError(items.Move(1, 4, 2), LexicalErrorKind.NotAdjacent);
        AssertLexicalError(items.Move(2, 3, 1), LexicalErrorKind.NotAdjacent);
        AssertLinks(items, 1, 2, 3, 4);
        Assert.Equal(before, Positions(items));
    }

    [Fact(DisplayName = "lexical_list_move_single_neighbor_not_at_end: Should fail to move to an end when the single neighbor is not at that end")]
    public void Single_Neighbor_Not_At_End()
    {
        var items = Create(1, 2, 3);
        AssertLexicalError(items.MoveAfter(3, 1), LexicalErrorKind.NotAdjacent);
        AssertLexicalError(items.MoveBefore(1, 3), LexicalErrorKind.NotAdjacent);
        AssertLinks(items, 1, 2, 3);
    }

    [Fact(DisplayName = "lexical_list_move_adjacent_after_unlink: Should accept neighbors that are only adjacent once the item is unlinked")]
    public void Adjacent_After_Unlink()
    {
        var items = Create(1, 2, 3, 4);
        items.Move(2, 3, 4).Unwrap();
        AssertLinks(items, 1, 3, 2, 4);
        var other = Create(1, 2, 3);
        other.MoveAfter(1, 3).Unwrap();
        AssertLinks(other, 2, 3, 1);
    }

    [Fact(DisplayName = "lexical_list_move_same_place: Should not change anything when moving an item to its current place")]
    public void Same_Place()
    {
        var items = Create(1, 2, 3);
        var position = items.Find(2)!.Position.ToString();
        items.Move(2, 1, 3).Unwrap();
        items.MoveBefore(1, 2).Unwrap();
        items.MoveAfter(3, 2).Unwrap();
        Assert.Equal(position, items.Find(2)!.Position.ToString());
        AssertLinks(items, 1, 2, 3);
    }

    [Fact(DisplayName = "lexical_list_move_last_to_front: Should move the last item to the front")]
    public void Last_To_Front()
    {
        var items = Create(1, 2, 3);
        var item = items.MoveBefore(3, 1).Unwrap();
        Assert.Null(item.Previous);
        Assert.Equal(1, item.Next!.Id);
        AssertLinks(items, 3, 1, 2);
    }

    [Fact(DisplayName = "lexical_list_move_first_to_end: Should move the first item to the end")]
    public void First_To_End()
    {
        var items = Create(1, 2, 3);
        var item = items.MoveAfter(1, 3).Unwrap();
        Assert.Equal(3, item.Previous!.Id);
        Assert.Null(item.Next);
        AssertLinks(items, 2, 3, 1);
    }

    [Theory(DisplayName = "lexical_list_move_to_middle: Should move the first or the last item between two others")]
    [InlineData(1, 2, 3, new[] { 2, 1, 3 })]
    [InlineData(3, 1, 2, new[] { 1, 3, 2 })]
    public void To_Middle(int id, int after, int before, int[] expected)
    {
        var items = Create(1, 2, 3);
        items.Move(id, after, before).Unwrap();
        AssertLinks(items, expected);
    }

    [Fact(DisplayName = "lexical_list_move_swap_pair: Should swap two items in a list of two")]
    public void Swap_Pair()
    {
        var items = Create(1, 2);
        items.MoveBefore(2, 1).Unwrap();
        AssertLinks(items, 2, 1);
        items.MoveAfter(2, 1).Unwrap();
        AssertLinks(items, 1, 2);
    }

    [Fact(DisplayName = "lexical_list_move_many: Should keep the list consistent after many consecutive moves")]
    public void Many()
    {
        var items = Create(1, 2, 3, 4, 5);
        var expected = new List<int> { 1, 2, 3, 4, 5 };
        foreach (var (id, after, before) in new (int, int?, int?)[] { (5, null, 1), (1, 4, null), (3, 5, 2), (2, null, 5), (4, 5, 3), (1, 2, 5) })
        {
            MoveTo(items, id, after, before).Unwrap();
            expected.Remove(id);
            expected.Insert(after is null ? 0 : expected.IndexOf(after.Value) + 1, id);
            AssertLinks(items, [.. expected]);
        }
    }

    [Fact(DisplayName = "lexical_list_move_same_gap: Should insert repeatedly at the same gap without breaking the order")]
    public void Same_Gap()
    {
        var expected = Enumerable.Range(1, 12).ToList();
        var items = Create([.. expected]);
        for (var i = 0; i < 10; i++)
        {
            var lastId = items.Last!.Value.Id;
            items.Move(lastId, expected[0], expected[1]).Unwrap();
            expected.Remove(lastId);
            expected.Insert(1, lastId);
            AssertLinks(items, [.. expected]);
        }
    }

    [Fact(DisplayName = "lexical_list_move_keeps_selection: Should keep the selection pointing to the moved item")]
    public void Keeps_Selection()
    {
        var items = Create(1, 2, 3);
        items.Select(1);
        items.MoveAfter(1, 3).Unwrap();
        Assert.Same(items.Last, items.Selected);
    }

    [Fact(DisplayName = "lexical_list_move_to: Should move with optional neighbors, value-type ids")]
    public void Move_To_Nullable_Struct()
    {
        var items = Create(1, 2, 3, 4);
        int? none = null;
        items.MoveTo(4, 1, 2).Unwrap();
        AssertLinks(items, 1, 4, 2, 3);
        items.MoveTo(1, 3, none).Unwrap();
        AssertLinks(items, 4, 2, 3, 1);
        items.MoveTo(3, none, 4).Unwrap();
        AssertLinks(items, 3, 4, 2, 1);
        AssertLexicalError(items.MoveTo(2, none, none), LexicalErrorKind.Position);
    }

    [Fact(DisplayName = "lexical_list_move_to_reference: Should move with optional neighbors, reference-type ids")]
    public void Move_To_Nullable_Class()
    {
        var items = new LexicalList<string, Named>(SpecSystem());
        foreach (var id in new[] { "a", "b", "c" })
        {
            items.AddLast(new Named(id)).Unwrap();
        }

        items.MoveTo("a", "c", null).Unwrap();
        Assert.Equal(["b", "c", "a"], items.Select(item => item.Id));
        items.MoveTo("a", null, "b").Unwrap();
        Assert.Equal(["a", "b", "c"], items.Select(item => item.Id));
        AssertLexicalError(items.MoveTo("a", null, null), LexicalErrorKind.Position);
    }
}
