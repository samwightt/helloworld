namespace Halcyon.Domain.Analysis;

/// <summary>A Bloom filter: a fixed row of bits that remembers which words were added, answering "definitely not added" or "probably added" in constant space.</summary>
internal sealed class BloomFilter
{
    /// <summary>The most bits a filter may have.</summary>
    public const int MostBits = 100_000;

    /// <summary>The most hash functions a filter may use.</summary>
    public const int MostHashes = 32;

    private readonly bool[] _bits;
    private readonly int _hashes;

    /// <summary>Initializes a new instance of the <see cref="BloomFilter" /> class.</summary>
    /// <param name="bits">The number of bits, 1 to <see cref="MostBits" />.</param>
    /// <param name="hashes">How many bits each word sets, 1 to <see cref="MostHashes" />.</param>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public BloomFilter(int bits, int hashes)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(bits, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(bits, MostBits);
        ArgumentOutOfRangeException.ThrowIfLessThan(hashes, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(hashes, MostHashes);
        _bits = new bool[bits];
        _hashes = hashes;
    }

    /// <summary>Gets the number of bits.</summary>
    public int Size => _bits.Length;

    /// <summary>Gets how many bits are set.</summary>
    public int BitsSet => _bits.Count(bit => bit);

    /// <summary>Adds a word, setting the bits it hashes to.</summary>
    /// <param name="word">The word.</param>
    public void Add(string word)
    {
        foreach (var index in Positions(word))
        {
            _bits[index] = true;
        }
    }

    /// <summary>Asks whether a word might have been added.</summary>
    /// <param name="word">The word.</param>
    /// <returns><see langword="false" /> means it was certainly never added; <see langword="true" /> means it probably was.</returns>
    public bool MightContain(string word) => Positions(word).All(index => _bits[index]);

    /// <summary>Draws the bits as rows of <c>#</c> (set) and <c>.</c> (clear).</summary>
    /// <param name="width">How many bits per row, at least 1.</param>
    /// <returns>The rows.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="width" /> is below 1.</exception>
    public IReadOnlyList<string> Render(int width)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(width, 1);
        return [.. _bits.Chunk(width).Select(row => new string([.. row.Select(bit => bit ? '#' : '.')]))];
    }

    /// <summary>Estimates the chance that a word that was never added is wrongly reported as present, after a number of distinct words were added.</summary>
    /// <param name="bits">The number of bits.</param>
    /// <param name="hashes">The number of hash functions.</param>
    /// <param name="items">How many distinct words were added.</param>
    /// <returns>A probability from 0 to 1: <c>(1 − e^(−kn/m))^k</c>.</returns>
    public static double FalsePositiveRate(int bits, int hashes, int items) =>
        Math.Pow(1 - Math.Exp(-(double)hashes * items / bits), hashes);

    private int[] Positions(string word)
    {
        ArgumentNullException.ThrowIfNull(word);
        var first = Fnv(word, 2166136261);
        var second = Fnv(word, 0x9E3779B1) | 1;
        return [.. Enumerable.Range(0, _hashes).Select(round => (int)((first + ((ulong)round * second)) % (ulong)_bits.Length))];
    }

    private static ulong Fnv(string word, uint seed)
    {
        var hash = seed;
        foreach (var value in System.Text.Encoding.UTF8.GetBytes(word))
        {
            hash = (hash ^ value) * 16777619;
        }

        return hash;
    }
}
