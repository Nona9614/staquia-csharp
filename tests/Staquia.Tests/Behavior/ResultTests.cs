namespace Nona.Staquia.Tests.Behavior;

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

    private static readonly Result<int, string> Five = Result<int, string>.Ok(5);
    private static readonly Result<int, string> Failed = Result<int, string>.Err("failed");

    private static TOut Never<TIn, TOut>(TIn _) => throw new InvalidOperationException("called on the wrong case");

    [Fact(DisplayName = "result_map: Map changes the value of an Ok and MapErr the error of an Err, each passes the other case along")]
    public void Map()
    {
        Assert.Equal(Result<string, string>.Ok("50"), Five.Map(v => $"{v * 10}"));
        Assert.Equal(Result<string, string>.Err("failed"), Failed.Map(Never<int, string>));
        Assert.Equal(Result<int, int>.Err(6), Failed.MapErr(e => e.Length));
        Assert.Equal(Result<int, int>.Ok(5), Five.MapErr(Never<string, int>));
    }

    [Fact(DisplayName = "result_chain: AndThen chains an Ok and stops at an Err, OrElse recovers an Err and keeps an Ok")]
    public void Chain()
    {
        Assert.Equal(6, Five.AndThen(v => Result<int, string>.Ok(v + 1)).Value);
        Assert.Equal("second", Five.AndThen(_ => Result<int, string>.Err("second")).Error);
        Assert.Equal("failed", Failed.AndThen(Never<int, Result<int, string>>).Error);
        Assert.Equal(6, Failed.OrElse(e => Result<int, int>.Ok(e.Length)).Value);
        Assert.Equal(5, Five.OrElse(Never<string, Result<int, int>>).Value);
        var system = Staquia.Alphabet(noise: Noise.Off);
        Assert.Equal("mmmmn!", system.Start().AndThen(system.Next).Map(p => p.ToString()).UnwrapOr(""));
    }

    [Fact(DisplayName = "result_unwrap_or: UnwrapOr and UnwrapOrElse give the value or the fallback without throwing")]
    public void Unwrap_Or()
    {
        Assert.Equal(5, Five.UnwrapOr(0));
        Assert.Equal(0, Failed.UnwrapOr(0));
        Assert.Equal(5, Five.UnwrapOrElse(Never<string, int>));
        Assert.Equal(6, Failed.UnwrapOrElse(e => e.Length));
        Assert.Equal(0, default(Result<int, string>).UnwrapOr(0));
    }

    [Fact(DisplayName = "result_is_and: IsOkAnd and IsErrAnd test their own case only")]
    public void Is_And()
    {
        Assert.True(Five.IsOkAnd(v => v == 5));
        Assert.False(Five.IsOkAnd(v => v == 6));
        Assert.False(Failed.IsOkAnd(Never<int, bool>));
        Assert.True(Failed.IsErrAnd(e => e == "failed"));
        Assert.False(Five.IsErrAnd(Never<string, bool>));
        var system = Staquia.Create('!', 'a', 'z', 4, 12, 0.15);
        Assert.True(system.Next(system.Forge("zzzz").Unwrap()).IsErrAnd(e => e is SystemOverflowError));
    }

    [Fact(DisplayName = "result_inspect: Inspect and InspectErr read their own case and return the same result")]
    public void Inspect()
    {
        var seen = new List<object>();
        Assert.Equal(Five, Five.Inspect(v => seen.Add(v)).InspectErr(_ => throw new InvalidOperationException()));
        Assert.Equal(Failed, Failed.Inspect(_ => throw new InvalidOperationException()).InspectErr(e => seen.Add(e)));
        Assert.Equal([5, "failed"], seen);
    }

    [Fact(DisplayName = "result_helpers_default: The helpers that need the error of a default result throw, like Match")]
    public void Helpers_Default()
    {
        var unset = default(Result<int, string>);
        Assert.Throws<InvalidOperationException>(() => unset.Map(v => v));
        Assert.Throws<InvalidOperationException>(() => unset.MapErr(e => e));
        Assert.False(unset.IsOkAnd(_ => true));
        Assert.False(unset.IsErrAnd(_ => true));
        Assert.Throws<ArgumentNullException>(() => Five.Map<int>(null!));
    }

    [Theory(DisplayName = "create_errors:Should reject a configuration with the same messages as the other languages")]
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
