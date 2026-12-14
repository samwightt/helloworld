namespace Halcyon.Domain.Ciphers;

/// <summary>A monoalphabetic substitution cipher: every letter is replaced by the letter at its place in a 26-letter key (the puzzle called a cryptogram). Letters come out in capitals; other characters pass through.</summary>
internal sealed class SubstitutionCipher : ITextCipher
{
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    private readonly string _key;

    /// <summary>Creates the cipher.</summary>
    /// <param name="key">A permutation of the 26 letters, any case: the first letter replaces A, the second B, and so on.</param>
    /// <exception cref="ArgumentException">The key is not a permutation of the alphabet.</exception>
    public SubstitutionCipher(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        _key = key.ToUpperInvariant();
        if (_key.Length != 26 || _key.Distinct().Count() != 26 || _key.Any(letter => letter is < 'A' or > 'Z'))
        {
            throw new ArgumentException("The key must use each of the 26 letters exactly once.", nameof(key));
        }
    }

    /// <summary>Makes a random key in which no letter stands for itself, as a good cryptogram needs.</summary>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The key, in capitals.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    public static string RandomKey(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        while (true)
        {
            var key = new string(Alphabet.OrderBy(_ => random.Next()).ToArray());
            if (Enumerable.Range(0, 26).All(index => key[index] != Alphabet[index]))
            {
                return key;
            }
        }
    }

    /// <inheritdoc />
    public string Encode(string text) => Map(text, Alphabet, _key);

    /// <inheritdoc />
    public string Decode(string text) => Map(text, _key, Alphabet);

    private static string Map(string text, string from, string to)
    {
        ArgumentNullException.ThrowIfNull(text);
        return string.Concat(text.Select(letter => char.ToUpperInvariant(letter) is >= 'A' and <= 'Z' ? to[from.IndexOf(char.ToUpperInvariant(letter))] : letter));
    }
}
