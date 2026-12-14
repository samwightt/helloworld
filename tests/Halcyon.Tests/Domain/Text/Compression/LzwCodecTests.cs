using System.Text;
using Halcyon.Domain.Text.Compression;

namespace Halcyon.Tests.Domain.Text.Compression;

public class LzwCodecTests
{
    private static int[] Codes(string text) => [.. LzwCodec.Encode(Encoding.UTF8.GetBytes(text)).Select(step => step.Code)];

    [Fact]
    public void TheClassicExample() =>
        Assert.Equal([84, 79, 66, 69, 79, 82, 78, 79, 84, 256, 258, 260, 265, 259, 261, 263], Codes("TOBEORNOTTOBEORTOBEORNOT"));

    [Fact]
    public void EmptyInputGivesNoCodes() => Assert.Empty(LzwCodec.Encode([]));

    [Fact]
    public void StepsRecordWhatWasLearned()
    {
        var steps = LzwCodec.Encode("abab"u8.ToArray());
        Assert.Equal("ab", Encoding.ASCII.GetString(steps[0].Learned!.Value.Bytes));
        Assert.Equal(256, steps[0].Learned!.Value.Code);
        Assert.Null(steps[^1].Learned);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("aaaaaaaaaa")]
    [InlineData("abababababab")]
    [InlineData("TOBEORNOTTOBEORTOBEORNOT")]
    [InlineData("héllo wörld ✓ héllo wörld ✓")]
    public void DecodingRestoresTheBytes(string text)
    {
        var bytes = Encoding.UTF8.GetBytes(text);
        var codes = LzwCodec.Encode(bytes).Select(step => step.Code).ToList();
        Assert.Equal(bytes, LzwCodec.Decode(codes));
    }

    [Fact]
    public void RepetitiveTextShrinks() => Assert.True(Codes(string.Concat(Enumerable.Repeat("the cat sat on the mat ", 50))).Length < 300);

    [Fact]
    public void ALongRunTriggersTheCodeNotYetKnownCase() => Assert.Equal(new string('a', 100), Encoding.ASCII.GetString(LzwCodec.Decode(Codes(new string('a', 100)))));

    [Theory]
    [InlineData(-1)]
    [InlineData(300)]
    public void InvalidCodesAreRefused(int code) => Assert.Throws<FormatException>(() => LzwCodec.Decode([code]));

    [Fact]
    public void ATooLargeInputIsRefused() => Assert.Throws<ArgumentException>(() => LzwCodec.Encode(new byte[LzwCodec.MostBytes + 1]));
}
