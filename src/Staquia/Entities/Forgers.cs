namespace Nona9614.Staquia;

/// <summary>How a system creates its new positions: with or without noise. The only interface of the library,
/// like the Rust <c>Forger</c> trait.</summary>
internal interface IForger
{
    PositionResult Start(NumberSystem system);

    PositionResult Next(NumberSystem system, Position reference);

    PositionResult Previous(NumberSystem system, Position reference);

    PositionResult Core(NumberSystem system, Position before, Position after);
}

/// <summary>Creates the new positions without noise: the same neighbors always give the same position. It has no
/// state, so there is only one.</summary>
internal sealed class DeterministicForger : IForger
{
    internal static readonly DeterministicForger Instance = new();

    private DeterministicForger()
    {
    }

    public PositionResult Start(NumberSystem system) => Forger.Start(system);

    public PositionResult Next(NumberSystem system, Position reference) => Forger.Next(system, reference);

    public PositionResult Previous(NumberSystem system, Position reference) => Forger.Previous(system, reference);

    public PositionResult Core(NumberSystem system, Position before, Position after) => Forger.Core(system, before, after);
}

/// <summary>Creates the new positions with random digits at their end, so two clients writing into the same gap at the
/// same time get different positions. It has no state, so there is only one.</summary>
internal sealed class NoisyForger : IForger
{
    internal static readonly NoisyForger Instance = new();

    private NoisyForger()
    {
    }

    public PositionResult Start(NumberSystem system) => Jitter.Stacked(system, Forger.Start(system));

    public PositionResult Next(NumberSystem system, Position reference) => Jitter.Stacked(system, Forger.Next(system, reference));

    public PositionResult Previous(NumberSystem system, Position reference) => Jitter.Stacked(system, Forger.Previous(system, reference));

    public PositionResult Core(NumberSystem system, Position before, Position after) =>
        // Not even one random digit fits: the deterministic position, as a collision risk
        Jitter.Between(system, before, after) ?? Jitter.AsCollisionRisk(Forger.Core(system, before, after), 0);
}
