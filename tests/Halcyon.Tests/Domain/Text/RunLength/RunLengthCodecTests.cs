using Halcyon.Domain.Text.RunLength;

namespace Halcyon.Tests.Domain.Text.RunLength;

public class RunLengthCodecTests
{
    [Theory]
    [InlineData("aaabcc", "3ab2c")]
    [InlineData("abc", "abc")]
    [InlineData("", "")]
    [InlineData("zzzzzzzzzzzz", "12z")]
    [InlineData("a\n\nb", "a2\\nb")]
    [InlineData("112", "2\\1\\2")]
    [InlineData("\\\\", "2\\\\")]
    public void ItEncodes(string text, string expected) => Assert.Equal(expected, RunLengthCodec.Encode(text));

    [Theory]
    [InlineData("3ab2c", "aaabcc")]
    [InlineData("12z", "zzzzzzzzzzzz")]
    [InlineData("2\\1\\2", "112")]
    [InlineData("5\\9", "99999")]
    [InlineData("", "")]
    public void ItDecodes(string encoded, string expected) => Assert.Equal(expected, RunLengthCodec.Decode(encoded));

    [Theory]
    [InlineData("aaa   bbb\n\n  ccc 111\\ \r\n")]
    [InlineData("1234567890")]
    [InlineData("0000000000000")]
    [InlineData("##..##..\n##..##..\n")]
    [InlineData("héllo ☃☃☃ 🎉🎉")]
    public void ItRoundTrips(string text) => Assert.Equal(text, RunLengthCodec.Decode(RunLengthCodec.Encode(text)));

    [Theory]
    [InlineData("3")]
    [InlineData("0a")]
    [InlineData("a\\")]
    [InlineData("\\q")]
    [InlineData("99999999999a")]
    [InlineData("99999999a")]
    public void BadInputIsRejected(string encoded) => Assert.Throws<FormatException>(() => RunLengthCodec.Decode(encoded));
}
