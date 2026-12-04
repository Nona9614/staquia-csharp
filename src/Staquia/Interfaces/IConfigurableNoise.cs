namespace Nona.Staquia;

/// <summary>Turns the random digits at the end of new positions off and on. A system is immutable, so both return a
/// system (itself when nothing changes). <see cref="Staquia" /> implements it.</summary>
/// <typeparam name="TSystem">The type of the system returned.</typeparam>
public interface IConfigurableNoise<out TSystem>
{
    /// <summary>Whether the system creates its positions without the random digits.</summary>
    bool IsDeterministic { get; }

    /// <summary>The same system creating its positions without the random digits.</summary>
    TSystem Deterministic();

    /// <summary>The same system with its noise turned back on, after <see cref="Deterministic" />.</summary>
    TSystem Noisy();
}
