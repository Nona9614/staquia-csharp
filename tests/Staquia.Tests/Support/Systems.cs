namespace Nona9614.Staquia.Tests.Support;

/// <summary>Helpers of the <c>Staquia</c> tests: the system of the JavaScript specs and the order assertions. Tests
/// unwrap results freely: a failure there is a failed test.</summary>
internal static class Systems
{
    internal const string AlphabetCharacters = "!abcdefghijklmnopqrstuvwxyz";
    internal const string DigitCharacters = "#0123456789";

    /// <summary>ln = 4, lz = 12 -> lmax = 16, threshold 0.15 -> 14.</summary>
    internal static Staquia SpecSystem() => Staquia.Create('!', 'a', 'z', 4, 12, 0.15);

    internal static Position Forge(string text) => SpecSystem().Forge(text).Unwrap();

    /// <summary><paramref name="left" /> is strictly before <paramref name="right" /> both as strings (what a database
    /// sorts) and as positions.</summary>
    internal static void AssertBefore(Position left, Position right)
    {
        Assert.True(string.CompareOrdinal(left.ToString(), right.ToString()) < 0, $"'{left}' must sort before '{right}'.");
        Assert.True(left < right);
        Assert.True(right > left);
    }

    internal static void AssertError<TError>(PositionResult result)
        where TError : PositionError
    {
        Assert.True(result.IsErr, $"Expected {typeof(TError).Name}, got {result}.");
        Assert.IsType<TError>(result.Error);
    }

    internal static void AssertInvalid(string text, int index)
    {
        var result = SpecSystem().Forge(text);
        AssertError<InvalidCharacterError>(result);
        Assert.Equal(index, ((InvalidCharacterError)result.Error).Index);
    }

    /// <summary>The system positions use only its characters and round-trip through <c>Forge</c>.</summary>
    internal static void AssertSystem(Staquia sut, string characters)
    {
        var start = sut.Start().Unwrap();
        var following = sut.Next(start).Unwrap();
        foreach (var position in new[] { start, following, sut.Core(start, following).Unwrap() })
        {
            var text = position.ToString();
            Assert.All(text, character => Assert.Contains(character, characters));
            var forged = sut.Forge(text).Unwrap();
            Assert.Equal(text, forged.ToString());
            Assert.Equal(position, forged);
        }
    }
}
