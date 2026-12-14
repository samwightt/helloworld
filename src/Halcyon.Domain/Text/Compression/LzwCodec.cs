namespace Halcyon.Domain.Text.Compression;

/// <summary>One step of LZW compression: the longest known phrase that was emitted, and the longer phrase learned from it.</summary>
/// <param name="Phrase">The bytes of the phrase that was matched.</param>
/// <param name="Code">The dictionary code written for it.</param>
/// <param name="Learned">The new dictionary entry (its code and bytes), or <see langword="null" /> at the end of the input.</param>
internal sealed record LzwStep(byte[] Phrase, int Code, (int Code, byte[] Bytes)? Learned);

/// <summary>Lempel–Ziv–Welch compression: a dictionary of phrases grows as the text is read, and repeated phrases are replaced by one code.</summary>
internal static class LzwCodec
{
    /// <summary>The first code given to a learned phrase (0 to 255 stand for single bytes).</summary>
    public const int FirstLearnedCode = 256;

    /// <summary>The most bytes that may be compressed.</summary>
    public const int MostBytes = 100_000;

    /// <summary>Compresses bytes, recording every step.</summary>
    /// <param name="data">Up to <see cref="MostBytes" /> bytes.</param>
    /// <returns>The steps in order; their codes are the compressed form.</returns>
    /// <exception cref="ArgumentException">The input is too long.</exception>
    public static IReadOnlyList<LzwStep> Encode(IReadOnlyList<byte> data)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.Count > MostBytes)
        {
            throw new ArgumentException($"At most {MostBytes} bytes can be compressed.", nameof(data));
        }

        var dictionary = new Dictionary<string, int>();
        var steps = new List<LzwStep>();
        var next = FirstLearnedCode;
        var phrase = new List<byte>();
        foreach (var value in data)
        {
            phrase.Add(value);
            if (phrase.Count == 1 || dictionary.ContainsKey(Key(phrase)))
            {
                continue;
            }

            var known = phrase.Take(phrase.Count - 1).ToArray();
            steps.Add(new LzwStep(known, CodeOf(known, dictionary), (next, [.. phrase])));
            dictionary[Key(phrase)] = next++;
            phrase = [value];
        }

        if (phrase.Count > 0)
        {
            steps.Add(new LzwStep([.. phrase], CodeOf([.. phrase], dictionary), null));
        }

        return steps;
    }

    /// <summary>Decompresses codes.</summary>
    /// <param name="codes">Codes from compression.</param>
    /// <returns>The original bytes.</returns>
    /// <exception cref="FormatException">A code is not valid at the point where it appears.</exception>
    public static byte[] Decode(IReadOnlyList<int> codes)
    {
        ArgumentNullException.ThrowIfNull(codes);
        var table = new List<byte[]>(Enumerable.Range(0, FirstLearnedCode).Select(value => new[] { (byte)value }));
        var output = new List<byte>();
        byte[]? previous = null;
        foreach (var code in codes)
        {
            byte[] entry;
            if (code >= 0 && code < table.Count)
            {
                entry = table[code];
            }
            else if (code == table.Count && previous is not null)
            {
                entry = [.. previous, previous[0]];
            }
            else
            {
                throw new FormatException($"Code {code} is not valid here.");
            }

            output.AddRange(entry);
            if (previous is not null)
            {
                table.Add([.. previous, entry[0]]);
            }

            previous = entry;
        }

        return [.. output];
    }

    private static string Key(List<byte> phrase) => Convert.ToHexString([.. phrase]);

    private static int CodeOf(byte[] phrase, Dictionary<string, int> dictionary) =>
        phrase.Length == 1 ? phrase[0] : dictionary[Convert.ToHexString(phrase)];
}
