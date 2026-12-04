using static Nona9614.Staquia.Tests.Support.Lists;
using Value = Nona9614.Staquia.Tests.Support.Value;

namespace Nona9614.Staquia.Tests.Lists;

/// <summary>Finding, selecting, indexing and deleting: the port of the JavaScript list specs.</summary>
public sealed class AccessTests
{
    [Fact(DisplayName = "lexical_list_find: Should find existing items and return null for missing ones")]
    public void Find()
    {
        var items = Create(1, 2, 3);
        Assert.Equal(2, items.Find(2)!.Id);
        Assert.Null(items.Find(4));
        Assert.True(items.Contains(2));
        Assert.False(items.Contains(4));
        Assert.True(items.TryGet(3, out var third) && third.Id == 3);
    }

    [Fact(DisplayName = "lexical_list_select: Should select an item and clear the selection with a missing id")]
    public void Select()
    {
        var items = Create(1, 2, 3);
        Assert.True(items.Select(2));
        Assert.Equal(2, items.Selected!.Id);
        Assert.False(items.Select(4));
        Assert.Null(items.Selected);
        items.Select(1);
        items.Deselect();
        Assert.Null(items.Selected);
    }

    [Fact(DisplayName = "lexical_list_at: Should return the item at the given index")]
    public void At()
    {
        var items = Create(10, 20, 30);
        Assert.Equal([10, 20, 30], Enumerable.Range(0, 3).Select(i => items[i].Id));
        Assert.Throws<ArgumentOutOfRangeException>(() => items[3]);
        Assert.Throws<ArgumentOutOfRangeException>(() => items[-1]);
    }

    [Fact(DisplayName = "lexical_list_delete_missing: Should fail to delete an item that does not exist")]
    public void Delete_Missing()
    {
        var items = Create(1, 2);
        AssertLexicalError(items.Remove(3), LexicalErrorKind.NotFound);
        AssertLinks(items, 1, 2);
    }

    [Theory(DisplayName = "lexical_list_delete: Should delete the only, the first, the last and a middle item")]
    [InlineData(new[] { 1 }, 1, new int[0])]
    [InlineData(new[] { 1, 2, 3 }, 1, new[] { 2, 3 })]
    [InlineData(new[] { 1, 2, 3 }, 3, new[] { 1, 2 })]
    [InlineData(new[] { 1, 2, 3 }, 2, new[] { 1, 3 })]
    public void Delete(int[] ids, int removed, int[] remaining)
    {
        var items = Create(ids);
        Assert.Equal(removed, items.Remove(removed).Unwrap().Id);
        AssertLinks(items, remaining);
    }

    [Fact(DisplayName = "lexical_list_delete_all: Should delete every item one by one")]
    public void Delete_All()
    {
        var items = Create(1, 2, 3, 4, 5);
        var remaining = new List<int> { 1, 2, 3, 4, 5 };
        foreach (var id in new[] { 3, 1, 5, 2, 4 })
        {
            items.Remove(id).Unwrap();
            remaining.Remove(id);
            AssertLinks(items, [.. remaining]);
        }
    }

    [Fact(DisplayName = "lexical_list_delete_twice: Should not delete the same item twice")]
    public void Delete_Twice()
    {
        var items = Create(1, 2);
        items.Remove(1).Unwrap();
        AssertLexicalError(items.Remove(1), LexicalErrorKind.NotFound);
        AssertLinks(items, 2);
    }

    [Fact(DisplayName = "lexical_list_delete_clears_the_selection")]
    public void Delete_Clears_The_Selection()
    {
        var items = Create(1, 2);
        items.Select(1);
        items.Remove(1).Unwrap();
        Assert.Null(items.Selected);
    }

    [Fact(DisplayName = "lexical_list_push_after_delete: Should keep appending after the new last item once the tail is deleted")]
    public void Push_After_Delete()
    {
        var items = Create(1, 2, 3);
        items.Remove(3).Unwrap();
        Assert.Equal(PositionAt(2), items.AddLast(new Value(4)).Unwrap().Position.ToString());
        AssertLinks(items, 1, 2, 4);
    }

    [Fact(DisplayName = "lexical_list_push_after_emptied: Should accept new items after the list was emptied")]
    public void Push_After_Emptied()
    {
        var items = Create(1, 2);
        items.Remove(1).Unwrap();
        items.Remove(2).Unwrap();
        items.AddLast(new Value(3)).Unwrap();
        items.AddLast(new Value(4)).Unwrap();
        AssertLinks(items, 3, 4);
    }
}
