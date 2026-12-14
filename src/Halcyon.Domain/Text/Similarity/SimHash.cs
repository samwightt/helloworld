using System.Numerics;
using System.Text;

namespace Halcyon.Domain.Text.Similarity;

/// <summary>SimHash: a 64-bit fingerprint of a text chosen so that similar texts get fingerprints that differ in few bits. Comparing two fingerprints (their Hamming distance) therefore finds near-duplicate documents without comparing the documents.</summary>
internal static class SimHash
{
    /// <summary>The bits in a fingerprint.</summary>
    public const int Bits = 64;

    /// <summary>The longest shingle (run of words hashed together).</summary>
    public const int MostShingle = 6;

    /// <summary>Fingerprints a text.</summary>
    /// <param name="text">The text; case and punctuation are ignored.</param>
    /// <param name="shingle">How many consecutive words make one feature, from 1 to <see cref="MostShingle" />; longer shingles make the fingerprint more sensitive to word order.</param>
    /// <returns>The fingerprint, or 0 for a text with no words.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="shingle" /> is out of range.</exception>
    public static ulong Of(string text, int shingle = 2)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfLessThan(shingle, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(shingle, MostShingle);
        var words = Words(text);
        var width = Math.Min(shingle, Math.Max(words.Count, 1));
        var votes = new int[Bits];
        for (var i = 0; i + width <= words.Count; i++)
        {
            var hash = Fnv(string.Join(' ', words.Skip(i).Take(width)));
            for (var bit = 0; bit < Bits; bit++)
            {
                votes[bit] += ((hash >> bit) & 1) == 1 ? 1 : -1;
            }
        }

        var fingerprint = 0UL;
        for (var bit = 0; bit < Bits; bit++)
        {
            if (votes[bit] > 0)
            {
                fingerprint |= 1UL << bit;
            }
        }

        return fingerprint;
    }

    /// <summary>Counts the bits in which two fingerprints differ.</summary>
    /// <param name="a">The first fingerprint.</param>
    /// <param name="b">The second fingerprint.</param>
    /// <returns>The Hamming distance, from 0 to <see cref="Bits" />.</returns>
    public static int Distance(ulong a, ulong b) => BitOperations.PopCount(a ^ b);

    /// <summary>Turns a distance into a similarity.</summary>
    /// <param name="distance">The Hamming distance.</param>
    /// <returns>The share of matching bits, from 0 to 1.</returns>
    public static double Similarity(int distance) => 1 - ((double)distance / Bits);

    private static List<string> Words(string text)
    {
        var words = new List<string>();
        var current = new StringBuilder();
        foreach (var c in text)
        {
            if (char.IsLetterOrDigit(c))
            {
                current.Append(char.ToLowerInvariant(c));
            }
            else if (current.Length > 0)
            {
                words.Add(current.ToString());
                current.Clear();
            }
        }

        if (current.Length > 0)
        {
            words.Add(current.ToString());
        }

        return words;
    }

    private static ulong Fnv(string text)
    {
        var hash = 14695981039346656037UL;
        foreach (var b in Encoding.UTF8.GetBytes(text))
        {
            hash = (hash ^ b) * 1099511628211UL;
        }

        // FNV-1a mixes the high bits poorly for short inputs; a final avalanche step evens the bits out.
        hash ^= hash >> 33;
        hash *= 0xff51afd7ed558ccdUL;
        hash ^= hash >> 33;
        hash *= 0xc4ceb9fe1a85ec53UL;
        hash ^= hash >> 33;
        return hash;
    }
}
