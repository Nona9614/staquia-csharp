namespace Nona.Staquia;

/// <summary>
/// A number system: the digits of its positions and their lengths. It creates and checks positions.
/// </summary>
/// <remarks>
/// <para>Pick a preset (<see cref="Default" />, <see cref="Alphabet" />, <see cref="Ascii" />, <see cref="UrlSafe" />,
/// <see cref="Base36" />) or define your own digits with <see cref="Create" /> or <see cref="FromCharacters" />. An
/// invalid configuration throws a <see cref="CreateException" />; <see cref="TryCreate(char, char, char, int, int,
/// double, Noise, out Staquia, out CreateError)" /> returns it instead, for a configuration from settings or users.</para>
/// <para>Every method that creates a position returns a <see cref="Result{T, TError}" />, with the position or the
/// reason it could not be created. A system is immutable and safe to share between threads.</para>
/// </remarks>
/// <example><code>
/// var system = Staquia.Alphabet(noise: Noise.Off);
/// if (system.Start().TryGetValue(out var start, out var error))
///     Console.WriteLine(start); // "mmmmm!"
/// else
///     Console.WriteLine(error.Message);
/// </code></example>
public sealed partial class Staquia : IForger, ISpacer, IOverflowVerifier, IConfigurableNoise<Staquia>, IEquatable<Staquia>
{
    /// <summary>The longest position of every system, <c>ln + lz</c>: the same limit in every language, so the same
    /// columns fit every library.</summary>
    public const int LengthLimit = Constants.MaxLength;

    private const int PresetLn = 5;
    private const int PresetLz = 20;
    private const double PresetThreshold = 0.15;

    /// <summary>The zero <c>!</c> and the printable ASCII from <c>#</c> to <c>~</c> without <c>"</c>, <c>'</c>,
    /// <c>\</c> and the backtick.</summary>
    private const string AsciiCharacters = "!#$%&()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[]^_abcdefghijklmnopqrstuvwxyz{|}~";

    /// <summary>The base64url characters, sorted by their code.</summary>
    private const string UrlSafeCharacters = "-0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ_abcdefghijklmnopqrstuvwxyz";

    /// <summary>Digits and lowercase letters, for case-insensitive collations.</summary>
    private const string Base36Characters = "0123456789abcdefghijklmnopqrstuvwxyz";

    private readonly IForger _forger;

    /// <summary>The deterministic twin of a noisy system, created once (the lists space with it).</summary>
    private Staquia? _deterministic;

    private Staquia(IComplexSystem system, bool deterministic)
    {
        System = system;
        IsDeterministic = deterministic;
        _forger = deterministic ? new DeterministicForger(system) : new NoisyForger(system);
    }

    /// <summary>The number system, with the internals of the library.</summary>
    internal IComplexSystem System { get; }

    /// <summary>
    /// A system whose digits are the <paramref name="zero" /> and every character from <paramref name="first" /> to
    /// <paramref name="last" /> (by their code), so its base is <c>last - first + 2</c>.
    /// </summary>
    /// <param name="zero">The character of the zero digit.</param>
    /// <param name="first">The character of the digit <c>1</c>.</param>
    /// <param name="last">The character of the last digit, <c>base - 1</c>.</param>
    /// <param name="ln">The fixed length of <c>N</c>, used to stack items without making positions longer.</param>
    /// <param name="lz">The max length of <c>Z</c>, used when items are moved between two others.</param>
    /// <param name="threshold">A factor from 0 to 1: the threshold is reached at the length
    /// <c>ceil((1 - threshold) * (ln + lz))</c>.</param>
    /// <param name="noise">The random digits at the end of every new position; none unless it is passed.</param>
    /// <exception cref="CreateException">The configuration breaks a rule: <c>zero &lt; first &lt;= last</c> without
    /// surrogates, <c>ln</c> and <c>lz</c> at least 1 with <c>ln + lz</c> at most 32, a threshold from 0 to 1, and a
    /// noise that leaves 2 digits of <c>lz</c>.</exception>
    /// <example><code>var system = Staquia.Create('!', 'a', 'z', 5, 20, 0.15); // the alphabet, base 27</code></example>
    public static Staquia Create(char zero, char first, char last, int ln, int lz, double threshold, Noise noise = Noise.Off) =>
        TryCreate(zero, first, last, ln, lz, threshold, noise, out var system, out var error) ? system : throw new CreateException(error);

