namespace Halcyon.Domain.Ciphers;

/// <summary>Breaks shift (Caesar) and Vigenère ciphers on English text by letter-frequency analysis, with no key given.</summary>
internal static class CipherBreaker
{
    /// <summary>The longest Vigenère key that will be tried.</summary>
    public const int MaximumKeyLength = 20;

    /// <summary>How much worse than the best fit a shorter key may be and still be preferred (longer keys fit slightly better just by having more freedom).</summary>
    private const double TolerableMisfit = 1.35;

    private static readonly double[] EnglishFrequencies =
    [
        0.08167, 0.01492, 0.02782, 0.04253, 0.12702, 0.02228, 0.02015, 0.06094, 0.06966, 0.00153, 0.00772, 0.04025, 0.02406,
        0.06749, 0.07507, 0.01929, 0.00095, 0.05987, 0.06327, 0.09056, 0.02758, 0.00978, 0.02360, 0.00150, 0.01974, 0.00074,
    ];

    /// <summary>Ranks the 26 possible shifts by how English the decoded text looks.</summary>
    /// <param name="text">The ciphertext; only the letters A-Z are examined.</param>
    /// <returns>Every shift, the most English-looking first, each with its chi-squared distance from English letter frequencies (lower is better). Decoding with <see cref="ShiftCipher" /> and that shift recovers the text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    public static IReadOnlyList<(int Shift, double Score)> RankShifts(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return RankShifts(Letters(text));
    }

    /// <summary>Finds the most likely Vigenère key.</summary>
    /// <param name="text">The ciphertext; only the letters A-Z are used to find the key.</param>
    /// <param name="maxKeyLength">The longest key to consider, 1 to <see cref="MaximumKeyLength" />.</param>
    /// <returns>The key in upper case. For each length the best shift of every column is found and the decoded letters are compared with English; the shortest length that fits nearly as well as the best one wins, since longer keys fit a little better merely by having more freedom.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxKeyLength" /> is out of range.</exception>
    /// <exception cref="InvalidOperationException">The text has no letters.</exception>
    public static string FindVigenereKey(string text, int maxKeyLength)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxKeyLength, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maxKeyLength, MaximumKeyLength);
        var letters = Letters(text);
        if (letters.Length == 0)
        {
            throw new InvalidOperationException("There are no letters to analyse.");
        }

        var candidates = Enumerable.Range(1, maxKeyLength).Select(length => KeyOfLength(letters, length)).ToArray();
        var best = candidates.Min(candidate => candidate.Fit);
        return candidates.First(candidate => candidate.Fit <= best * TolerableMisfit).Key;
    }

    private static (string Key, double Fit) KeyOfLength(int[] letters, int length)
    {
        var columns = Enumerable.Range(0, length).Select(column => RankShifts(Column(letters, length, column))[0]).ToArray();
        return (new string(columns.Select(column => (char)('A' + column.Shift)).ToArray()), columns.Sum(column => column.Score) / letters.Length);
    }

    private static IReadOnlyList<(int Shift, double Score)> RankShifts(int[] letters)
    {
        var counts = new int[26];
        foreach (var letter in letters)
        {
            counts[letter]++;
        }

        return Enumerable.Range(0, 26)
            .Select(shift => (shift, score: letters.Length == 0 ? 0.0 : Enumerable.Range(0, 26).Sum(plain =>
            {
                var expected = EnglishFrequencies[plain] * letters.Length;
                var observed = counts[(plain + shift) % 26];
                return (observed - expected) * (observed - expected) / expected;
            })))
            .OrderBy(entry => entry.score)
            .ThenBy(entry => entry.shift)
            .ToArray();
    }

    private static int[] Column(int[] letters, int length, int column) => letters.Where((_, index) => index % length == column).ToArray();

    private static int[] Letters(string text) => text.Where(c => c is >= 'a' and <= 'z' or >= 'A' and <= 'Z').Select(c => char.ToLowerInvariant(c) - 'a').ToArray();
}
