using static Nona9614.Staquia.Tests.Support.Alphabet;

namespace Nona9614.Staquia.Tests.Unit;

/// <summary>The port of the JavaScript <c>number/compare.test.ts</c> and <c>number/shape.test.ts</c>.</summary>
public sealed class NumberTests
{
    [Theory]
    [InlineData("a", "b", -1)] // left_a_right_b
    [InlineData("b", "a", 1)] // left_b_right_a
    [InlineData("cba", "abc", 1)] // left_cba_right_abc: the long number is greater
    [InlineData("xyz", "xyy", 1)] // left_xyz_right_xyy: repeated digits
    [InlineData("!!n", "!n", 0)] // left_00n_right_0n: equal with leading zeroes
    [InlineData("n", "!!!n", 0)] // left_n_right_00n: equal with leading zeroes
    [InlineData("abc", "cba", -1)] // left_abc_right_cba: the long number is less
    [InlineData("xyy", "xyzr", -1)] // left_xyy_right_xyzr: repeated digits
    [InlineData("n", "n", 0)] // left_n_right_n
    [InlineData("xyz", "xyz", 0)] // left_xyz_right_xyz
    [InlineData("tr!xu!", "tr!kzn", 1)] // left_tr0xu0_right_tr0kzn: Should return 'greater'
    [InlineData("!ufad", "ufad", 0)] // left_0ufad_right_ufad: Should return 'equal'
    [InlineData("plkg", "plkga", -1)] // left_plkg_right_plkga: Should return 'less'
    public void Compare(string left, string right, int expected) =>
        Assert.Equal(expected, NumberCompare.Compare(Alpha(left), Alpha(right)));

    [Fact(DisplayName = "clone: Should clone all the digits")]
    public void Clone()
    {
        var sut = FromMap(new() { [0] = 1, [1] = 1, [2] = 1 });
        var copy = sut.Copy();
        Assert.Equal((0, 2), (sut.Lower, sut.Upper));
        Assert.Equal((0, 2), (copy.Lower, copy.Upper));
        Assert.Equal(new Dictionary<int, int> { [0] = 1, [1] = 1, [2] = 1 }, ToMap(copy));
        copy[0] = 5;
        Assert.Equal(1, sut[0]);
    }

    [Fact(DisplayName = "pop: Should go pop the last digit")]
    public void Pop()
    {
        var sut = FromMap(new() { [0] = 1, [1] = 1, [2] = 1 });
        sut.Pop();
        Assert.Equal((0, 1), (sut.Lower, sut.Upper));
        Assert.Equal([1, 1, 0], new[] { sut[0], sut[1], sut[2] });
    }

    [Fact(DisplayName = "expand: Should extend the number with 2 zeroes to the left")]
    public void Expand()
    {
        var abz = Alpha("abz");
        abz.Expand(2);
        Assert.Equal("!!abz", Text(abz));
    }

    [Fact(DisplayName = "extend: Should extend the number with 2 zeroes to the right")]
    public void Extend()
    {
        var abz = Alpha("abz");
        abz.Extend(2);
        Assert.Equal("abz!!", Text(abz));
    }

    [Fact(DisplayName = "stack: Should stack the passed number to the top of the caller")]
    public void Stack()
    {
        var number = Alpha("zzzz");
        number.Stack(Alpha("nnnn"));
        Assert.Equal("nnnnzzzz", Text(number));
    }

    [Theory]
    [InlineData("!!!z!!!", "z!!!")] // compact_number_000z000: Should remove all leading zeroes
    [InlineData("!!!!!!", "!")] // compact_number_000000: Should remove all leading zeroes
    public void Compact(string value, string expected)
    {
        var number = Alpha(value);
        number.Compact();
        Assert.Equal(expected, Text(number));
    }

    [Fact(DisplayName = "shrink: Should remove the least significant digits")]
    public void Shrink()
    {
        var sut = FromMap(new() { [0] = 1, [1] = 2, [2] = 3, [3] = 4 });
        sut.Shrink(2);
        Assert.Equal((0, 1), (sut.Lower, sut.Upper));
        Assert.Equal(new Dictionary<int, int> { [0] = 3, [1] = 4 }, ToMap(sut));
    }

    [Fact(DisplayName = "shrink_all: Should keep one digit when shrinking every digit")]
    public void Shrink_All()
    {
        var sut = FromMap(new() { [0] = 1, [1] = 2 });
        sut.Shrink(5);
        Assert.Equal(0, sut.Upper);
        Assert.Equal(0, sut[0]);
    }
}
