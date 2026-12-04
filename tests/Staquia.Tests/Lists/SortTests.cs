using static Nona9614.Staquia.Tests.Support.Lists;
using Value = Nona9614.Staquia.Tests.Support.Value;

namespace Nona9614.Staquia.Tests.Lists;

/// <summary>Sorting, rebalancing and repairing: the port of the JavaScript list specs.</summary>
public sealed class SortTests
{
    /// <summary>N has one digit from "a" to "c": sorting has room for "b!" and "c!" only.</summary>
    private static LexicalList<int, Value> NoRoom()
    {
        var items = new LexicalList<int, Value>(Staquia.Create('!', 'a', 'c', 1, 3, 0.0));
        items.Load([new Value(1, "a!"), new Value(2, "b!"), new Value(3, "c!")]).Unwrap();
        return items;
    }

    private static readonly Comparison<Value> s_byId = (left, right) => left.Id.CompareTo(right.Id);
    private static readonly Comparison<Value> s_byIdDescending = (left, right) => right.Id.CompareTo(left.Id);

    [Fact(DisplayName = "lexical_list_sort_empty: Should sort an empty list without errors")]
    public void Sort_Empty()
    {
        var items = New();
        Assert.Empty(items.Sort(s_byId).Unwrap());
        AssertLinks(items);
    }

    [Fact(DisplayName = "lexical_list_sort_already_sorted: Should not affect any item when the list is already sorted")]
    public void Sort_Already_Sorted()
    {
        var items = Create(1, 2, 3);
        Assert.Empty(items.Sort(s_byId).Unwrap());
        AssertLinks(items, 1, 2, 3);
    }

    [Fact(DisplayName = "lexical_list_sort_reverse: Should reverse the list, relinking items and reporting changed positions")]
    public void Sort_Reverse()
    {
        var items = Create(1, 2, 3);
        Assert.Equal([3, 1], items.Sort(s_byIdDescending).Unwrap().Select(item => item.Id));
        AssertLinks(items, 3, 2, 1);
        Assert.Equal([PositionAt(0), PositionAt(1), PositionAt(2)], Positions(items));
        var other = Create(1, 2, 3);
        Assert.Equal([3, 1], other.Sort(Comparer<Value>.Create(s_byIdDescending)).Unwrap().Select(item => item.Id));
    }

    [Fact(DisplayName = "lexical_list_sort_is_stable: Should keep the order of equal values")]
    public void Sort_Is_Stable()
    {
        var items = Create(1, 2, 3, 4);
        items.Sort((left, right) => (left.Id % 2).CompareTo(right.Id % 2)).Unwrap();
        AssertLinks(items, 2, 4, 1, 3);
    }

    [Fact(DisplayName = "lexical_list_sort_after_moves: Should normalize positions after moves when rebalancing")]
    public void Sort_After_Moves()
    {
        var items = Create(1, 2, 3, 4);
        items.Move(4, 1, 2).Unwrap();
        items.MoveAfter(1, 3).Unwrap();
        AssertLinks(items, 4, 2, 3, 1);
        items.Rebalance().Unwrap();
        AssertLinks(items, 4, 2, 3, 1);
        Assert.Equal(Enumerable.Range(0, 4).Select(PositionAt), Positions(items));
    }

    [Fact(DisplayName = "lexical_list_sort_without_room: Should not change the list nor the objects when the system has no room")]
    public void Sort_Without_Room()
    {
        foreach (var operation in new Func<LexicalList<int, Value>, Result<IReadOnlyList<LexicalItem<int, Value>>, LexicalError>>[]
                 { items => items.Sort(s_byIdDescending), items => items.Rebalance(), items => items.Repair(2) })
        {
            var items = NoRoom();
            AssertLexicalError(operation(items), LexicalErrorKind.Position);
            AssertLinks(items, 1, 2, 3);
            Assert.Equal(["a!", "b!", "c!"], Positions(items));
            Assert.Equal(["a!", "b!", "c!"], items.Select(item => item.Value.Position));
        }
    }

    [Fact(DisplayName = "lexical_list_rebalance: Should rebalance keeping the order and report only the changed positions")]
    public void Rebalance()
    {
        var items = Create(1, 2, 3);
        items.Move(3, 1, 2).Unwrap();
        // The first item keeps the start position so it must not be reported
        Assert.Equal([3, 2], items.Rebalance().Unwrap().Select(item => item.Id));
        AssertLinks(items, 1, 3, 2);
        Assert.Equal([PositionAt(0), PositionAt(1), PositionAt(2)], Positions(items));
    }

    [Fact(DisplayName = "lexical_list_repair: Should repair an exhausted gap changing only the items near it")]
    public void Repair()
    {
        var items = Create([.. Enumerable.Range(1, 40)]);
        var (previous, id) = Exhaust(items, 10, 11);
        var before = Order(items);
        var affected = items.Repair(previous).Unwrap();
        Assert.InRange(affected.Count, 1, 17);
        Assert.All(affected, item => Assert.True(item.Position.Length <= 6));
        AssertLinks(items, [.. before]);
        items.Move(id, previous, 11).Unwrap();
    }

    [Fact(DisplayName = "lexical_list_repair_spaced: Should not change the positions that are already spaced")]
    public void Repair_Spaced()
    {
        var expected = Enumerable.Range(1, 40).ToArray();
        var items = Create(expected);
        Assert.Empty(items.Repair(20).Unwrap());
        AssertLinks(items, expected);
    }

    [Fact(DisplayName = "lexical_list_repair_at_an_end: Should stack the positions from the other side when the window reaches an end")]
    public void Repair_At_An_End()
    {
        var items = Create([.. Enumerable.Range(1, 20)]);
        var (previous, id) = Exhaust(items, 1, 2);
        var before = Order(items);
        var affected = items.Repair(previous).Unwrap();
        Assert.NotEmpty(affected);
        Assert.All(affected, item => Assert.Equal(5, item.Position.Length));
        AssertLinks(items, [.. before]);
        items.Move(id, previous, 2).Unwrap();
    }

    [Fact(DisplayName = "lexical_list_repair_whole_list: Should rebalance when the window covers the whole list")]
    public void Repair_Whole_List()
    {
        var items = Create(1, 2, 3);
        items.Move(3, 1, 2).Unwrap();
        Assert.Equal([3, 2], items.Repair(3).Unwrap().Select(item => item.Id));
        AssertLinks(items, 1, 3, 2);
        Assert.Equal([PositionAt(0), PositionAt(1), PositionAt(2)], Positions(items));
    }

    [Fact(DisplayName = "lexical_list_repair_reach: Should grow the window until the items fit")]
    public void Repair_Reach()
    {
        var items = Create([.. Enumerable.Range(1, 40)]);
        var (previous, id) = Exhaust(items, 10, 11);
        var before = Order(items);
        items.Repair(previous, 0).Unwrap();
        AssertLinks(items, [.. before]);
        items.Move(id, previous, 11).Unwrap();
    }

    [Fact(DisplayName = "lexical_list_repair_not_found: Should fail with NotFound when there is no item with the id")]
    public void Repair_Not_Found()
    {
        var items = Create(1, 2);
        AssertLexicalError(items.Repair(3), LexicalErrorKind.NotFound);
        AssertLinks(items, 1, 2);
    }
}
