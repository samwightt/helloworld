namespace Halcyon.Domain.Ciphers;

/// <summary>
/// Shifts each letter by the matching letter of a repeating key (Vigenère's cipher). The key advances only on letters, case is kept,
/// and other characters pass through unchanged.
/// </summary>
internal sealed class VigenereCipher : ITextCipher
{
    private readonly int[] _shifts;

    /// <summary>Creates the cipher.</summary>
    /// <param name="key">The key word: ASCII letters only, at least one.</param>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">The key is empty or has a character that is not an ASCII letter.</exception>
    public VigenereCipher(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        if (key.Length == 0 || key.Any(c => !char.IsAsciiLetter(c)))
        {
            throw new ArgumentException("The key must be one or more letters A to Z.", nameof(key));
        }

        _shifts = key.Select(c => char.ToLowerInvariant(c) - 'a').ToArray();
    }

    /// <inheritdoc />
    public string Encode(string text) => Apply(text, 1);

    /// <inheritdoc />
    public string Decode(string text) => Apply(text, -1);

    private string Apply(string text, int direction)
    {
        ArgumentNullException.ThrowIfNull(text);
        var result = new char[text.Length];
        var position = 0;
        for (var index = 0; index < text.Length; index++)
        {
            var c = text[index];
            if (!char.IsAsciiLetter(c))
            {
                result[index] = c;
                continue;
            }

            var origin = char.IsAsciiLetterLower(c) ? 'a' : 'A';
            var shift = _shifts[position++ % _shifts.Length] * direction;
            result[index] = (char)(origin + ((((c - origin) + shift) % 26) + 26) % 26);
        }

        return new string(result);
    }
}
