using static Nona9614.Staquia.Tests.Support.Lists;
using Named = Nona9614.Staquia.Tests.Support.Named;
using Value = Nona9614.Staquia.Tests.Support.Value;

namespace Nona9614.Staquia.Tests.Lists;

/// <summary>Adding items: the port of the JavaScript list specs, with <c>push</c> and <c>unshift</c> named
/// <c>AddLast</c> and <c>AddFirst</c>.</summary>
public sealed class AddTests
{
    [Fact(DisplayName = "lexical_list_new_is_empty: A new list should be empty")]
    public void New_Is_Empty()
    {
        var items = New();
        AssertLinks(items);
        Assert.Null(items.Selected);
        Assert.Throws<ArgumentOutOfRangeException>(() => items[0]);
    }

    [Fact(DisplayName = "lexical_list_push_item_to_empty_list: Should push a single item to an empty list")]
    public void Push_Item_To_Empty_List()
    {
        var items = New();
        var value = new Value(1);
        var item = items.AddLast(value).Unwrap();
        Assert.Equal(1, item.Id);
        Assert.Equal(PositionAt(0), item.Position.ToString());
        Assert.Equal(PositionAt(0), value.Position);
        Assert.Null(item.Previous);
        Assert.Null(item.Next);
        AssertLinks(items, 1);
    }

    [Fact(DisplayName = "lexical_list_push_multiple_items: Should push multiple items, linking them in both directions")]
    public void Push_Multiple_Items()
    {
        var items = Create(1, 2, 3);
        var (first, second, third) = (items.Find(1)!, items.Find(2)!, items.Find(3)!);
        Assert.Equal((null, second), (first.Previous, first.Next));
        Assert.Equal((first, third), (second.Previous, second.Next));
        Assert.Equal((second, null), (third.Previous, third.Next));
        Assert.Equal([PositionAt(0), PositionAt(1), PositionAt(2)], new[] { first, second, third }.Select(i => i.Position.ToString()));
        AssertLinks(items, 1, 2, 3);
    }

    [Fact(DisplayName = "lexical_list_push_ignores_incoming_position: Should ignore the incoming position and always append at the tail")]
    public void Push_Ignores_Incoming_Position()
    {
        var items = Create(1);
        Assert.Equal(PositionAt(1), items.AddLast(new Value(2, "aaaa")).Unwrap().Position.ToString());
        AssertLinks(items, 1, 2);
    }

    [Fact(DisplayName = "lexical_list_push_many_items: Should push many items keeping the list consistent")]
    public void Push_Many_Items()
    {
        var ids = Enumerable.Range(1, 50).ToArray();
        AssertLinks(Create(ids), ids);
    }

    [Fact(DisplayName = "lexical_list_push_invalid_id: Should reject items with a null or repeated id, leaving the list unchanged")]
    public void Push_Invalid_Id()
    {
        var items = Create(1);
        AssertLexicalError(items.AddLast(new Value(1)), LexicalErrorKind.DuplicateId);
        AssertLinks(items, 1);
        var named = new LexicalList<string, Named>(SpecSystem());
        AssertLexicalError(named.AddLast(new Named(null)), LexicalErrorKind.InvalidId);
        AssertLexicalError(named.AddFirst(new Named(null)), LexicalErrorKind.InvalidId);
        Assert.Empty(named);
    }

    [Fact(DisplayName = "lexical_list_unshift_multiple_items: Should unshift multiple items, linking them in both directions")]
    public void Unshift_Multiple_Items()
    {
        var items = New();
        foreach (var id in new[] { 1, 2, 3 })
        {
            items.AddFirst(new Value(id)).Unwrap();
        }

        Assert.Equal(PositionAt(0), items.Find(1)!.Position.ToString());
        AssertLinks(items, 3, 2, 1);
    }

    [Fact(DisplayName = "lexical_list_unshift_ignores_incoming_position: Should ignore the incoming position and always insert at the head")]
    public void Unshift_Ignores_Incoming_Position()
    {
        var items = Create(1);
        var expected = SpecSystem().Previous(items.Find(1)!.Position).Unwrap().ToString();
        Assert.Equal(expected, items.AddFirst(new Value(2, "zzzz")).Unwrap().Position.ToString());
        AssertLinks(items, 2, 1);
    }

    [Fact(DisplayName = "lexical_list_unshift_many_items: Should unshift many items keeping the list consistent")]
    public void Unshift_Many_Items()
    {
        var items = New();
        for (var id = 1; id <= 50; id++)
        {
            items.AddFirst(new Value(id)).Unwrap();
        }

        AssertLinks(items, [.. Enumerable.Range(1, 50).Reverse()]);
    }

    [Fact(DisplayName = "lexical_list_unshift_and_push: Should mix push and unshift keeping the list consistent")]
    public void Unshift_And_Push()
    {
        var items = New();
        items.AddLast(new Value(1)).Unwrap();
        items.AddFirst(new Value(2)).Unwrap();
        items.AddLast(new Value(3)).Unwrap();
        items.AddFirst(new Value(4)).Unwrap();
        AssertLinks(items, 4, 2, 1, 3);
    }

    [Fact(DisplayName = "lexical_list_unshift_after_mutations: Should keep unshifting after the first item is deleted or moved")]
    public void Unshift_After_Mutations()
    {
        var items = Create(1, 2, 3);
        items.Remove(1).Unwrap();
        items.AddFirst(new Value(4)).Unwrap();
        AssertLinks(items, 4, 2, 3);
        items.MoveBefore(3, 4).Unwrap();
        items.AddFirst(new Value(5)).Unwrap();
        AssertLinks(items, 5, 3, 4, 2);
    }

    [Fact(DisplayName = "lexical_list_unshift_after_emptied: Should accept unshifted items after the list was emptied")]
    public void Unshift_After_Emptied()
    {
        var items = Create(1);
        items.Remove(1).Unwrap();
        items.AddFirst(new Value(2)).Unwrap();
        items.AddFirst(new Value(3)).Unwrap();
        AssertLinks(items, 3, 2);
    }

    [Fact(DisplayName = "lexical_list_requires_ipositioned: Should reject a value type without IPositioned when no functions are given")]
    public void Requires_IPositioned()
    {
        Assert.Throws<ArgumentException>(() => new LexicalList<int, string>(SpecSystem()));
        var rows = new LexicalList<int, (int Id, string Position)>(SpecSystem(), row => row.Id, row => row.Position, (_, _) => { });
        Assert.True(rows.AddLast((1, "")).IsOk);
    }
}
