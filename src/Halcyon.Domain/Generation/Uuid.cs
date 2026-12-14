using System.Text;

namespace Halcyon.Domain.Generation;

/// <summary>
/// Generates UUIDs (RFC 9562): version 4, which is random, and version 7, which starts with a millisecond timestamp so that values sort in
/// the order they were made. All randomness comes from the supplied <see cref="Random" />, so a seed reproduces the same values.
/// </summary>
internal static class Uuid
{
    /// <summary>
    /// Makes a version 4 (random) UUID.
    /// </summary>
    /// <param name="random">The source of randomness.</param>
    /// <returns>The 16 bytes, with the version and variant bits set.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    public static byte[] Version4(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        var bytes = new byte[16];
        random.NextBytes(bytes);
        return Stamp(bytes, 4);
    }

    /// <summary>
    /// Makes a version 7 (time-ordered) UUID.
    /// </summary>
    /// <param name="moment">When it is made; its Unix time in milliseconds fills the first 48 bits.</param>
    /// <param name="random">The source of the remaining random bits.</param>
    /// <returns>The 16 bytes, with the version and variant bits set.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="random" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="moment" /> is before 1970 (the 48-bit timestamp holds every .NET date after that).</exception>
    public static byte[] Version7(DateTimeOffset moment, Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        var milliseconds = moment.ToUnixTimeMilliseconds();
        if (milliseconds < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(moment), moment, "A version 7 UUID holds a time from 1970 on.");
        }

        var bytes = new byte[16];
        random.NextBytes(bytes);
        for (var index = 0; index < 6; index++)
        {
            bytes[index] = (byte)(milliseconds >> (8 * (5 - index)));
        }

        return Stamp(bytes, 7);
    }

    /// <summary>
    /// Writes a UUID as text.
    /// </summary>
    /// <param name="bytes">The 16 bytes.</param>
    /// <param name="upper">Whether to use capital letters.</param>
    /// <param name="hyphens">Whether to separate the groups of 8, 4, 4, 4 and 12 digits with hyphens.</param>
    /// <returns>The text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="bytes" /> is <see langword="null" />.</exception>
    /// <exception cref="ArgumentException"><paramref name="bytes" /> is not 16 bytes long.</exception>
    public static string Format(byte[] bytes, bool upper, bool hyphens)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length != 16)
        {
            throw new ArgumentException("A UUID is 16 bytes.", nameof(bytes));
        }

        var text = new StringBuilder(36);
        for (var index = 0; index < 16; index++)
        {
            if (hyphens && index is 4 or 6 or 8 or 10)
            {
                text.Append('-');
            }

            text.Append(bytes[index].ToString(upper ? "X2" : "x2", System.Globalization.CultureInfo.InvariantCulture));
        }

        return text.ToString();
    }

    private static byte[] Stamp(byte[] bytes, int version)
    {
        bytes[6] = (byte)((bytes[6] & 0x0F) | (version << 4));
        bytes[8] = (byte)((bytes[8] & 0x3F) | 0x80);
        return bytes;
    }
}
