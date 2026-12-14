using Halcyon.Domain.Text.Inspection;

namespace Halcyon.Tests.Domain.Text.Inspection;

public class CharacterInspectorTests
{
    [Fact]
    public void ItDescribesAnAsciiLetter() =>
        Assert.Equal(new CharacterInfo("U+0041", "A", "UppercaseLetter", "41"), CharacterInspector.Describe("A").Single());

    [Fact]
    public void ItReportsMultiByteUtf8() =>
        Assert.Equal(new CharacterInfo("U+00E9", "é", "LowercaseLetter", "c3 a9"), CharacterInspector.Describe("é").Single());

    [Fact]
    public void ACharacterBeyondTheBasicPlaneIsOneEntry()
    {
        var info = CharacterInspector.Describe("\U0001F389").Single();

        Assert.Equal("U+1F389", info.CodePoint);
        Assert.Equal("f0 9f 8e 89", info.Utf8);
    }

    [Theory]
    [InlineData("\n", "\\n")]
    [InlineData("\r", "\\r")]
    [InlineData("\t", "\\t")]
    [InlineData(" ", "␣")]
    [InlineData("​", "\\u{200b}")]
    [InlineData(" ", "\\u{a0}")]
    [InlineData("\u0001", "\\u{1}")]
    public void InvisibleCharactersAreShownAsEscapes(string text, string expected) =>
        Assert.Equal(expected, CharacterInspector.Describe(text).Single().Display);

    [Fact]
    public void ACombiningMarkIsItsOwnEntry() =>
        Assert.Equal(["U+0065", "U+0301"], CharacterInspector.Describe("é").Select(info => info.CodePoint));

    [Fact]
    public void ALoneSurrogateReadsAsTheReplacementCharacter() =>
        Assert.Equal("U+FFFD", CharacterInspector.Describe("\ud800").Single().CodePoint);

    [Fact]
    public void EmptyTextGivesNothing()
    {
        Assert.Empty(CharacterInspector.Describe(string.Empty));
        Assert.Empty(CharacterInspector.Render([]));
    }

    [Fact]
    public void RenderAlignsTheColumns() =>
        Assert.Equal(
            ["U+0041   A  UppercaseLetter 41", "U+000A   \\n Control         0a"],
            CharacterInspector.Render(CharacterInspector.Describe("A\n")));
}
