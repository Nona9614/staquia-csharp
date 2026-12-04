namespace Nona9614.Staquia.Tests.Behavior;

/// <summary>The noisy positions of a system: levels, seeds and switching the noise. The port of the JavaScript
/// <c>noise.spec.ts</c> through the Rust and Python tests.</summary>
public sealed class NoiseTests
{
    private static Staquia Alphabet(Noise noise) => Staquia.Alphabet(noise: noise);

    [Fact(DisplayName = "noise_off: Should create the same positions as before without noise")]
    public void Off()
    {
        var system = Alphabet(Noise.Off);
        var start = system.Start().Unwrap();
        var following = system.Next(start).Unwrap();
        Assert.Equal(["mmmmm!", "mmmmn!", "mmmmmn"], new[] { start, following, system.Core(start, following).Unwrap() }.Select(p => p.ToString()));
        Assert.True(system.IsDeterministic);
    }

    [Fact(DisplayName = "noise_stack: Should end the stacked positions with the random digits")]
    public void Stack()
    {
        // SplitMix64 from the seed 0 draws 0.8833..., 0.4315... and 0.0264...: the last random digit is 1 + floor(x * 26)
        Staquia.NoiseSeed(0);
        var low = Alphabet(Noise.Low);
        var start = low.Start().Unwrap();
        Assert.Equal("mmmmmw", start.ToString());
        Assert.Equal("mmmmnl", low.Next(start).Unwrap().ToString());
        Assert.Equal("mmmmla", low.Previous(start).Unwrap().ToString());
        // The first random digit is floor(x * 27) and can be the zero, only the last one can't
        Staquia.NoiseSeed(0);
        Assert.Equal("mmmmmwl", Alphabet(Noise.High).Start().Unwrap().ToString());
    }

    [Fact(DisplayName = "noise_seed_repeats: Should repeat the same positions with the same seed")]
    public void Seed_Repeats()
    {
        static List<string> Positions()
        {
            var system = Alphabet(Noise.High);
            var start = system.Start().Unwrap();
            var following = system.Next(start).Unwrap();
            return [.. new[] { start, following, system.Core(start, following).Unwrap() }.Select(p => p.ToString())];
        }

        Staquia.NoiseSeed(42);
        var first = Positions();
        Staquia.NoiseSeed(42);
        Assert.Equal(first, Positions());
        Staquia.NoiseSeed(43);
        Assert.NotEqual(first, Positions());
    }

    [Fact(DisplayName = "noise_threads_differ: Should give every thread its own seed")]
    public void Threads_Differ()
    {
        var draws = new List<string>[2];
        for (var i = 0; i < 2; i++)
        {
            var index = i;
            var thread = new System.Threading.Thread(() =>
            {
                var system = Alphabet(Noise.High);
                draws[index] = [.. Enumerable.Range(0, 8).Select(_ => system.Start().Unwrap().ToString())];
            });
            thread.Start();
            thread.Join();
        }

        Assert.NotEqual(draws[0], draws[1]);
    }

    [Fact(DisplayName = "noise_keeps_n: Should only add the random digits to Z: N is the exact one")]
    public void Keeps_N()
    {
        var exact = Alphabet(Noise.Off);
        Staquia.NoiseSeed(12);
        var noisy = Alphabet(Noise.High);
        var reference = exact.Start().Unwrap();
        for (var i = 0; i < 20; i++)
        {
            var position = noisy.Next(reference).Unwrap().ToString();
            var expected = exact.Next(reference).Unwrap();
            Assert.StartsWith(expected.ToString().Remove(5), position, StringComparison.Ordinal);
            Assert.Equal(7, position.Length);
            reference = expected;
        }
    }

    [Fact(DisplayName = "noise_switch: Should switch the noise off and on again, without changing the system")]
    public void Switch()
    {
        Staquia.NoiseSeed(0);
        var system = Alphabet(Noise.High);
        var exact = system.Deterministic();
        Assert.Equal("mmmmm!", exact.Start().Unwrap().ToString());
        Assert.True(exact.IsDeterministic);
        Assert.False(system.IsDeterministic);
        Assert.Equal(system, exact);
        Assert.Equal("mmmmmwl", exact.Noisy().Start().Unwrap().ToString());
        // Without noise, Noisy changes nothing
        var off = Alphabet(Noise.Off);
        Assert.Same(off, off.Noisy());
        Assert.Same(exact, exact.Deterministic());
    }

    [Fact(DisplayName = "collision_risk: Should return the position as a collision risk when the random digits don't fit whole")]
    public void Collision_Risk()
    {
        // ln = 2, lz = 4 with high noise: lu = 2, the random digits stop fitting whole when a gap is narrowed enough
        Staquia.NoiseSeed(7);
        var system = Staquia.Create('!', 'a', 'z', 2, 4, 0, Noise.High);
        var left = system.Start().Unwrap();
        var right = system.Next(left).Unwrap();
        CollisionRiskError? risk = null;
        for (var i = 0; i < 50 && risk is null; i++)
        {
            var result = system.Core(left, right);
            if (result.TryGetValue(out var core, out var error))
            {
                right = core;
            }
            else if (error is CollisionRiskError collision)
            {
                risk = collision;
            }
            else
            {
                right = error.Position ?? right;
            }
        }

        Assert.NotNull(risk);
        Assert.True(risk.IsWarning);
        Assert.InRange(risk.Random, 0, 1);
        Assert.True(system.IsCollisionRisk(risk.Position) || risk.Random == 0);
        Assert.False(system.Deterministic().IsCollisionRisk(left));
    }
}
