namespace Nona9614.Staquia;

/// <summary>The order of two positions, used by the comparison operators and the hash of <see cref="Position" />.</summary>
internal static class Ordinal
{
    /// <summary>Compares two positions as numbers: <c>-1</c>, <c>0</c> or <c>1</c>.</summary>
    /// <remarks><c>N</c> is aligned by its least significant digit and <c>Z</c> by its most significant one, missing
    /// digits are zeroes. Positions of the same system compare exactly as their strings.</remarks>
    internal static int Compare(Position left, Position right)
    {
        var (leftN, leftZ) = (left.N, left.Z);
        var (rightN, rightZ) = (right.N, right.Z);
        var width = Math.Max(leftN.Count, rightN.Count);
        for (var i = 0; i < width; i++)
        {
            var l = At(leftN, i - (width - leftN.Count));
            var r = At(rightN, i - (width - rightN.Count));
            if (l != r)
            {
                return l < r ? -1 : 1;
            }
        }

        width = Math.Max(leftZ.Count, rightZ.Count);
        for (var i = 0; i < width; i++)
        {
            var l = At(leftZ, i);
            var r = At(rightZ, i);
            if (l != r)
            {
                return l < r ? -1 : 1;
            }
        }

        return 0;
    }

    /// <summary>A hash of <c>N</c> without its leading zeroes and <c>Z</c> without its trailing ones, so equal
    /// positions have the same hash.</summary>
    internal static int Hash(Position position)
    {
        var (n, z) = (position.N, position.Z);
        var start = 0;
        while (start < n.Count && n[start] == 0)
        {
            start++;
        }

        var end = z.Count;
        while (end > 0 && z[end - 1] == 0)
        {
            end--;
        }

        unchecked
        {
            var hash = 17;
            for (var i = start; i < n.Count; i++)
            {
                hash = (hash * 31) + n[i];
            }

            hash = (hash * 31) - 1;
            for (var i = 0; i < end; i++)
            {
                hash = (hash * 31) + z[i];
            }

            return hash;
        }
    }

    private static int At(IReadOnlyList<int> digits, int index) => index >= 0 && index < digits.Count ? digits[index] : 0;
}
