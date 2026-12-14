namespace Halcyon.Domain.Text.Hashing;

/// <summary>The digest <see cref="TextHasher" /> computes.</summary>
internal enum HashKind
{
    /// <summary>SHA-256 (64 hex digits): the sensible default.</summary>
    Sha256,

    /// <summary>SHA-512 (128 hex digits).</summary>
    Sha512,

    /// <summary>SHA-1 (40 hex digits); no longer collision-resistant, kept for compatibility.</summary>
    Sha1,

    /// <summary>MD5 (32 hex digits); broken for security, useful only as a checksum.</summary>
    Md5,
}
