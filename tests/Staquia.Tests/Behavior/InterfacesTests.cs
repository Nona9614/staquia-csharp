using static Nona.Staquia.Tests.Support.Lists;
using Value = Nona.Staquia.Tests.Support.Value;

namespace Nona.Staquia.Tests.Behavior;

/// <summary>The library through its interfaces only: a system as <see cref="IForger" />, <see cref="ISpacer" />,
/// <see cref="IOverflowVerifier" /> and <see cref="IConfigurableNoise{TSystem}" />, and a list as its reader, editor
/// and spacer, so code can depend on them and swap the implementation.</summary>
public sealed class InterfacesTests
{
    /// <summary>A decorator: counts the positions created and delegates to any forger.</summary>
    private sealed class CountingForger(IForger inner) : IForger
    {
        public int Created { get; private set; }

        public PositionResult Start() => Count(inner.Start());

        public PositionResult Next(Position reference) => Count(inner.Next(reference));

        public PositionResult Previous(Position reference) => Count(inner.Previous(reference));

        public PositionResult Core(Position before, Position after) => Count(inner.Core(before, after));

        public PositionResult Forge(string text) => inner.Forge(text);

        public PositionResult FromDigits(IReadOnlyList<int> digits) => inner.FromDigits(digits);

        private PositionResult Count(PositionResult result)
        {
            Created++;
            return result;
        }
    }

    [Fact(DisplayName = "Should create the same positions through IForger as through the system")]
    public void Forger()
    {
        var system = Staquia.Alphabet(noise: Noise.Off);
        var forger = new CountingForger(system);
        var start = forger.Start().Unwrap();
        var next = forger.Next(start).Unwrap();
        Assert.Equal(["mmmmm!", "mmmmn!", "mmmmmn"], new[] { start, next, forger.Core(start, next).Unwrap() }.Select(p => p.ToString()));
        Assert.Equal(3, forger.Created);
        Assert.Equal(start, forger.Forge("mmmmm").Unwrap());
        Assert.Equal(next, forger.FromDigits(next.Digits).Unwrap());
    }

    [Fact(DisplayName = "Should spread and verify positions through ISpacer and IOverflowVerifier")]
    public void SpacerAndVerifier()
    {
        var system = Staquia.Alphabet(noise: Noise.Off);
        ISpacer spacer = system;
        IOverflowVerifier verifier = system;
        var start = system.Start().Unwrap();
        var spread = spacer.Spread(start, system.Next(start).Unwrap(), 3);
        Assert.NotNull(spread);
        Assert.Equal(3, spread.Count);
        Assert.Null(spacer.StackRoom(10));
        Assert.False(verifier.HasOverflow(start));
        Assert.False(verifier.IsThresholdReached(start));
    }

    [Fact(DisplayName = "Should turn the noise off and on through IConfigurableNoise, reusing the deterministic system")]
    public void ConfigurableNoise()
    {
        IConfigurableNoise<Staquia> noisy = Staquia.Alphabet();
        var deterministic = noisy.Deterministic();
        Assert.False(noisy.IsDeterministic);
        Assert.True(deterministic.IsDeterministic);
        Assert.Same(deterministic, noisy.Deterministic());
        Assert.False(deterministic.Noisy().IsDeterministic);
        Assert.Equal(noisy, deterministic);
    }

    [Fact(DisplayName = "Should edit, read and space a list through its interfaces")]
    public void List()
    {
        var list = New();
        IListEditor<int, Value> editor = list;
        IListReader<int, Value> reader = list;
        IListSpacer<int, Value> spacer = list;
        editor.AddLast(new Value(1)).Unwrap();
        editor.AddLast(new Value(2)).Unwrap();
        editor.AddFirst(new Value(0)).Unwrap();
        editor.MoveAfter(0, 2).Unwrap();
        Assert.Equal([1, 2, 0], reader.Select(item => item.Id));
        Assert.True(reader.Contains(2));
        Assert.Equal(0, reader.Last!.Id);
        spacer.Rebalance().Unwrap();
        Assert.Equal([1, 2, 0], reader.Select(item => item.Id));
        var positions = reader.Select(item => item.Position).ToList();
        Assert.Equal(positions.OrderBy(p => p), positions);
    }
}
