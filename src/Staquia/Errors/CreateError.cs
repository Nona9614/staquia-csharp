namespace Nona9614.Staquia;

/// <summary>Why a configuration was rejected, the <see cref="CreateError.Kind" /> of a <see cref="CreateError" />.</summary>
public enum CreateErrorKind
{
    /// <summary>The characters are not <c>zero &lt; first &lt;= last</c>.</summary>
    Order,

    /// <summary>A character above <c>U+FFFF</c> (a surrogate pair), a lone surrogate, or a range that includes the
    /// surrogates (<c>U+D800</c> to <c>U+DFFF</c>).</summary>
    Character,

    /// <summary><c>ln</c> or <c>lz</c> below <c>1</c>, or <c>ln + lz</c> above <c>32</c>.</summary>
    Length,

    /// <summary>The threshold factor is not a number from <c>0</c> to <c>1</c>.</summary>
    Threshold,

    /// <summary>A character set without the zero and at least one digit.</summary>
    FewCharacters,

    /// <summary>The characters of a set are not sorted by their code, or one repeats.</summary>
    Unsorted,

    /// <summary>The noise doesn't leave 2 digits of <c>lz</c> for the order.</summary>
    Noise,
}

/// <summary>
/// Why a configuration was rejected: the error of <c>Staquia.TryCreate</c>, and the
/// <see cref="CreateException.Error" /> of <c>Staquia.Create</c>. The checks are cheap and run once, when the system is
/// created, so every system that exists is valid. The same rules and messages as the JavaScript, Rust and Python
/// libraries.
/// </summary>
/// <param name="Kind">Which rule the configuration breaks.</param>
/// <param name="Message">What failed and how to fix it.</param>
public sealed record CreateError(CreateErrorKind Kind, string Message) : StaquiaError
{
    /// <inheritdoc />
    public override string Message { get; } = Message;

    internal static CreateError Order(char zero, char first, char last) =>
        new(CreateErrorKind.Order, $"The characters must be zero < first <= last (got '{zero}', '{first}', '{last}').");

    internal static CreateError Character(int codePoint) =>
        new(CreateErrorKind.Character, $"The character U+{codePoint:X4} can't be used: use characters up to U+FFFF and leave the surrogates (U+D800 to U+DFFF) out of the range.");

    internal static CreateError Length(int ln, int lz) =>
        new(CreateErrorKind.Length, $"The lengths must be ln >= 1, lz >= 1 and ln + lz <= {Constants.MaxLength} (got ln = {ln}, lz = {lz}).");

    internal static CreateError Threshold(double factor) =>
        new(CreateErrorKind.Threshold, $"The threshold factor must be from 0 to 1 (got {factor.ToString(System.Globalization.CultureInfo.InvariantCulture)}).");

    internal static CreateError FewCharacters(int count) =>
        new(CreateErrorKind.FewCharacters, $"A character set needs the zero and at least one digit (got {count} characters).");

    internal static CreateError Unsorted(int index) =>
        new(CreateErrorKind.Unsorted, $"The characters of a set must be sorted by their code without repeating any (the character at index {index} is not greater than the one before it).");

    internal static CreateError NoiseRoom(int lz, Noise noise) =>
        new(CreateErrorKind.Noise, $"The noise '{noise.Name()}' takes {noise.Digits()} digits of lz, which must leave at least 2 for the order: lz >= {noise.Digits() + 2} (got lz = {lz}).");

    internal static CreateError UnknownNoise(Noise noise) =>
        new(CreateErrorKind.Noise, $"The noise must be 'off', 'low' or 'high' (got {(int)noise}).");
}

/// <summary>
/// Thrown by <c>Staquia.Create</c> and <c>Staquia.FromCharacters</c> when the configuration is not valid, like any
/// invalid argument in .NET (it is an <see cref="ArgumentException" />). Use <c>Staquia.TryCreate</c> for a
/// configuration that comes from your settings or your users. The presets without arguments never throw it.
/// </summary>
public sealed class CreateException : ArgumentException
{
    /// <summary>Creates the exception for a rejected configuration.</summary>
    public CreateException(CreateError error)
        : base(error?.Message) => Error = error;

    /// <summary>Creates the exception without an error.</summary>
    public CreateException()
    {
    }

    /// <summary>Creates the exception with a message.</summary>
    public CreateException(string message)
        : base(message)
    {
    }

    /// <summary>Creates the exception with a message and its cause.</summary>
    public CreateException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Which rule the configuration breaks, with its message.</summary>
    public CreateError? Error { get; }
}
