namespace Halcyon.Domain.Text.Compression;

/// <summary>The move-to-front transform: replaces each byte by its position in a list that moves the byte to the front after use, so repeated bytes become small numbers.</summary>
internal static class MoveToFront
{
    /// <summary>Encodes bytes.</summary>
    /// <param name="data">Any bytes.</param>
    /// <returns>One position (0 to 255) per byte.</returns>
    public static IReadOnlyList<int> Encode(IReadOnlyList<byte> data)
    {
        var table = NewTable();
        var result = new List<int>(data.Count);
        foreach (var value in data)
        {
            var position = table.IndexOf(value);
            result.Add(position);
            table.RemoveAt(position);
            table.Insert(0, value);
        }

        return result;
    }

    /// <summary>Decodes positions back to bytes.</summary>
    /// <param name="positions">Positions from <see cref="Encode" />, each 0 to 255.</param>
    /// <returns>The original bytes.</returns>
    /// <exception cref="ArgumentOutOfRangeException">A position is outside 0 to 255.</exception>
    public static byte[] Decode(IReadOnlyList<int> positions)
    {
        var table = NewTable();
        var result = new byte[positions.Count];
        for (var index = 0; index < result.Length; index++)
        {
            var position = positions[index];
            ArgumentOutOfRangeException.ThrowIfNegative(position);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(position, 255);
            var value = table[position];
            result[index] = value;
            table.RemoveAt(position);
            table.Insert(0, value);
        }

        return result;
    }

    private static List<byte> NewTable() => [.. Enumerable.Range(0, 256).Select(value => (byte)value)];
}
