namespace Nona9614.Staquia.Tests.Behavior;

/// <summary>The results, the configuration errors and their messages: the same rules and messages as JavaScript,
/// Rust and Python.</summary>
public sealed class ResultTests
{
    [Fact(DisplayName = "result_ok: Should give the value of a success")]
    public void Ok()
    {
        var result = Result<int, string>.Ok(5);
        Assert.True(result.IsOk);
        Assert.False(result.IsErr);
        Assert.Equal(5, result.Value);
        Assert.Equal(5, result.Expect("five"));
        Assert.True(result.TryGetValue(out var value, out var error) && value == 5 && error is null);
        Assert.Equal("ok 5", result.Match(v => $"ok {v}", e => $"err {e}"));
        Assert.Throws<InvalidOperationException>(() => result.Error);
        Assert.Equal("Ok(5)", result.ToString());
    }

    [Fact(DisplayName = "result_err: Should throw a StaquiaException only when expect or unwrap is called on an error")]
    public void Err()
    {
        var result = Staquia.Alphabet().Forge("abC");
        Assert.True(result.IsErr);
        var invalid = Assert.IsType<InvalidCharacterError>(result.Error);
        Assert.Equal((2, 'C'), (invalid.Index, invalid.Character));
        var expected = Assert.Throws<StaquiaException>(() => result.Expect("a valid position"));
        Assert.StartsWith("a valid position: The character 'C' at index 2 of \"abC\"", expected.Message, StringComparison.Ordinal);
        Assert.Same(invalid, expected.Error);
        Assert.Same(invalid, Assert.Throws<StaquiaException>(() => result.Unwrap()).Error);
        Assert.Throws<InvalidOperationException>(() => result.Value);
        Assert.Equal("err", result.Match(_ => "ok", _ => "err"));
    }

    [Fact(DisplayName = "result_default: A default result is neither Ok nor an error")]
    public void Default()
    {
        var result = default(PositionResult);
        Assert.False(result.IsOk);
        Assert.False(result.IsErr);
        Assert.Throws<InvalidOperationException>(() => result.Error);
        Assert.Contains("never set", Assert.Throws<StaquiaException>(() => result.Expect("why")).Message, StringComparison.Ordinal);
    }

    [Theory(DisplayName = "create_errors: Should reject a configuration with the same messages as the other languages")]
    [InlineData('a', '!', 'z', 5, 15, 0.15, Noise.Off, CreateErrorKind.Order, "The characters must be zero < first <= last (got 'a', '!', 'z').")]
    [InlineData('!', 'a', '\uD800', 5, 15, 0.15, Noise.Off, CreateErrorKind.Character, "The character U+D800 can't be used: use characters up to U+FFFF and leave the surrogates (U+D800 to U+DFFF) out of the range.")]
    [InlineData('!', 'a', '', 5, 15, 0.15, Noise.Off, CreateErrorKind.Character, "The character U+E000 can't be used: use characters up to U+FFFF and leave the surrogates (U+D800 to U+DFFF) out of the range.")]
    [InlineData('!', 'a', 'z', 0, 15, 0.15, Noise.Off, CreateErrorKind.Length, "The lengths must be ln >= 1, lz >= 1 and ln + lz <= 32 (got ln = 0, lz = 15).")]
    [InlineData('!', 'a', 'z', 20, 13, 0.15, Noise.Off, CreateErrorKind.Length, "The lengths must be ln >= 1, lz >= 1 and ln + lz <= 32 (got ln = 20, lz = 13).")]
    [InlineData('!', 'a', 'z', 5, 15, 1.5, Noise.Off, CreateErrorKind.Threshold, "The threshold factor must be from 0 to 1 (got 1.5).")]
    [InlineData('!', 'a', 'z', 5, 3, 0.15, Noise.High, CreateErrorKind.Noise, "The noise 'high' takes 2 digits of lz, which must leave at least 2 for the order: lz >= 4 (got lz = 3).")]
    [InlineData('!', 'a', 'z', 5, 15, 0.15, (Noise)7, CreateErrorKind.Noise, "The noise must be 'off', 'low' or 'high' (got 7).")]
    public void Create_Errors(char zero, char first, char last, int ln, int lz, double threshold, Noise noise, CreateErrorKind kind, string message)
    {
        Assert.False(Staquia.TryCreate(zero, first, last, ln, lz, threshold, noise, out var system, out var error));
        Assert.Null(system);
        Assert.Equal((kind, message), (error.Kind, error.Message));
        var thrown = Assert.Throws<CreateException>(() => Staquia.Create(zero, first, last, ln, lz, threshold, noise));
        Assert.Equal(message, thrown.Message);
        Assert.Equal(error, thrown.Error);
        Assert.IsAssignableFrom<ArgumentException>(thrown);
    }

    [Fact(DisplayName = "create_valid: Should create a single digit range, a threshold of 0 or 1 and the longest system")]
    public void Create_Valid()
    {
        Assert.True(Staquia.TryCreate('!', 'a', 'a', 5, 15, 0.15, out var system, out _));
        Assert.Equal(2, system.Base);
        Assert.Equal(17, Staquia.Create('!', 'a', 'z', 5, 15, 0.15).ThresholdLength);
        Assert.True(Staquia.TryCreate('!', 'a', 'z', 12, 20, 0, out _, out _));
        Assert.True(Staquia.TryCreate('!', 'a', 'z', 5, 4, 1, Noise.High, out _, out _));
        Assert.Equal(32, Staquia.LengthLimit);
    }

    [Theory(DisplayName = "create_set_errors: Should reject character sets with too few, unsorted, repeated or astral characters")]
    [InlineData("", CreateErrorKind.FewCharacters, "A character set needs the zero and at least one digit (got 0 characters).")]
    [InlineData("0", CreateErrorKind.FewCharacters, "A character set needs the zero and at least one digit (got 1 characters).")]
    [InlineData("0bca", CreateErrorKind.Unsorted, "The characters of a set must be sorted by their code without repeating any (the character at index 3 is not greater than the one before it).")]
    [InlineData("0bb", CreateErrorKind.Unsorted, "The characters of a set must be sorted by their code without repeating any (the character at index 2 is not greater than the one before it).")]
    [InlineData("0ab😀", CreateErrorKind.Character, "The character U+1F600 can't be used: use characters up to U+FFFF and leave the surrogates (U+D800 to U+DFFF) out of the range.")]
    public void Create_Set_Errors(string characters, CreateErrorKind kind, string message)
    {
        Assert.False(Staquia.TryFromCharacters(characters, 5, 15, 0.15, Noise.Off, out _, out var error));
        Assert.Equal((kind, message), (error.Kind, error.Message));
        Assert.Throws<CreateException>(() => Staquia.FromCharacters(characters, 5, 15, 0.15));
    }

    [Fact(DisplayName = "errors_match_by_pattern: Errors are records that match in switch patterns and print their message")]
    public void Errors_Match_By_Pattern()
    {
        var system = Staquia.Create('!', 'a', 'z', 4, 12, 0.15);
        var description = system.Next(system.Forge("zzzz").Unwrap()) switch
        {
            { IsOk: true } => "ok",
            { Error: SystemOverflowError { Direction: Direction.Next } overflow } => $"overflow after {overflow.Position}",
            { Error: var other } => other.Message,
        };
        Assert.Equal("overflow after zzzz!", description);
        var error = system.Next(system.Forge("zzzz").Unwrap()).Error;
        Assert.Equal(error.Message, error.ToString());
        Assert.Equal("The position \"zzzz!\" has no next value as its 'n' section is already the last value of the system.", error.Message);
        Assert.False(error.IsWarning);
    }
}
