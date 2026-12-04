namespace Nona.Staquia.Tests.Support;

/// <summary>Numbers written with the alphabet: <c>!</c> is <c>0</c>, <c>a</c> is <c>1</c> and <c>z</c> is <c>26</c>
/// (a base 27 system). The C# version of the JavaScript <c>AlphabeticalDigits</c> mock and the Rust and Python test
/// support.</summary>
internal static class Alphabet
{
    internal const int Base = 27;

    /// <summary>The digits of these letters, in the same order.</summary>
    internal static int[] Codes(string letters) => [.. letters.Select(letter => letter == '!' ? 0 : letter - 96)];

    /// <summary>The number written with these letters, the most significant first.</summary>
    internal static IDigits Alpha(string letters) => Digits.FromDigits(Codes(letters));

    /// <summary>The letters of a number from its upper to its lower bound.</summary>
    internal static string Text(IDigits number)
    {
        var letters = new System.Text.StringBuilder();
        for (var i = number.Upper; i >= number.Lower; i--)
        {
            letters.Append(Letter(number[i]));
        }

        return letters.ToString();
    }

    /// <summary>The letter of a digit.</summary>
    internal static char Letter(int digit) => digit == 0 ? '!' : (char)(digit + 96);

    /// <summary>The number with these digits by index, its bounds are the lowest and the highest index.</summary>
    internal static IDigits FromMap(Dictionary<int, int> digits)
    {
        var number = new Digits();
        foreach (var pair in digits)
        {
            number[pair.Key] = pair.Value;
        }

        number.Lower = digits.Keys.Min();
        number.Upper = digits.Keys.Max();
        return number;
    }

    /// <summary>The digits of a number by index, from its lower to its upper bound.</summary>
    internal static Dictionary<int, int> ToMap(IDigits number)
    {
        var map = new Dictionary<int, int>();
        for (var i = number.Lower; i <= number.Upper; i++)
        {
            map[i] = number[i];
        }

        return map;
    }
}
