using System.Security.Cryptography;

namespace Nona9614.Staquia;

/// <summary>
/// The random source of the noise: SplitMix64, the same generator as JavaScript, Rust and Python. Every thread has its
/// own state, seeded from the operating system the first time it draws a digit, so you never need to seed it; the same
/// seed gives the same positions in every language.
/// </summary>
internal static class NoiseRandom
{
    private const ulong Gamma = 0x9E3779B97F4A7C15;
    private const ulong Mix1 = 0xBF58476D1CE4E5B9;
    private const ulong Mix2 = 0x94D049BB133111EB;
    private const double TwoTo53 = 9007199254740992.0;

    [ThreadStatic]
    private static ulong t_state;

    [ThreadStatic]
    private static bool t_seeded;

    /// <summary>Seeds the noise of the current thread; without a seed it takes a new one from the operating
    /// system.</summary>
    internal static void Seed(ulong? seed)
    {
        t_state = seed ?? OsSeed();
        t_seeded = true;
    }

    /// <summary>The next number of the current thread, from 0 (included) to 1 (excluded).</summary>
    internal static double Next()
    {
        if (!t_seeded)
        {
            Seed(null);
        }

        unchecked
        {
            t_state += Gamma;
            var z = t_state;
            z = (z ^ (z >> 30)) * Mix1;
            z = (z ^ (z >> 27)) * Mix2;
            z ^= z >> 31;
            return (z >> 11) / TwoTo53;
        }
    }

    private static ulong OsSeed()
    {
        var bytes = new byte[8];
#if NETSTANDARD2_0
        using (var generator = RandomNumberGenerator.Create())
        {
            generator.GetBytes(bytes);
        }
#else
        RandomNumberGenerator.Fill(bytes);
#endif
        return BitConverter.ToUInt64(bytes, 0);
    }
}
