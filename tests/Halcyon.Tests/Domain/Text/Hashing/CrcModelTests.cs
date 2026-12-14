using System.Text;
using Halcyon.Domain.Text.Hashing;

namespace Halcyon.Tests.Domain.Text.Hashing;

public class CrcModelTests
{
    private static readonly byte[] Check = Encoding.ASCII.GetBytes("123456789");

    [Fact]
    public void Crc32MatchesTheCatalogueCheckValue() => Assert.Equal(0xCBF43926u, CrcModel.Crc32.Compute(Check));

    [Fact]
    public void Crc32CMatchesTheCatalogueCheckValue() => Assert.Equal(0xE3069283u, CrcModel.Crc32C.Compute(Check));

    [Fact]
    public void Crc16ModbusMatchesTheCatalogueCheckValue() => Assert.Equal(0x4B37u, CrcModel.Crc16Modbus.Compute(Check));

    [Fact]
    public void Crc16XmodemMatchesTheCatalogueCheckValue() => Assert.Equal(0x31C3u, CrcModel.Crc16Xmodem.Compute(Check));

    [Fact]
    public void Crc8MatchesTheCatalogueCheckValue() => Assert.Equal(0xF4u, CrcModel.Crc8.Compute(Check));

    [Fact]
    public void Crc32OfNothingIsZero() => Assert.Equal(0u, CrcModel.Crc32.Compute([]));

    [Fact]
    public void Crc32OfTheQuickBrownFox() => Assert.Equal(0x414FA339u, CrcModel.Crc32.Compute(Encoding.ASCII.GetBytes("The quick brown fox jumps over the lazy dog")));

    [Theory]
    [InlineData(0xCBF43926u, false, "cbf43926")]
    [InlineData(0xCBF43926u, true, "CBF43926")]
    [InlineData(0x4Fu, false, "4f")]
    public void FormattingPadsToTheWidth(uint value, bool upper, string expected) =>
        Assert.Equal(expected, (expected.Length == 2 ? CrcModel.Crc8 : CrcModel.Crc32).Format(value, upper));

    [Fact]
    public void ShortValuesKeepLeadingZeros() => Assert.Equal("0000004f", CrcModel.Crc32.Format(0x4F, false));

    [Fact]
    public void PresetsAreFoundByNameInAnyCase() => Assert.Same(CrcModel.Crc16Modbus, CrcModel.Named("CRC16-Modbus"));

    [Fact]
    public void EveryPresetCanBeFoundByItsOwnName() => Assert.All(CrcModel.Presets, model => Assert.Same(model, CrcModel.Named(model.Name)));

    [Fact]
    public void UnknownNamesAreRefusedWithTheChoices() => Assert.Contains("crc32", Assert.Throws<ArgumentException>(() => CrcModel.Named("crc64")).Message);
}
