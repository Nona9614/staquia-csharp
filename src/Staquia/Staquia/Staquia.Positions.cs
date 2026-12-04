namespace Nona9614.Staquia;

public sealed partial class Staquia
{
    /// <summary>The first position of a list: the middle digit repeated in the whole <c>N</c>.</summary>
    public PositionResult Start() => _forger.Start(System);

    /// <summary>The position right after another: <c>N + 1</c>, so stacking never makes positions longer.</summary>
    public PositionResult Next(Position reference) => _forger.Next(System, Required(reference));

    /// <summary>The position right before another: <c>N - 1</c>.</summary>
    public PositionResult Previous(Position reference) => _forger.Previous(System, Required(reference));

    /// <summary>A position between two others, in either order.</summary>
    public PositionResult Core(Position before, Position after) => _forger.Core(System, Required(before), Required(after));

    /// <summary>The position of a string, checking that every character is a digit of the system. Check positions
    /// coming from outside (an API, a form, the database) with it; a short string is completed with zeroes.</summary>
    public PositionResult Forge(string text) => Forger.Forge(System, text ?? throw new ArgumentNullException(nameof(text)));

    /// <summary>The position of its digits (<see cref="Position.Digits" />), <c>N</c> followed by <c>Z</c>, the most
    /// significant first.</summary>
    public PositionResult FromDigits(IReadOnlyList<int> digits) =>
        Forger.FromDigits(System, digits ?? throw new ArgumentNullException(nameof(digits)));

    /// <summary><paramref name="count" /> positions spread evenly between two others, at most 2 digits longer than
    /// <c>N</c>; <see langword="null" /> if they don't fit. Deterministic.</summary>
    public IReadOnlyList<Position>? Spread(Position left, Position right, int count) =>
        Spacer.Spread(System, Required(left), Required(right), count);

    /// <summary>Whether <paramref name="count" /> positions fit stacked from <see cref="Start" />:
    /// <see langword="null" /> when they do, else the error at the edge of <c>N</c>.</summary>
    public SystemOverflowError? StackRoom(int count) => Spacer.StackRoom(System, count);

    /// <summary>The same system creating its positions without the random digits, for example to space a list again
    /// with the same positions every time. The system itself doesn't change.</summary>
    public Staquia Deterministic() => _forger == DeterministicForger.Instance ? this : new Staquia(System, DeterministicForger.Instance);

    /// <summary>The same system with its noise turned back on, after <see cref="Deterministic" /> (without noise it is
    /// the same system).</summary>
    public Staquia Noisy() =>
        System.Noise == Noise.Off || _forger == NoisyForger.Instance ? this : new Staquia(System, NoisyForger.Instance);

    /// <summary>Whether the position is longer than the maximum length of the system.</summary>
    public bool HasOverflow(Position position) => Verifier.HasOverflow(System, Required(position));

    /// <summary>Whether the position reached the threshold: valid, but the list should be spaced again soon.</summary>
    public bool IsThresholdReached(Position position) => Verifier.IsThresholdReached(System, Required(position));

    /// <summary>Whether the random digits can't fit whole after this position: its length is above <c>ln + lu</c>.
    /// Always <see langword="false" /> without noise.</summary>
    public bool IsCollisionRisk(Position position) => Jitter.IsCollisionRisk(System, Required(position));

    /// <summary>Whether the position was created by a system with the same digits and <c>ln</c>.</summary>
    public bool Owns(Position position) => Verifier.Owns(System, Required(position));

    private static Position Required(Position position) => position ?? throw new ArgumentNullException(nameof(position));
}
