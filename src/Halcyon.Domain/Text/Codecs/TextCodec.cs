using System.Text;

namespace Halcyon.Domain.Text.Codecs;

/// <summary>Converts text to and from byte-level representations such as Base64, hexadecimal, binary and percent-encoding.</summary>
internal static class TextCodec
{
    private static readonly UTF8Encoding Strict = new(false, true);

    /// <summary>Encodes <paramref name="text" /> (as UTF-8) in the given format.</summary>
    /// <param name="text">The text to encode.</param>
    /// <param name="format">The target representation.</param>
    /// <returns>The encoded text.</returns>
    public static string Encode(string text, CodecFormat format)
    {
        var bytes = Strict.GetBytes(text);
        return format switch
        {
            CodecFormat.Base64 => Convert.ToBase64String(bytes),
            CodecFormat.Base64Url => Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_'),
            CodecFormat.Hex => Convert.ToHexStringLower(bytes),
            CodecFormat.Binary => string.Join(' ', bytes.Select(value => Convert.ToString(value, 2).PadLeft(8, '0'))),
            _ => Uri.EscapeDataString(text),
        };
    }

    /// <summary>Decodes <paramref name="encoded" /> from the given format back into text.</summary>
    /// <param name="encoded">The encoded text; whitespace is ignored for every format but URL.</param>
    /// <param name="format">The representation to read.</param>
    /// <returns>The decoded text.</returns>
    /// <exception cref="FormatException"><paramref name="encoded" /> is not valid in the format, or does not decode to valid UTF-8.</exception>
    public static string Decode(string encoded, CodecFormat format)
    {
        try
        {
            return format == CodecFormat.Url ? Uri.UnescapeDataString(encoded) : Strict.GetString(ToBytes(Compact(encoded), format));
        }
        catch (DecoderFallbackException)
        {
            throw new FormatException("The data is not valid UTF-8 text.");
        }
    }

    private static string Compact(string text) => string.Concat(text.Where(character => !char.IsWhiteSpace(character)));

    private static byte[] ToBytes(string compact, CodecFormat format) => format switch
    {
        CodecFormat.Base64 => Convert.FromBase64String(compact),
        CodecFormat.Base64Url => Convert.FromBase64String(Pad(compact.Replace('-', '+').Replace('_', '/'))),
        CodecFormat.Hex => Convert.FromHexString(compact),
        _ => FromBinary(compact),
    };

    private static string Pad(string base64) => base64.PadRight((base64.Length + 3) / 4 * 4, '=');

    private static byte[] FromBinary(string digits)
    {
        if (digits.Length % 8 != 0 || digits.Any(digit => digit is not ('0' or '1')))
        {
            throw new FormatException("Binary input must be groups of eight 0/1 digits.");
        }

        return Enumerable.Range(0, digits.Length / 8).Select(index => Convert.ToByte(digits.Substring(index * 8, 8), 2)).ToArray();
    }
}
