namespace Nona9614.Staquia.Tests.Systems;

/// <summary>The presets, the noise defaults and the room check.</summary>
public sealed class PresetsTests
{
    private static readonly Func<Staquia>[] s_presets =
        [() => Staquia.Default(), () => Staquia.Alphabet(), () => Staquia.Ascii(), () => Staquia.UrlSafe(), () => Staquia.Base36()];

    [Fact(DisplayName = "staquia_presets_start: Should create the start position of every preset")]
    public void Start()
    {
        var summary = s_presets.Select(preset => preset().Deterministic()).Select(sut => (sut.Base, sut.Start().Unwrap().ToString()));
        Assert.Equal([(1027, "ʰʰʰʰʰ!"), (27, "mmmmm!"), (90, "PPPPP!"), (64, "VVVVV-"), (36, "iiiii0")], summary);
    }

    [Fact(DisplayName = "staquia_presets_lengths: Should give every preset ln 5, lz 20 and a threshold of 0.15")]
    public void Lengths()
    {
        foreach (var preset in s_presets)
        {
            var sut = preset();
            Assert.Equal((5, 20, 25, 0.15, 22), (sut.Ln, sut.Lz, sut.MaxLength, sut.Threshold, sut.ThresholdLength));
        }
    }

    [Fact(DisplayName = "noise_defaults: Should use low noise in the presets and the default system, and none in create")]
    public void Noise_Defaults()
    {
        Assert.All(s_presets, preset => Assert.Equal(Noise.Low, preset().Noise));
        Assert.Equal(Noise.Off, Staquia.Create('!', 'a', 'z', 5, 15, 0.15).Noise);
        Assert.Equal(Noise.Off, Staquia.FromCharacters("0bcdfghjklmnpqrstvwxyz", 3, 8, 0.1).Noise);
    }

    [Fact(DisplayName = "presets_take_overrides: Should change the lengths and the noise of a preset")]
    public void Take_Overrides()
    {
        var sut = Staquia.UrlSafe(ln: 6, noise: Noise.Off);
        Assert.Equal((6, Noise.Off), (sut.Ln, sut.Noise));
        Assert.Equal("VVVVVV-", sut.Start().Unwrap().ToString());
        Assert.False(sut.Owns(Staquia.UrlSafe(noise: Noise.Off).Start().Unwrap()));
        Assert.Throws<CreateException>(() => Staquia.Alphabet(ln: 0));
    }

    [Fact(DisplayName = "staquia_presets_consecutive_set: Should store a set of consecutive characters as a range")]
    public void Consecutive_Set()
    {
        var letters = "!" + new string([.. Enumerable.Range('a', 26).Select(code => (char)code)]);
        var sut = Staquia.FromCharacters(letters, 5, 20, 0.15);
        Assert.Null(sut.Characters);
        Assert.Equal(Staquia.Alphabet(noise: Noise.Off), sut);
        var position = Staquia.Alphabet(noise: Noise.Off).Start().Unwrap();
        Assert.True(sut.Owns(position));
        Assert.Equal("mmmmn!", sut.Next(position).Unwrap().ToString());
    }

    [Fact(DisplayName = "systems_print_their_configuration: Should print the configuration of a system")]
    public void Print_Their_Configuration()
    {
        Assert.Equal("Staquia { Zero = '!', First = 'a', Last = 'z', Ln = 5, Lz = 20, Threshold = 0.15, Noise = Low }", Staquia.Alphabet().ToString());
        Assert.StartsWith("Staquia { Characters = \"0123456789abcdefghijklmnopqrstuvwxyz\"", Staquia.Base36(noise: Noise.Off).ToString(), StringComparison.Ordinal);
        Assert.Equal('ʰ', Staquia.Default().Middle);
        Assert.Equal(2, new HashSet<Staquia> { Staquia.Ascii(), Staquia.Ascii(), Staquia.Ascii(noise: Noise.High) }.Count);
    }

    [Theory(DisplayName = "stack_room_agrees_with_next: StackRoom(count) fails exactly when the count - 1 calls to next from start fail")]
    [InlineData('a', 'a', 1)]
    [InlineData('a', 'c', 1)]
    [InlineData('a', 'c', 2)]
    [InlineData('a', 'd', 2)]
    [InlineData('a', 'z', 2)]
    [InlineData('a', 'b', 3)]
    public void Stack_Room_Agrees_With_Next(char first, char last, int ln)
    {
        var sut = Staquia.Create('!', first, last, ln, 3, 0.0);
        var room = 0;
        var position = sut.Start().Unwrap();
        SystemOverflowError edge;
        while (true)
        {
            room++;
            var result = sut.Next(position);
            if (!result.TryGetValue(out var next, out var error))
            {
                edge = Assert.IsType<SystemOverflowError>(error);
                break;
            }

            position = next;
        }

        foreach (var count in new[] { 0, 1, Math.Max(room - 1, 0), room, room + 1, room + 10, int.MaxValue })
        {
            var error = sut.StackRoom(count);
            if (count <= room)
            {
                Assert.Null(error);
            }
            else
            {
                Assert.NotNull(error);
                Assert.Equal((edge.Position.ToString(), edge.Direction), (error.Position.ToString(), error.Direction));
            }
        }
    }

    [Fact(DisplayName = "spread_between_two_positions: Should spread positions evenly between two others")]
    public void Spread_Between_Two_Positions()
    {
        var sut = Staquia.Alphabet(noise: Noise.Off);
        var left = sut.Forge("mmmmm").Unwrap();
        var right = sut.Forge("mmmmn").Unwrap();
        var spread = sut.Spread(left, right, 3);
        Assert.NotNull(spread);
        var texts = spread.Select(position => position.ToString()).ToList();
        Assert.Equal(texts.OrderBy(text => text, StringComparer.Ordinal), texts);
        Assert.True(string.CompareOrdinal(left.ToString(), texts[0]) < 0 && string.CompareOrdinal(texts[texts.Count - 1], right.ToString()) < 0);
        Assert.Null(sut.Spread(left, right, 10_000));
    }
}
