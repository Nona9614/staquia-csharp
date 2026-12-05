using static Nona.Staquia.Tests.Support.Lists;
using Named = Nona.Staquia.Tests.Support.Named;
using Value = Nona.Staquia.Tests.Support.Value;

namespace Nona.Staquia.Tests.Lists;

/// <summary>Loading rows: the port of the JavaScript <c>set</c> specs, with <c>setUntrusted</c> as
/// <c>Load(rows, untrusted: true)</c>.</summary>
public sealed class LoadTests
{
    private static List<int> AffectedIds(Result<IReadOnlyList<LexicalItem<int, Value>>, LexicalError> result) =>
        [.. result.Unwrap().Select(item => item.Id)];

    [Fact(DisplayName = "lexical_list_set: Should build the list from an array of items")]
    public void Set()
    {
        var items = New();
        Assert.Empty(items.Load([new Value(1, "aaaa"), new Value(2, "bbbb"), new Value(3, "cccc")]).Unwrap());
        AssertLinks(items, 1, 2, 3);
        Assert.Equal("bbbb!", items.Find(2)!.Position.ToString());
    }

    [Fact(DisplayName = "lexical_list_set_trusted_not_ordered: Should reject positions out of order keeping the current content")]
    public void Trusted_Not_Ordered()
    {
        var items = Create(1, 2);
        var values = new[] { new Value(7, "aaaa"), new Value(8, "cccc"), new Value(9, "bbbb") };
        var result = items.Load(values);
        AssertLexicalError(result, LexicalErrorKind.NotOrdered);
        Assert.Contains("(index 2: id 9 \"bbbb\" is not after id 8 \"cccc\")", result.Error.Message);
        Assert.Contains("COLLATE \"C\"", result.Error.Message);
        AssertLinks(items, 1, 2);
        Assert.Equal(["aaaa", "cccc", "bbbb"], values.Select(value => value.Position));
    }

    [Fact(DisplayName = "lexical_list_set_trusted_equal: Should reject equal positions when trusted")]
    public void Trusted_Equal()
    {
        var items = Create(1);
        AssertLexicalError(items.Load([new Value(7, "bbbb"), new Value(8, "bbbb!!")]), LexicalErrorKind.NotOrdered);
        AssertLinks(items, 1);
    }

    [Theory(DisplayName = "lexical_list_set_trusted_invalid_position: Should reject empty or invalid positions when trusted")]
    [InlineData("")]
    [InlineData("bbbbzzzzzzzzzz")]
    [InlineData("¼¼¼¼¿!")]
    public void Trusted_Invalid_Position(string stored)
    {
        var items = Create(1);
        var values = new[] { new Value(7, "aaaa"), new Value(8, stored) };
        AssertLexicalError(items.Load(values), LexicalErrorKind.Position);
        AssertLinks(items, 1);
        Assert.Equal("aaaa", values[0].Position);
    }

    [Fact(DisplayName = "lexical_list_set_untrusted_foreign_characters: Should repair positions with characters of another system")]
    public void Untrusted_Foreign_Characters()
    {
        var items = New();
        Assert.Equal([1, 3], AffectedIds(items.Load([new Value(1, "¼¼¼¼¼!"), new Value(2, "bbbb"), new Value(3, "aaAa")], untrusted: true)));
        AssertLinks(items, 2, 1, 3);
    }

    [Fact(DisplayName = "lexical_list_set_untrusted_sorted: Should not affect any item on sorted untrusted input")]
    public void Untrusted_Sorted()
    {
        var items = New();
        Assert.Empty(AffectedIds(items.Load([new Value(1, "aaaa"), new Value(2, "bbbb")], untrusted: true)));
        AssertLinks(items, 1, 2);
    }

    [Fact(DisplayName = "lexical_list_set_untrusted_out_of_order: Should sort untrusted input by position without changing any position")]
    public void Untrusted_Out_Of_Order()
    {
        var items = New();
        Assert.Empty(AffectedIds(items.Load([new Value(1, "cccc"), new Value(2, "aaaa"), new Value(3, "dddd"), new Value(4, "bbbb")], untrusted: true)));
        AssertLinks(items, 2, 4, 1, 3);
    }

    [Fact(DisplayName = "lexical_list_set_untrusted_equal: Should keep the first equal position and repair the others right after it")]
    public void Untrusted_Equal()
    {
        var items = New();
        var rows = new[] { new Value(1, "aaaa"), new Value(2, "bbbb"), new Value(3, "bbbb"), new Value(4, "bbbb!!"), new Value(5, "cccc") };
        var affected = items.Load(rows, untrusted: true).Unwrap();
        Assert.Equal([3, 4], affected.Select(item => item.Id));
        Assert.All(affected, item => Assert.Equal(item.Position.ToString(), item.Value.Position));
        AssertLinks(items, 1, 2, 3, 4, 5);
    }

