using static Nona9614.Staquia.Tests.Support.Systems;

namespace Nona9614.Staquia.Tests.Systems;

/// <summary>Forging and comparing positions: the port of the JavaScript <c>integration-tests/staquia</c> forge
/// specs.</summary>
public sealed class ForgeTests
{
    [Theory(DisplayName = "staquia_forge_pads: Should pad a short string to the right with zeroes")]
    [InlineData("abc", "abc!!")]
    [InlineData("xy", "xy!!!")]
    [InlineData("b", "b!!!!")]
    public void Pads(string text, string expected) => Assert.Equal(expected, Forge(text).ToString());

    [Fact(DisplayName = "staquia_forge_keeps_order: Should keep the string order of the forged strings")]
    public void Keeps_Order()
    {
        var positions = new[] { "abc", "abcs", "b", "bbbb", "mmmm!m", "mmmma", "xy", "zzzz" }.Select(Forge).ToList();
        for (var i = 1; i < positions.Count; i++)
        {
            AssertBefore(positions[i - 1], positions[i]);
        }
    }

    [Fact(DisplayName = "staquia_forge_round_trip: Should forge back the same position from its string representation")]
    public void Round_Trip()
    {
        var sut = SpecSystem();
        var start = sut.Start().Unwrap();
        var following = sut.Next(start).Unwrap();
        foreach (var position in new[] { start, following, sut.Previous(start).Unwrap(), sut.Core(start, following).Unwrap() })
        {
            var forged = sut.Forge(position.ToString()).Unwrap();
            Assert.Equal(position.ToString(), forged.ToString());
            Assert.Equal(position, forged);
        }
    }

    [Theory(DisplayName = "staquia_forge_rejects: Should reject the characters that are not digits")]
    [InlineData("¼¼¼¼¿!", 0)] // rejects_foreign_characters: from another system
    [InlineData("abcD", 3)] // rejects_foreign_characters: uppercase is below 'a'
    [InlineData("ab{c", 2)] // rejects_foreign_characters: right after the last character
    [InlineData("mmmm!m😀", 6)] // rejects_foreign_characters: outside the Basic Multilingual Plane
    [InlineData("a\"aa", 1)] // rejects_characters_between_zero_and_first
    [InlineData("aa`a", 2)] // rejects_characters_between_zero_and_first
    [InlineData("aaa0", 3)] // rejects_characters_between_zero_and_first
    public void Rejects(string text, int index) => AssertInvalid(text, index);

    [Fact(DisplayName = "staquia_forge_accepts_edge_characters: Should accept the zero, the first and the last characters")]
    public void Accepts_Edge_Characters() => Assert.Equal("!azz!a", Forge("!azz!a").ToString());

    [Fact(DisplayName = "staquia_compare_different_z_lengths: Should compare positions with different z lengths by their string order")]
    public void Compare_Different_Z_Lengths()
    {
        AssertBefore(Forge("mmmm!m"), Forge("mmmma"));
        AssertBefore(Forge("mmmm!"), Forge("mmmm!m"));
        AssertBefore(Forge("mmmma"), Forge("mmmmaa"));
        AssertBefore(Forge("mmmm!z"), Forge("mmmma!"));
    }

    [Fact(DisplayName = "staquia_compare_trailing_zeroes: Should consider trailing zeroes as equal positions")]
    public void Compare_Trailing_Zeroes()
    {
        Assert.Equal(Forge("mmmma"), Forge("mmmma!!"));
        Assert.Equal(Forge("mmmma").GetHashCode(), Forge("mmmma!!").GetHashCode());
    }
}
