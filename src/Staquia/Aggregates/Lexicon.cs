namespace Nona9614.Staquia;

/// <summary>The characters of a system and their digits, mounted on <see cref="Signature" /> as extensions.</summary>
internal static class Lexicon
{
    /// <summary>The replacement character, printed for a digit past the end of a set.</summary>
    private const char Replacement = '�';

    /// <summary>The number of digits, the zero included.</summary>
    internal static int Base(this Signature signature) =>
        signature.Characters?.Length ?? (signature.Last - signature.First + 2);

    /// <summary>The character of the middle digit, the one repeated by <c>Start</c>.</summary>
    internal static char Middle(this Signature signature) =>
        // The middle digit of 1..base - 1 for a set, the same digit the range formula gives
        signature.Characters is { } characters
            ? characters[characters.Length / 2]
            : (char)((signature.Last + signature.First) / 2);

    /// <summary>The digit of a character, <see langword="null" /> if it is not a digit of the system.</summary>
    internal static int? Code(this Signature signature, char character)
    {
        if (signature.Characters is { } characters)
        {
            var digit = characters.IndexOf(character);
            return digit < 0 ? null : digit;
        }

        if (character == signature.Zero)
        {
            return 0;
        }

        return character >= signature.First && character <= signature.Last ? character - signature.First + 1 : null;
    }

    /// <summary>The character of a digit; a digit past the end of a set gives the replacement character
    /// <c>U+FFFD</c>.</summary>
    internal static char Character(this Signature signature, int digit)
    {
        if (signature.Characters is { } characters)
        {
            return digit >= 0 && digit < characters.Length ? characters[digit] : Replacement;
        }

        return digit == 0 ? signature.Zero : (char)(signature.First + digit - 1);
    }

    /// <summary>The digits of a system in words, for the error messages.</summary>
    internal static string Describe(this Signature signature) =>
        signature.Characters is { } characters
            ? $"one of the characters \"{characters}\""
            : $"the zero '{signature.Zero}' or a character from '{signature.First}' to '{signature.Last}'";
}
