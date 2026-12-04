using static Nona9614.Staquia.Tests.Support.Lists;
using Mulberry32 = Nona9614.Staquia.Tests.Support.Mulberry32;
using Value = Nona9614.Staquia.Tests.Support.Value;

namespace Nona9614.Staquia.Tests.Lists;

/// <summary>The ends, the ids, random operations and edge cases: the port of the JavaScript list specs.</summary>
public sealed class IntegrityTests
{
    private static void AssertHead(LexicalList<int, Value> items)
    {
        var head = items.Head().Unwrap();
        Assert.Equal(SpecSystem().Previous(items.First!.Position).Unwrap(), head);
        Assert.True(head < items.First.Position);
    }

    private static void AssertTail(LexicalList<int, Value> items)
    {
        var tail = items.Tail().Unwrap();
        Assert.Equal(SpecSystem().Next(items.Last!.Position).Unwrap(), tail);
        Assert.True(items.Last.Position < tail);
    }

    [Fact(DisplayName = "lexical_list_ends: The head and the tail follow the first and the last item and change nothing")]
    public void Ends()
    {
        Assert.Equal(PositionAt(0), New().Head().Unwrap().ToString());
        Assert.Equal(PositionAt(0), New().Tail().Unwrap().ToString());
        var items = Create(1, 2, 3);
        var before = Positions(items);
        AssertHead(items);
        AssertTail(items);
        Assert.Equal(PositionAt(3), items.Tail().Unwrap().ToString());
        Assert.Equal(before, Positions(items));
        items.Remove(1).Unwrap();
        items.MoveAfter(2, 3).Unwrap();
        AssertHead(items);
        AssertTail(items);
        var loaded = New();
        loaded.Load([new Value(1, "bbbb"), new Value(2, "cccc")]).Unwrap();
        AssertHead(loaded);
        AssertTail(loaded);
    }

    [Fact(DisplayName = "lexical_list_randomized: Should keep the list consistent against a reference array on random operations")]
    public void Randomized()
    {
        var random = new Mulberry32(0x5EED);
        var items = New();
        var reference = new List<int>();
        var nextId = 0;
        for (var step = 0; step < 400; step++)
        {
            var roll = random.Next();
            if (reference.Count < 2 || roll < 0.25)
            {
                items.AddLast(new Value(nextId)).Unwrap();
                reference.Add(nextId++);
            }
            else if (roll < 0.45)
            {
                items.AddFirst(new Value(nextId)).Unwrap();
                reference.Insert(0, nextId++);
            }
            else if (roll < 0.6)
            {
                var id = random.Pick(reference);
                items.Remove(id).Unwrap();
                reference.Remove(id);
            }
            else
            {
                var id = random.Pick(reference);
                var others = reference.Where(other => other != id).ToList();
                var gap = (int)(random.Next() * (others.Count + 1));
                int? after = gap > 0 ? others[gap - 1] : null;
                int? before = gap < others.Count ? others[gap] : null;
                var moved = MoveTo(items, id, after, before);
                if (moved.IsOk)
                {
                    others.Insert(gap, id);
                    reference = others;
                }
                else
                {
                    Assert.Equal(LexicalErrorKind.Position, moved.Error.Kind);
                    AssertLinks(items, [.. reference]);
                    items.Rebalance().Unwrap();
                }
            }

            AssertLinks(items, [.. reference]);
        }
    }

    [Fact(DisplayName = "lexical_list_zero_and_string_ids: Should work with id 0 and with string ids, the empty one included")]
    public void Zero_And_String_Ids()
    {
        var items = Create(0, 1, 2);
        items.Move(2, 0, 1).Unwrap();
        items.Repair(2).Unwrap();
        AssertLinks(items, 0, 2, 1);
        items.MoveAfter(0, 1).Unwrap();
        AssertLinks(items, 2, 1, 0);
        var named = new LexicalList<string, Support.Named>(SpecSystem());
        foreach (var name in new[] { "", "a", "b", "c" })
        {
            named.AddLast(new Support.Named(name)).Unwrap();
        }

        named.Remove("a").Unwrap();
        named.Move("", "b", "c").Unwrap();
        named.AddFirst(new Support.Named("d")).Unwrap();
        Assert.Equal(["d", "b", "", "c"], named.Select(item => item.Id));
        Assert.Equal(("b", "c"), (named.Find("")!.Previous!.Id, named.Find("")!.Next!.Id));
    }