    /// <summary>Like <see cref="Create" />, without throwing: the system, or the <see cref="CreateError" /> of a
    /// configuration that breaks a rule. For a configuration from your settings or your users.</summary>
    public static bool TryCreate(
        char zero,
        char first,
        char last,
        int ln,
        int lz,
        double threshold,
        Noise noise,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out Staquia? system,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(false)] out CreateError? error)
    {
        error = Definition.VerifyRange(zero, first, last);
        return Build(error is null ? new Signature(zero, first, last, ln) : null, lz, threshold, noise, out system, ref error);
    }

    /// <summary>Like <see cref="Create" /> without noise, without throwing.</summary>
    public static bool TryCreate(
        char zero,
        char first,
        char last,
        int ln,
        int lz,
        double threshold,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out Staquia? system,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(false)] out CreateError? error) =>
        TryCreate(zero, first, last, ln, lz, threshold, Noise.Off, out system, out error);

    /// <summary>
    /// A system whose digits are these characters: the zero followed by every digit, sorted by their code without
    /// repeating any, all up to <c>U+FFFF</c>. Use it when the digits are not a range; a set whose digits are
    /// consecutive is the same system as <see cref="Create" /> with that range, and their positions are compatible.
    /// </summary>
    /// <exception cref="CreateException">The characters or the lengths break a rule.</exception>
    /// <example><code>var system = Staquia.FromCharacters("0bcdfghjklmnpqrstvwxyz", 5, 20, 0.15); // no vowels</code></example>
    public static Staquia FromCharacters(string characters, int ln, int lz, double threshold, Noise noise = Noise.Off) =>
        TryFromCharacters(characters, ln, lz, threshold, noise, out var system, out var error) ? system : throw new CreateException(error);

    /// <summary>Like <see cref="FromCharacters" />, without throwing.</summary>
    public static bool TryFromCharacters(
        string characters,
        int ln,
        int lz,
        double threshold,
        Noise noise,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out Staquia? system,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(false)] out CreateError? error)
    {
        error = Definition.VerifySet(characters, out var zero, out var first, out var last, out var set);
        return Build(error is null ? new Signature(zero, first, last, ln, set) : null, lz, threshold, noise, out system, ref error);
    }

    /// <summary>The zero <c>!</c> and the characters from <c>°</c> (U+00B0) to <c>ұ</c> (U+04B1): base 1027, the
    /// shortest positions in characters. Like every preset: <c>ln = 5</c>, <c>lz = 20</c>, a threshold of 0.15 and low
    /// noise, each one can be changed (an invalid change throws a <see cref="CreateException" />).</summary>
    public static Staquia Default(int ln = PresetLn, int lz = PresetLz, double threshold = PresetThreshold, Noise noise = Noise.Low) =>
        Create('!', '°', 'ұ', ln, lz, threshold, noise);

    /// <summary>The zero <c>!</c> and the letters from <c>a</c> to <c>z</c>: base 27, readable, the system of the
    /// documentation.</summary>
    public static Staquia Alphabet(int ln = PresetLn, int lz = PresetLz, double threshold = PresetThreshold, Noise noise = Noise.Low) =>
        Create('!', 'a', 'z', ln, lz, threshold, noise);

    /// <summary>The zero <c>!</c> and the printable ASCII from <c>#</c> to <c>~</c> without <c>"</c>, <c>'</c>,
    /// <c>\</c> and the backtick: base 90, nothing to escape in JSON, SQL, C# strings or logs.</summary>
    public static Staquia Ascii(int ln = PresetLn, int lz = PresetLz, double threshold = PresetThreshold, Noise noise = Noise.Low) =>
        FromCharacters(AsciiCharacters, ln, lz, threshold, noise);

    /// <summary>The zero <c>-</c> and the other base64url characters, sorted by their code: base 64, safe in URLs,
    /// file names and HTML ids.</summary>
    public static Staquia UrlSafe(int ln = PresetLn, int lz = PresetLz, double threshold = PresetThreshold, Noise noise = Noise.Low) =>
        FromCharacters(UrlSafeCharacters, ln, lz, threshold, noise);

    /// <summary>The zero <c>0</c>, the digits <c>1</c> to <c>9</c> and the letters <c>a</c> to <c>z</c>: base 36, for
    /// case-insensitive collations or alphanumeric keys.</summary>
    public static Staquia Base36(int ln = PresetLn, int lz = PresetLz, double threshold = PresetThreshold, Noise noise = Noise.Low) =>
        FromCharacters(Base36Characters, ln, lz, threshold, noise);

    /// <summary>
    /// Seeds the noise of the current thread: the same seed gives the same random digits, and the same positions as
    /// JavaScript's <c>noiseSeed</c>, Rust's and Python's <c>noise_seed</c>, for tests. Without a seed it takes a new
    /// one from the operating system.
    /// </summary>
    /// <remarks>Never give every client the same seed (a constant or the clock), or they all draw the same digits and
    /// collide again.</remarks>
    public static void NoiseSeed(ulong? seed = null) => NoiseRandom.Seed(seed);

    private static bool Build(Signature? signature, int lz, double threshold, Noise noise, out Staquia? system, ref CreateError? error)
    {
        system = null;
        if (signature is null)
        {
            return false;
        }

        var numberSystem = NumberSystem.TryCreate(signature, lz, threshold, noise, out error);
        if (numberSystem is null)
        {
            return false;
        }

        system = new Staquia(numberSystem, noise == Noise.Off);
        return true;
    }
}
