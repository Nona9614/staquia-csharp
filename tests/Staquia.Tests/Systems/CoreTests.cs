using static Nona9614.Staquia.Tests.Support.Systems;

namespace Nona9614.Staquia.Tests.Systems;

/// <summary>Positions between two others: the port of the JavaScript <c>integration-tests/staquia</c> core specs.</summary>
public sealed class CoreTests
{
    [Fact(DisplayName = "staquia_core_between_adjacent: Should generate a position strictly between two adjacent positions")]
    public void Between_Adjacent()
    {
        var sut = SpecSystem();
        var start = sut.Start().Unwrap();
        var following = sut.Next(start).Unwrap();
        var core = sut.Core(start, following).Unwrap();
        AssertBefore(start, core);
        AssertBefore(core, following);
    }

    [Theory(DisplayName = "staquia_core_narrow: Should keep the order while narrowing a gap from either side")]
    [InlineData(false)]
    [InlineData(true)]
    public void Narrow(bool fromLeft)
    {
        var sut = SpecSystem();
        var left = sut.Start().Unwrap();
        var right = sut.Next(left).Unwrap();
        for (var i = 0; i < 500; i++)
        {
            var result = sut.Core(left, right);
            if (!result.TryGetValue(out var core, out var error))
            {
                Assert.True(error is ThresholdReachedError or SystemOverflowError);
                Assert.True(i > 0);
                return;
            }

            AssertBefore(left, core);
            AssertBefore(core, right);
            if (fromLeft)
            {
                left = core;
            }
            else
            {
                right = core;
            }
        }

        Assert.Fail("The gap was narrowed 500 times without reaching the threshold.");
    }

    [Fact(DisplayName = "staquia_core_argument_order: Should generate the same position regardless of the arguments order")]
    public void Argument_Order()
    {
        var sut = SpecSystem();
        var start = sut.Start().Unwrap();
        var following = sut.Next(sut.Next(start).Unwrap()).Unwrap();
        Assert.Equal(sut.Core(start, following).Unwrap().ToString(), sut.Core(following, start).Unwrap().ToString());
    }
}
