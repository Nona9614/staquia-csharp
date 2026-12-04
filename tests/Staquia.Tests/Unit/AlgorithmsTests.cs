using static Nona9614.Staquia.Tests.Support.Alphabet;

namespace Nona9614.Staquia.Tests.Unit;

/// <summary>The port of the JavaScript algorithm tests (28), with the names of the Rust tests.</summary>
public sealed class AlgorithmsTests
{
    private static void AssertNumber(Digits result, int lower, int upper, string expected)
    {
        Assert.Equal((lower, upper, expected), (result.Lower, result.Upper, Text(result)));
    }

    [Fact(DisplayName = "after: Should go one value after: the last digit carries to a new one")]
    public void After()
    {
        var result = Algorithms.After(Base, Alpha("z"), false);
        Assert.Equal(1, result.Upper);
        Assert.Equal("a!", Text(result));
    }

    [Theory]
    [InlineData("aaa", 2, "aab")] // number_aaa: Should go from 'aaa' to 'aab'
    [InlineData("az", 1, "b!")] // number_az: Should go (base * n + 1) place after
    [InlineData("azzz", 3, "b!!!")] // number_azzz: Should resolve multiple overflows
    public void After_Number(string value, int upper, string expected) =>
        AssertNumber(Algorithms.After(Base, Alpha(value), false), 0, upper, expected);

    [Theory]
    [InlineData("z", 0, "y")] // number_z: Should go one value before
    [InlineData("z!", 1, "yz")] // number_z0: Should go (base * n - 1) place before when starts with 'zero'
    public void Before_Number(string value, int upper, string expected) =>
        AssertNumber(Algorithms.Before(Base, Alpha(value), false), 0, upper, expected);

    [Theory]
    [InlineData("yz", "za", false, 0, 1, "z!")] // yz_za: Should resolve overflow after substraction
    [InlineData("akz", "abyn", false, 0, 3, "!ort")] // akz_abyn: Should resolve hidden leading zero
    [InlineData("!!abz", "abzaa", false, 0, 4, "!o!b!")] // 00abz_abzaa: Should consider leading zeroes
    [InlineData("abyzz", "abz", true, 0, 4, "!o!am")] // abyzz_abz_round: Should resolve a coersive no room
    [InlineData("r", "ri", false, -1, 1, "imm")] // r_ri: Should resolve hidden leading zero
    [InlineData("a", "z", false, -1, 0, "mm")] // a_z: Should get the exact middle point
    [InlineData("a", "z", true, 0, 0, "n")] // a_z_round: Should get the middle value rounded
    [InlineData("a", "c", true, 0, 0, "b")] // a_c_round: Should get the middle value rounded
    public void Between(string left, string right, bool roundUp, int lower, int upper, string expected) =>
        AssertNumber(Algorithms.Between(Base, Alpha(left), Alpha(right), roundUp), lower, upper, expected);

    [Theory]
    [InlineData("!xca", "!xaa", 0, 2, "!xb")] // 0xca_0xaa: Should handle complex numbers
    [InlineData("yz", "zzzy", 0, 1, "zl")] // yz_zzzy: Should avoid overlap in the limit of the system
    [InlineData("a", "zz", 0, 0, "n")] // a_zz: Should get the middle character ignoring the offset
    [InlineData("!!a", "!!z", 0, 2, "!!n")] // 00a_00z: Should ignore and concat again leading zeroes
    [InlineData("az", "b!", -1, 1, "azm")] // az_b0: Should extend itself when there is no room
    [InlineData("ng", "n", 0, 1, "nd")] // ng_n: Should order the values before evaluation
    [InlineData("abba", "abccc", 0, 3, "abbo")] // abba_abccc: Should ignore repeated values
    [InlineData("nnnn", "nnno", -1, 3, "nnnnm")] // nnnn_nnno: Should extend because zero space
    [InlineData("!", "z", 0, 0, "m")] // 0_z: Should get the value before the middle value
    [InlineData("a", "z", 0, 0, "n")] // a_z: Should get the middle value from the system
    public void Diverge(string left, string right, int lower, int upper, string expected) =>
        AssertNumber(Algorithms.Diverge(Base, Alpha(left), Alpha(right)), lower, upper, expected);

    [Theory]
    [InlineData("yz", "zlzz", "zzzy", 1, "zl")] // yz_zlzz_zzzy: Should clean the extra 'zz' values
    [InlineData("!xaa", "!xba", "!xca", 2, "!xb")] // 0xaa_0xba_0xca: Should clean the extra 'A' values
    [InlineData("az", "azm", "b!", 2, "azm")] // az_azm_b0: Should not clean the value as there is no space
    public void Clean(string before, string value, string after, int upper, string expected) =>
        AssertNumber(Algorithms.Clean(Alpha(value), Alpha(before), Alpha(after)), 0, upper, expected);

    [Fact(DisplayName = "substract_mmmm_from_mmmn: Should resolve when the left operand is smaller and result in 1")]
    public void Substract_Mmmm_From_Mmmn()
    {
        var (result, negative) = Algorithms.Substract(Base, Alpha("mmmm"), Alpha("mmmn"));
        Assert.True(negative);
        AssertNumber(result, 0, 0, "a");
    }
}
