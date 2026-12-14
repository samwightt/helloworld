namespace Halcyon.Domain.Ciphers;

/// <summary>Mirrors the alphabet (A becomes Z, B becomes Y); applying it twice gives the original, so encoding and decoding are the same. Case is kept; other characters pass through.</summary>
internal sealed class AtbashCipher : ITextCipher
{
    /// <inheritdoc />
    public string Encode(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return string.Create(text.Length, text, static (span, source) =>
        {
            for (var index = 0; index < span.Length; index++)
            {
                var c = source[index];
                span[index] = c is >= 'a' and <= 'z' ? (char)('z' - (c - 'a')) : c is >= 'A' and <= 'Z' ? (char)('Z' - (c - 'A')) : c;
            }
        });
    }

    /// <inheritdoc />
    public string Decode(string text) => Encode(text);
}
