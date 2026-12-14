using System.Security.Cryptography;
using System.Text;

namespace Halcyon.Domain.Text.Hashing;

/// <summary>Computes digests of the UTF-8 bytes of text.</summary>
internal static class TextHasher
{
    /// <summary>Hashes <paramref name="text" />.</summary>
    /// <param name="text">The text; its UTF-8 bytes are hashed exactly as given, line breaks included.</param>
    /// <param name="kind">The digest to compute.</param>
    /// <param name="upper">Write the hex digits in capitals rather than lower case.</param>
    /// <returns>The digest as hexadecimal text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text" /> is <see langword="null" />.</exception>
    public static string Hash(string text, HashKind kind, bool upper = false)
    {
        ArgumentNullException.ThrowIfNull(text);
        var bytes = Encoding.UTF8.GetBytes(text);
        var digest = kind switch
        {
            HashKind.Sha512 => SHA512.HashData(bytes),
            HashKind.Sha1 => SHA1.HashData(bytes),
            HashKind.Md5 => MD5.HashData(bytes),
            _ => SHA256.HashData(bytes),
        };
        return upper ? Convert.ToHexString(digest) : Convert.ToHexStringLower(digest);
    }
}
