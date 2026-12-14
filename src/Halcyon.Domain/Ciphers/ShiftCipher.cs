namespace Halcyon.Domain.Ciphers;

/// <summary>
/// Rotates letters through the alphabet by a fixed shift (Caesar's cipher; a shift of 13 is ROT13). Case is kept and anything that is
/// not an ASCII letter passes through unchanged.
/// </summary>
internal sealed class ShiftCipher : ITextCipher
{
    private readonly int _shift;

    /// <summary>Creates the cipher.</summary>
    /// <param name="shift">How many places to move each letter forward; any whole number (it wraps around the 26 letters).</param>
    public ShiftCipher(int shift) => _shift = ((shift % 26) + 26) % 26;

    /// <inheritdoc />
    public string Encode(string text) => Rotate(text, _shift);

    /// <inheritdoc />
    public string Decode(string text) => Rotate(text, 26 - _shift);

    /// <summary>Rotates every ASCII letter by an amount.</summary>
    /// <param name="text">The text.</param>
    /// <param name="by">Places forward, 0 to 26.</param>
    /// <returns>The rotated text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    internal static string Rotate(string text, int by)
    {
        ArgumentNullException.ThrowIfNull(text);
        return string.Create(text.Length, (text, by), static (span, state) =>
        {
            for (var index = 0; index < span.Length; index++)
            {
                var c = state.text[index];
                var origin = c is >= 'a' and <= 'z' ? 'a' : c is >= 'A' and <= 'Z' ? 'A' : '\0';
                span[index] = origin == '\0' ? c : (char)(origin + ((c - origin + state.by) % 26));
            }
        });
    }
}