    [Fact(DisplayName = "lexical_list_set_untrusted_missing_positions: Should append empty and invalid positions at the end in the incoming order")]
    public void Untrusted_Missing_Positions()
    {
        var items = New();
        Assert.Equal([1, 3], AffectedIds(items.Load([new Value(1, ""), new Value(2, "bbbb"), new Value(3, "bbbbzzzzzzzzzz"), new Value(4, "aaaa")], untrusted: true)));
        AssertLinks(items, 4, 2, 1, 3);
    }

    [Fact(DisplayName = "lexical_list_set_untrusted_no_positions: Should give positions from the start when none is valid")]
    public void Untrusted_No_Positions()
    {
        var items = New();
        Assert.Equal([1, 2, 3], AffectedIds(items.Load([new Value(1), new Value(2), new Value(3)], untrusted: true)));
        AssertLinks(items, 1, 2, 3);
        Assert.Equal(PositionAt(0), items.First!.Position.ToString());
    }

    [Fact(DisplayName = "lexical_list_set_untrusted_many_equal: Should repair many equal positions keeping them short")]
    public void Untrusted_Many_Equal()
    {
        var rows = Enumerable.Range(0, 31).Select(i => new Value(i, "bbbb")).Append(new Value(31, "bbbc")).ToList();
        var items = New();
        Assert.Equal(30, items.Load(rows, untrusted: true).Unwrap().Count);
        AssertLinks(items, [.. rows.Select(row => row.Id)]);
    }

    [Fact(DisplayName = "lexical_list_set_untrusted_respace: Should space every position again when there is no room to repair")]
    public void Untrusted_Respace()
    {
        var items = New();
        Assert.Equal([1, 2], AffectedIds(items.Load([new Value(1, "zzzz"), new Value(2, "zzzz")], untrusted: true)));
        AssertLinks(items, 1, 2);
        Assert.Equal(PositionAt(0), items.First!.Position.ToString());
    }

    [Fact(DisplayName = "lexical_list_set_invalid_ids: Should reject invalid or duplicated ids, trusted or not")]
    public void Invalid_Ids()
    {
        var items = Create(1, 2);
        AssertLexicalError(items.Load([new Value(7, "aaaa"), new Value(7, "bbbb")]), LexicalErrorKind.DuplicateId);
        AssertLexicalError(items.Load([new Value(7, "aaaa"), new Value(7, "bbbb")], untrusted: true), LexicalErrorKind.DuplicateId);
        AssertLinks(items, 1, 2);
        var named = new LexicalList<string, Named>(SpecSystem());
        AssertLexicalError(named.Load([new Named("a"), new Named(null)], untrusted: true), LexicalErrorKind.InvalidId);
    }

    [Fact(DisplayName = "lexical_list_set_replaces: Should replace the previous content, also with an empty array")]
    public void Replaces()
    {
        var items = Create(1, 2, 3);
        items.Select(1);
        items.Load([new Value(7, "aaaa"), new Value(8, "bbbb")]).Unwrap();
        AssertLinks(items, 7, 8);
        Assert.False(items.Contains(1));
        Assert.Null(items.Selected);
        items.Load([]).Unwrap();
        AssertLinks(items);
    }

    [Fact(DisplayName = "lexical_list_set_takes_any_enumerable: A query works like a list")]
    public void Takes_Any_Enumerable()
    {
        var items = New();
        items.Load(new[] { (1, "aaaa"), (2, "bbbb") }.Select(row => new Value(row.Item1, row.Item2))).Unwrap();
        AssertLinks(items, 1, 2);
    }

    [Fact(DisplayName = "lexical_list_set_then_mutate: Should allow push, delete and move after setting an array")]
    public void Then_Mutate()
    {
        var items = New();
        items.Load([new Value(1, "aaaa"), new Value(2, "bbbb")]).Unwrap();
        items.AddLast(new Value(3)).Unwrap();
        AssertLinks(items, 1, 2, 3);
        items.MoveBefore(3, 1).Unwrap();
        AssertLinks(items, 3, 1, 2);
        items.Remove(1).Unwrap();
        AssertLinks(items, 3, 2);
        items.Clear();
        AssertLinks(items);
    }
}
