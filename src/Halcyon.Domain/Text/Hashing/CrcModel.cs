using System.Globalization;

namespace Halcyon.Domain.Text.Hashing;

/// <summary>A cyclic redundancy check described by the usual parameters (width, polynomial, start value, bit order and final mask), computed bit by bit.</summary>
/// <param name="Name">The conventional name, such as <c>crc32</c>.</param>
/// <param name="Width">The number of bits in the check value: 8, 16 or 32.</param>
/// <param name="Polynomial">The generator polynomial without its top term.</param>
/// <param name="Initial">The starting register value.</param>
/// <param name="ReflectInput">Whether each input byte is processed least significant bit first.</param>
/// <param name="ReflectOutput">Whether the final register is bit-reversed.</param>
/// <param name="FinalXor">The value xor-ed into the result.</param>
internal sealed record CrcModel(string Name, int Width, uint Polynomial, uint Initial, bool ReflectInput, bool ReflectOutput, uint FinalXor)
{
    /// <summary>CRC-8 as used by SMBus (polynomial 0x07).</summary>
    public static CrcModel Crc8 { get; } = new("crc8", 8, 0x07, 0, false, false, 0);

    /// <summary>CRC-16/XMODEM (polynomial 0x1021, no reflection).</summary>
    public static CrcModel Crc16Xmodem { get; } = new("crc16-xmodem", 16, 0x1021, 0, false, false, 0);

    /// <summary>CRC-16/MODBUS (polynomial 0x8005, reflected, start 0xFFFF).</summary>
    public static CrcModel Crc16Modbus { get; } = new("crc16-modbus", 16, 0x8005, 0xFFFF, true, true, 0);

    /// <summary>CRC-32 as used by zip, gzip and PNG.</summary>
    public static CrcModel Crc32 { get; } = new("crc32", 32, 0x04C11DB7, 0xFFFFFFFF, true, true, 0xFFFFFFFF);

    /// <summary>CRC-32C (Castagnoli), used by iSCSI and ext4.</summary>
    public static CrcModel Crc32C { get; } = new("crc32c", 32, 0x1EDC6F41, 0xFFFFFFFF, true, true, 0xFFFFFFFF);

    /// <summary>Gets every built-in model, in the order they are offered to users.</summary>
    public static IReadOnlyList<CrcModel> Presets { get; } = [Crc32, Crc32C, Crc16Modbus, Crc16Xmodem, Crc8];

    /// <summary>Finds a built-in model by name.</summary>
    /// <param name="name">A name such as <c>crc32</c>, in any letter case.</param>
    /// <returns>The model.</returns>
    /// <exception cref="ArgumentException">There is no model of that name.</exception>
    public static CrcModel Named(string name) =>
        Presets.FirstOrDefault(model => string.Equals(model.Name, name, StringComparison.OrdinalIgnoreCase))
        ?? throw new ArgumentException($"Unknown CRC '{name}'; choose {string.Join(", ", Presets.Select(model => model.Name))}.", nameof(name));

    /// <summary>Computes the check value of some bytes.</summary>
    /// <param name="data">Any bytes.</param>
    /// <returns>The check value, using only the low <see cref="Width" /> bits.</returns>
    public uint Compute(IEnumerable<byte> data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var mask = Width == 32 ? uint.MaxValue : (1u << Width) - 1;
        var top = 1u << (Width - 1);
        var register = Initial & mask;
        foreach (var value in data)
        {
            register ^= (uint)(ReflectInput ? Reverse(value, 8) : value) << (Width - 8);
            for (var bit = 0; bit < 8; bit++)
            {
                register = (register & top) != 0 ? (register << 1) ^ Polynomial : register << 1;
                register &= mask;
            }
        }

        return (ReflectOutput ? Reverse(register, Width) : register) ^ FinalXor;
    }

    /// <summary>Writes a check value as hexadecimal, padded to the model's width.</summary>
    /// <param name="value">A value from <see cref="Compute" />.</param>
    /// <param name="upper">Whether to use capital letters.</param>
    /// <returns>The hexadecimal text.</returns>
    public string Format(uint value, bool upper) => value.ToString(upper ? "X" : "x", CultureInfo.InvariantCulture).PadLeft(Width / 4, '0');

    private static uint Reverse(uint value, int width)
    {
        uint result = 0;
        for (var bit = 0; bit < width; bit++)
        {
            result = (result << 1) | ((value >> bit) & 1);
        }

        return result;
    }
}
