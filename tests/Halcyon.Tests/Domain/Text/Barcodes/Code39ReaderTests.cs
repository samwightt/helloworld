using Halcyon.Domain.Text.Barcodes;

namespace Halcyon.Tests.Domain.Text.Barcodes;

public class Code39ReaderTests
{
    [Theory]
    [InlineData("A")]
    [InlineData("CODE 39")]
    [InlineData("0123456789")]
    [InlineData("-. $/+%")]
    [InlineData("THE QUICK BROWN FOX")]
    public void ItReadsBackWhatTheWriterDrew(string text)
    {
        foreach (var scale in new[] { 1, 2, 4 })
        {
            Assert.Equal(text, Code39Reader.Read(Code39.Render(text, scale, 3, '#')[0]));
        }
    }

    [Fact]
    public void AnyNonSpaceCharacterIsABar() =>
        Assert.Equal("AB", Code39Reader.Read(Code39.Render("ab", 1, 1, '#')[0].Replace('#', '█')));

    [Fact]
    public void OnlyTheFirstNonBlankLineIsRead() =>
        Assert.Equal("7", Code39Reader.Read("\n\n" + string.Join('\n', Code39.Render("7", 1, 4, '|')) + "\nlabel"));

    [Fact]
    public void SurroundingBlanksAreIgnored() =>
        Assert.Equal("Z", Code39Reader.Read("      " + Code39.Render("Z", 2, 1, '#')[0] + "      "));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("###")]
    [InlineData("# # # # # #")]
    public void MalformedDrawingsAreRejected(string drawing) => Assert.Throws<FormatException>(() => Code39Reader.Read(drawing));

    [Fact]
    public void ABarcodeWithoutTheStopMarkIsRejected()
    {
        var row = Code39.Render("A", 1, 1, '#')[0].TrimEnd();
        var truncated = row[..^10];

        Assert.Throws<FormatException>(() => Code39Reader.Read(truncated));
    }

    [Fact]
    public void ACorruptedCharacterIsRejected()
    {
        var row = Code39.Render("A", 1, 1, '#')[0];

        Assert.Throws<FormatException>(() => Code39Reader.Read(row.Remove(15, 3)));
    }
}
