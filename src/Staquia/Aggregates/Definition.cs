namespace Nona9614.Staquia;

/// <summary>The checks of a system configuration, run once when a system is created: the same rules, order and
/// messages as JavaScript, Rust and Python.</summary>
internal static class Definition
{
    private const int SurrogateStart = 0xD800;
    private const int SurrogateEnd = 0xDFFF;

    /// <summary>The characters of a range: <c>zero &lt; first &lt;= last</c>, none a surrogate, and the range from
    /// <c>first</c> to <c>last</c> without the surrogates.</summary>
    internal static CreateError? VerifyRange(char zero, char first, char last)
    {
        foreach (var character in new[] { zero, first, last })
        {
            if (char.IsSurrogate(character))
            {
                return CreateError.Character(character);
            }
        }

        if (!(zero < first && first <= last))
        {
            return CreateError.Order(zero, first, last);
        }

        // Surrogates are not characters, they can't be digits
        return first <= SurrogateEnd && last >= SurrogateStart ? CreateError.Character(last) : null;
    }

    /// <summary>The characters of a set: the zero followed by every digit, sorted by their code without repeating any,
    /// all up to <c>U+FFFF</c>. Counted by code point, like JavaScript.</summary>
    /// <returns>The error, or the characters as a range (<paramref name="set" /> <see langword="null" />) when the
    /// digits are consecutive, so their positions are compatible with the range's.</returns>
    internal static CreateError? VerifySet(string characters, out char zero, out char first, out char last, out string? set)
    {
        (zero, first, last, set) = ('\0', '\0', '\0', null);
        var points = CodePoints(characters ?? string.Empty);
        if (points.Count < 2)
        {
            return CreateError.FewCharacters(points.Count);
        }

        for (var index = 1; index < points.Count; index++)
        {
            if (points[index] <= points[index - 1])
            {
                return CreateError.Unsorted(index);
            }
        }

        foreach (var point in points)
        {
            if (point > char.MaxValue || point is >= SurrogateStart and <= SurrogateEnd)
            {
                return CreateError.Character(point);
            }
        }

        var consecutive = true;
        for (var index = 2; index < points.Count && consecutive; index++)
        {
            consecutive = points[index] == points[index - 1] + 1;
        }

        (zero, first, last) = ((char)points[0], (char)points[1], (char)points[points.Count - 1]);
        set = consecutive ? null : characters;
        return null;
    }

    /// <summary>The lengths (<c>ln</c> and <c>lz</c> at least <c>1</c>, <c>ln + lz</c> at most
    /// <see cref="Constants.MaxLength" />) and the threshold factor (from <c>0</c> to <c>1</c>).</summary>
    internal static CreateError? VerifyLengths(int ln, int lz, double threshold)
    {
        if (ln < 1 || lz < 1 || ln + lz > Constants.MaxLength)
        {
            return CreateError.Length(ln, lz);
        }

        return threshold is >= 0 and <= 1 ? null : CreateError.Threshold(threshold);
    }

    /// <summary>The noise (after the lengths): a known level whose digits, taken from <c>lz</c>, leave 2 for the
    /// order.</summary>
    internal static CreateError? VerifyNoise(int lz, Noise noise)
    {
        if (noise is not (Noise.Off or Noise.Low or Noise.High))
        {
            return CreateError.UnknownNoise(noise);
        }

        var digits = noise.Digits();
        return digits > 0 && lz < digits + 2 ? CreateError.NoiseRoom(lz, noise) : null;
    }

    /// <summary>The length that reaches the threshold, <c>ceil((1 - threshold) * lmax)</c>.</summary>
    internal static int ThresholdLength(int ln, int lz, double threshold) => (int)Math.Ceiling((1 - threshold) * (ln + lz));

    /// <summary>The code points of a string: a surrogate pair is one point, a lone surrogate its own code.</summary>
    private static List<int> CodePoints(string text)
    {
        var points = new List<int>(text.Length);
        for (var i = 0; i < text.Length; i++)
        {
            if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
            {
                points.Add(char.ConvertToUtf32(text[i], text[i + 1]));
                i++;
            }
            else
            {
                points.Add(text[i]);
            }
        }

        return points;
    }
}
