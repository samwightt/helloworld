namespace Halcyon.Domain.Text.Compression;

/// <summary>The Hamming(7,4) error-correcting code: four data bits gain three parity bits so that any single flipped bit in the seven can be found and repaired.</summary>
internal static class HammingCode
{
    /// <summary>Encodes bytes, two seven-bit words per byte (high nibble first).</summary>
    /// <param name="data">Any bytes.</param>
    /// <returns>Each word as seven characters <c>0</c> or <c>1</c>, in the order parity1 parity2 data1 parity3 data2 data3 data4.</returns>
    public static IReadOnlyList<string> Encode(IReadOnlyList<byte> data)
    {
        ArgumentNullException.ThrowIfNull(data);
        return [.. data.SelectMany(value => new[] { Word(value >> 4), Word(value & 0xF) })];
    }

    /// <summary>Decodes words, repairing a single wrong bit in each.</summary>
    /// <param name="words">Words of seven <c>0</c>/<c>1</c> characters, an even number of them.</param>
    /// <returns>The recovered bytes and how many words needed a repair.</returns>
    /// <exception cref="FormatException">A word is not seven bits, or the number of words is odd.</exception>
    public static (byte[] Data, int Repaired) Decode(IReadOnlyList<string> words)
    {
        ArgumentNullException.ThrowIfNull(words);
        if (words.Count % 2 != 0)
        {
            throw new FormatException("The number of 7-bit words must be even (two per byte).");
        }

        var repaired = 0;
        var nibbles = new List<int>(words.Count);
        foreach (var word in words)
        {
            if (word.Length != 7 || word.Any(bit => bit is not ('0' or '1')))
            {
                throw new FormatException($"'{word}' is not a word of seven 0/1 bits.");
            }

            var bits = word.Select(bit => bit - '0').ToArray();
            var syndrome = Syndrome(bits);
            if (syndrome != 0)
            {
                bits[syndrome - 1] ^= 1;
                repaired++;
            }

            nibbles.Add((bits[2] << 3) | (bits[4] << 2) | (bits[5] << 1) | bits[6]);
        }

        return ([.. Enumerable.Range(0, nibbles.Count / 2).Select(index => (byte)((nibbles[2 * index] << 4) | nibbles[(2 * index) + 1]))], repaired);
    }

    /// <summary>Flips one bit in each of a number of different, randomly chosen words, the damage Hamming(7,4) can always repair.</summary>
    /// <param name="words">Valid words.</param>
    /// <param name="damaged">How many different words to damage, 0 up to the number of words.</param>
    /// <param name="random">The source of choices.</param>
    /// <returns>The words with the damage applied.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="damaged" /> is out of range.</exception>
    public static IReadOnlyList<string> Damage(IReadOnlyList<string> words, int damaged, Random random)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(damaged);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(damaged, words.Count);
        var result = words.ToList();
        foreach (var index in Enumerable.Range(0, words.Count).OrderBy(_ => random.Next()).Take(damaged))
        {
            var position = random.Next(7);
            var chars = result[index].ToCharArray();
            chars[position] = chars[position] == '0' ? '1' : '0';
            result[index] = new string(chars);
        }

        return result;
    }

    private static string Word(int nibble)
    {
        int d1 = (nibble >> 3) & 1, d2 = (nibble >> 2) & 1, d3 = (nibble >> 1) & 1, d4 = nibble & 1;
        int[] bits = [d1 ^ d2 ^ d4, d1 ^ d3 ^ d4, d1, d2 ^ d3 ^ d4, d2, d3, d4];
        return string.Concat(bits);
    }

    private static int Syndrome(int[] bits) =>
        (bits[0] ^ bits[2] ^ bits[4] ^ bits[6])
        | ((bits[1] ^ bits[2] ^ bits[5] ^ bits[6]) << 1)
        | ((bits[3] ^ bits[4] ^ bits[5] ^ bits[6]) << 2);
}
