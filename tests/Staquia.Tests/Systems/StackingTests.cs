using static Nona9614.Staquia.Tests.Support.Systems;

namespace Nona9614.Staquia.Tests.Systems;

/// <summary><c>Next</c>, <c>Previous</c> and the edges of <c>N</c>: the port of the JavaScript stacking specs.</summary>
public sealed class StackingTests
{
    [Fact(DisplayName = "staquia_next_is_increasing: Should generate strictly increasing positions with next")]
    public void Next_Is_Increasing()
    {
        var sut = SpecSystem();
        var position = sut.Start().Unwrap();
        for (var i = 0; i < 100; i++)
        {
            var following = sut.Next(position).Unwrap();
            AssertBefore(position, following);
            position = following;
        }
    }

    [Fact(DisplayName = "staquia_previous_is_decreasing: Should generate strictly decreasing positions with previous")]
    public void Previous_Is_Decreasing()
    {
        var sut = SpecSystem();
        var position = sut.Start().Unwrap();
        for (var i = 0; i < 100; i++)
        {
            var preceding = sut.Previous(position).Unwrap();
            AssertBefore(preceding, position);
            position = preceding;
        }
    }

    [Fact(DisplayName = "staquia_next_previous_round_trip: Should return to the same position when going next and then previous")]
    public void Next_Previous_Round_Trip()
    {
        var sut = SpecSystem();
        var start = sut.Start().Unwrap();
        Assert.Equal(start, sut.Previous(sut.Next(start).Unwrap()).Unwrap());
        Assert.Equal(start, sut.Next(sut.Previous(start).Unwrap()).Unwrap());
    }

    [Theory(DisplayName = "staquia_next_keeps_leading_zeroes")]
    [InlineData("!!!a", "!!!b!")]
    [InlineData("!!ab", "!!ac!")]
    [InlineData("!!!z", "!!a!!")]
    [InlineData("!abc", "!abd!")]
    public void Next_Keeps_Leading_Zeroes(string text, string expected) =>
        Assert.Equal(expected, SpecSystem().Next(Forge(text)).Unwrap().ToString());

    [Theory(DisplayName = "staquia_previous_keeps_leading_zeroes")]
    [InlineData("!!ab", "!!aa!")]
    [InlineData("!!a!", "!!!z!")]
    [InlineData("!!!b", "!!!a!")]
    [InlineData("a!!!", "!zzz!")]
    public void Previous_Keeps_Leading_Zeroes(string text, string expected) =>
        Assert.Equal(expected, SpecSystem().Previous(Forge(text)).Unwrap().ToString());

    [Fact(DisplayName = "staquia_n_edges_reachable: Should reach the last and first values of N without errors")]
    public void N_Edges_Reachable()
    {
        Assert.Equal("zzzz!", SpecSystem().Next(Forge("zzzy")).Unwrap().ToString());
        Assert.Equal("!!!!!", SpecSystem().Previous(Forge("!!!a")).Unwrap().ToString());
    }

    [Theory(DisplayName = "staquia_next_overflow: Should fail with an overflow when going next from the last value of N")]
    [InlineData("zzzz")]
    [InlineData("zzzzm")]
    public void Next_Overflow(string text)
    {
        var result = SpecSystem().Next(Forge(text));
        AssertError<SystemOverflowError>(result);
        Assert.Equal(Direction.Next, ((SystemOverflowError)result.Error).Direction);
    }

    [Theory(DisplayName = "staquia_previous_overflow: Should fail with an overflow when going previous from the first value of N")]
    [InlineData("!!!!")]
    [InlineData("!!!!a")]
    public void Previous_Overflow(string text) => AssertError<SystemOverflowError>(SpecSystem().Previous(Forge(text)));

    [Theory(DisplayName = "staquia_walk_to_the_edge: Should never wrap around walking next or previous")]
    [InlineData("zzyr", true, "zzzz!")] // next_walk_to_end
    [InlineData("!!ah", false, "!!!!!")] // previous_walk_to_start
    public void Walk_To_The_Edge(string start, bool forward, string edge)
    {
        var sut = SpecSystem();
        var position = Forge(start);
        for (var i = 0; i < 100; i++)
        {
            var result = forward ? sut.Next(position) : sut.Previous(position);
            if (!result.TryGetValue(out var step, out var error))
            {
                Assert.IsType<SystemOverflowError>(error);
                Assert.Equal(edge, position.ToString());
                return;
            }

            if (forward)
            {
                AssertBefore(position, step);
            }
            else
            {
                AssertBefore(step, position);
            }

            position = step;
        }

        Assert.Fail("The edge of N was never reached.");
    }
}
