using static Nona9614.Staquia.Tests.Support.Systems;

namespace Nona9614.Staquia.Tests.Systems;

/// <summary>Other systems and the overflow and threshold checks: the port of the JavaScript system specs.</summary>
public sealed class SystemsTests
{
    [Fact(DisplayName = "staquia_systems_independent: Should print each system positions with its own characters")]
    public void Independent()
    {
        var alphabet = Staquia.Create('!', 'a', 'z', 4, 12, 0.15);
        var digits = Staquia.Create('#', '0', '9', 4, 12, 0.15);
        var before = alphabet.Start().Unwrap().ToString();
        AssertSystem(alphabet, AlphabetCharacters);
        AssertSystem(digits, DigitCharacters);
        // Creating more systems after must not change the previous ones
        Assert.Throws<CreateException>(() => Staquia.Create('~', 'A', 'Z', 3, 8, 0.15));
        _ = Staquia.Default();
        AssertSystem(alphabet, AlphabetCharacters);
        AssertSystem(digits, DigitCharacters);
        Assert.Equal(before, alphabet.Start().Unwrap().ToString());
    }

    [Fact(DisplayName = "staquia_systems_base_untouched: Positions of different systems never affect each other")]
    public void Base_Untouched()
    {
        var alphabet = Staquia.Create('!', 'a', 'z', 4, 12, 0.15);
        var digits = Staquia.Create('#', '0', '9', 4, 12, 0.15);
        Assert.Equal(["mmmm!", "4444#"], new[] { alphabet.Start().Unwrap().ToString(), digits.Start().Unwrap().ToString() });
    }

    [Fact(DisplayName = "staquia_systems_instance_of: Should create Position values")]
    public void Instance_Of()
    {
        var position = SpecSystem().Start().Unwrap();
        Assert.Equal("mmmm!", position.ToString());
        Assert.Equal(5, position.Length);
        Assert.Equal([13, 13, 13, 13], position.N);
        Assert.Equal([0], position.Z);
    }

    [Fact(DisplayName = "staquia_systems_same_configuration: Should accept positions from another system with the same configuration")]
    public void Same_Configuration()
    {
        var first = Staquia.Create('!', 'a', 'z', 4, 12, 0.15);
        var second = Staquia.Create('!', 'a', 'z', 4, 12, 0.15);
        var start = first.Start().Unwrap();
        Assert.Equal("mmmn!", second.Next(start).Unwrap().ToString());
        Assert.Equal("mmml!", second.Previous(start).Unwrap().ToString());
        Assert.True(second.Core(start, second.Next(start).Unwrap()).IsOk);
        Assert.Equal(first, second);
    }

    [Fact(DisplayName = "staquia_systems_mismatch: Should reject positions from a system with a different configuration")]
    public void Mismatch()
    {
        var alphabet = Staquia.Create('!', 'a', 'z', 4, 12, 0.15);
        var digits = Staquia.Create('#', '0', '9', 4, 12, 0.15);
        var longer = Staquia.Create('!', 'a', 'z', 5, 12, 0.15);
        var own = alphabet.Start().Unwrap();
        var foreign = digits.Start().Unwrap();
        AssertError<SystemMismatchError>(alphabet.Next(foreign));
        AssertError<SystemMismatchError>(alphabet.Previous(foreign));
        AssertError<SystemMismatchError>(alphabet.Core(own, foreign));
        AssertError<SystemMismatchError>(alphabet.Core(foreign, own));
        // The same characters with a different n length give the digits another meaning
        AssertError<SystemMismatchError>(longer.Next(own));
        Assert.False(alphabet.Owns(foreign));
    }

    [Theory(DisplayName = "staquia_sync_checks_agree_with_errors: Should agree with the errors returned by forge at every length boundary")]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(15)]
    [InlineData(16)]
    [InlineData(17)]
    public void Sync_Checks_Agree_With_Errors(int length)
    {
        var sut = SpecSystem();
        var text = "mmmm" + new string('a', length - 4);
        switch (sut.Forge(text))
        {
            case { IsOk: true } result:
                Assert.False(sut.HasOverflow(result.Value));
                Assert.False(sut.IsThresholdReached(result.Value));
                break;
            case { Error: ThresholdReachedError warning }:
                Assert.False(sut.HasOverflow(warning.Position));
                Assert.True(sut.IsThresholdReached(warning.Position));
                break;
            case { Error: SystemOverflowError overflow }:
                Assert.Equal((length, 16), (overflow.Length, overflow.Limit));
                Assert.Equal(text, overflow.Position.ToString());
                Assert.True(sut.HasOverflow(overflow.Position));
                break;
            default:
                Assert.Fail("Unexpected result.");
                break;
        }
    }

    [Fact(DisplayName = "staquia_sync_checks_measure_like_creation: Should measure the length like the functions that create the positions")]
    public void Sync_Checks_Measure_Like_Creation()
    {
        // lmax = 6 and lthreshold = 6: "mmmmm!" is created as 5 digits, the zero that completes it doesn't count
        var tight = Staquia.Create('!', 'a', 'z', 5, 1, 0.0);
        var start = tight.Start().Unwrap();
        Assert.Equal("mmmmm!", start.ToString());
        Assert.False(tight.IsThresholdReached(start));
        Assert.False(tight.HasOverflow(start));
        // lthreshold = 3: "ab" has 2 characters, below the threshold
        var half = Staquia.Create('!', 'a', 'z', 5, 1, 0.5);
        var shortPosition = half.Forge("ab").Unwrap();
        Assert.Equal("ab!!!!", shortPosition.ToString());
        Assert.False(half.IsThresholdReached(shortPosition));
        // The start position (5 digits) reaches it, and the check agrees with the error
        var error = Assert.IsType<ThresholdReachedError>(half.Start().Error);
        Assert.True(half.IsThresholdReached(error.Position));
    }
}
