namespace Nona.Staquia;

/// <summary>Creates the new positions without noise: the same neighbors always give the same position. Given the
/// system it works for, like JavaScript's <c>DeterministicForger.useSystem</c>.</summary>
internal sealed class DeterministicForger(IComplexSystem system) : IForger
{
    public PositionResult Start() => Forger.Start(system);

    public PositionResult Next(Position reference) => Forger.Next(system, reference);

    public PositionResult Previous(Position reference) => Forger.Previous(system, reference);

    public PositionResult Core(Position before, Position after) => Forger.Core(system, before, after);

    public PositionResult Forge(string text) => Forger.Forge(system, text);

    public PositionResult FromDigits(IReadOnlyList<int> digits) => Forger.FromDigits(system, digits);
}

/// <summary>Creates the new positions with random digits at their end, so two clients writing into the same gap at the
/// same time get different positions. Reading positions (<see cref="Forge" />, <see cref="FromDigits" />) adds no
/// noise.</summary>
internal sealed class NoisyForger(IComplexSystem system) : IForger
{
    public PositionResult Start() => Jitter.Stacked(system, Forger.Start(system));

    public PositionResult Next(Position reference) => Jitter.Stacked(system, Forger.Next(system, reference));

    public PositionResult Previous(Position reference) => Jitter.Stacked(system, Forger.Previous(system, reference));

    public PositionResult Core(Position before, Position after) =>
        // Not even one random digit fits: the deterministic position, as a collision risk
        Jitter.Between(system, before, after) ?? Jitter.AsCollisionRisk(Forger.Core(system, before, after), 0);

    public PositionResult Forge(string text) => Forger.Forge(system, text);

    public PositionResult FromDigits(IReadOnlyList<int> digits) => Forger.FromDigits(system, digits);
}
