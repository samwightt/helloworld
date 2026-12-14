namespace Halcyon.Domain.Text.Codecs;

/// <summary>The representation <see cref="TextCodec" /> converts text to and from.</summary>
internal enum CodecFormat
{
    /// <summary>Standard Base64 of the UTF-8 bytes.</summary>
    Base64,

    /// <summary>URL-safe Base64 (<c>-</c> and <c>_</c>, no padding).</summary>
    Base64Url,

    /// <summary>Lower-case hexadecimal, two digits per UTF-8 byte.</summary>
    Hex,

    /// <summary>Eight binary digits per UTF-8 byte, bytes separated by spaces.</summary>
    Binary,

    /// <summary>Percent-encoding of everything but unreserved characters.</summary>
    Url,
}
