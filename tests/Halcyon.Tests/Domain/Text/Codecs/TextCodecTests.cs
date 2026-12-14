using Halcyon.Domain.Text.Codecs;

namespace Halcyon.Tests.Domain.Text.Codecs;

public class TextCodecTests
{
    [Fact]
    public void ItEncodesBase64() => Assert.Equal("aGVsbG8=", TextCodec.Encode("hello", CodecFormat.Base64));

    [Fact]
    public void Base64UrlIsUrlSafeAndUnpadded() => Assert.Equal("Pz8-", TextCodec.Encode("??>", CodecFormat.Base64Url));

    [Fact]
    public void ItEncodesHex() => Assert.Equal("6869", TextCodec.Encode("hi", CodecFormat.Hex));

    [Fact]
    public void ItEncodesBinaryByteByByte() => Assert.Equal("01101000 01101001", TextCodec.Encode("hi", CodecFormat.Binary));

    [Fact]
    public void ItPercentEncodes() => Assert.Equal("a%20b%2Fc", TextCodec.Encode("a b/c", CodecFormat.Url));

    [Theory]
    [InlineData("base64")]
    [InlineData("base64url")]
    [InlineData("hex")]
    [InlineData("binary")]
    [InlineData("url")]
    public void EveryFormatRoundTripsUnicode(string name)
    {
        var format = Enum.Parse<CodecFormat>(name, true);
        const string text = "héllo wörld ☃ 你好 🎉?&=";

        Assert.Equal(text, TextCodec.Decode(TextCodec.Encode(text, format), format));
    }

    [Fact]
    public void DecodingIgnoresWhitespace() => Assert.Equal("hi", TextCodec.Decode("68 69\n", CodecFormat.Hex));

    [Theory]
    [InlineData("base64", "!!!")]
    [InlineData("hex", "abc")]
    [InlineData("hex", "zz")]
    [InlineData("binary", "0110")]
    [InlineData("binary", "0110100x")]
    [InlineData("hex", "ff")]
    public void BadInputIsRejected(string name, string encoded) =>
        Assert.Throws<FormatException>(() => TextCodec.Decode(encoded, Enum.Parse<CodecFormat>(name, true)));
}