    [Fact(DisplayName = "lexical_list_move_changes_single_position: Should only change the position of the moved item")]
    public void Move_Changes_Single_Position()
    {
        var items = Create(1, 2, 3, 4, 5);
        List<string> Stored() => [.. Enumerable.Range(1, 5).Select(id => items.Find(id)!.Value.Position)];
        foreach (var (id, after, before) in new (int, int?, int?)[] { (5, 1, 2), (1, 4, null), (3, 4, 1), (2, null, 5) })
        {
            var old = Stored();
            MoveTo(items, id, after, before).Unwrap();
            var now = Stored();
            for (var other = 1; other <= 5; other++)
            {
                Assert.Equal(other == id, now[other - 1] != old[other - 1]);
            }
        }
    }

    [Fact(DisplayName = "lexical_list_rebuild_from_stored_positions: Should rebuild the same list from the stored positions sorted as strings")]
    public void Rebuild_From_Stored_Positions()
    {
        var items = Create(1, 2, 3, 4, 5, 6);
        items.Move(6, 1, 2).Unwrap();
        items.MoveBefore(2, 1).Unwrap();
        items.AddFirst(new Value(7)).Unwrap();
        items.Remove(4).Unwrap();
        items.Move(7, 3, 5).Unwrap();
        items.Move(1, 6, 3).Unwrap();
        int[] expected = [2, 6, 1, 3, 7, 5];
        AssertLinks(items, expected);
        // The rows of a database, ORDER BY position
        var records = items.Select(item => new Value(item.Id, item.Value.Position)).OrderBy(row => row.Position, StringComparer.Ordinal);
        var reloaded = New();
        reloaded.Load(records).Unwrap();
        AssertLinks(reloaded, expected);
    }

    [Fact(DisplayName = "lexical_list_threshold_and_rebalance: Should fail without changes when a gap is exhausted and recover after rebalancing")]
    public void Threshold_And_Rebalance()
    {
        var items = Create(1, 2, 3);
        var order = new List<int> { 1, 2, 3 };
        var exhausted = false;
        for (var i = 0; i < 500 && !exhausted; i++)
        {
            var (first, last) = (items.First!, items.Last!);
            var before = Positions(items);
            var moved = items.Move(last.Id, first.Id, first.Next!.Id);
            if (moved.IsErr)
            {
                AssertLinks(items, [.. order]);
                Assert.Equal(before, Positions(items));
                Assert.Equal(LexicalErrorKind.Position, moved.Error.Kind);
                Assert.IsType<ThresholdReachedError>(moved.Error.Cause);
                exhausted = true;
                break;
            }

            order.Remove(last.Id);
            order.Insert(1, last.Id);
            AssertLinks(items, [.. order]);
        }

        Assert.True(exhausted, "The gap was never exhausted.");
        items.Rebalance().Unwrap();
        AssertLinks(items, [.. order]);
        items.Move(items.Last!.Id, items.First!.Id, items.First.Next!.Id).Unwrap();
    }

    [Fact(DisplayName = "lexical_list_push_past_n_end: Should fail without changes at the ends of N and recover after rebalancing")]
    public void Push_Past_N_End()
    {
        var items = New();
        items.Load([new Value(1, "zzzy")]).Unwrap();
        items.AddLast(new Value(2)).Unwrap();
        Assert.Equal("zzzz!", items.Last!.Position.ToString());
        AssertLexicalError(items.AddLast(new Value(3)), LexicalErrorKind.Position);
        AssertLinks(items, 1, 2);
        items.Rebalance().Unwrap();
        items.AddLast(new Value(3)).Unwrap();
        AssertLinks(items, 1, 2, 3);
        var start = New();
        start.Load([new Value(1, "!!!a")]).Unwrap();
        start.AddFirst(new Value(2)).Unwrap();
        Assert.Equal("!!!!!", start.First!.Position.ToString());
        AssertLexicalError(start.AddFirst(new Value(3)), LexicalErrorKind.Position);
        start.Rebalance().Unwrap();
        start.AddFirst(new Value(3)).Unwrap();
        AssertLinks(start, 3, 2, 1);
    }
}
