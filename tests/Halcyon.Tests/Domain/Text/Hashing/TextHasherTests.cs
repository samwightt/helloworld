using Halcyon.Domain.Text.Hashing;

namespace Halcyon.Tests.Domain.Text.Hashing;

public class TextHasherTests
{
    [Theory]
    [InlineData("sha256", "", "e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855")]
    [InlineData("sha256", "abc", "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad")]
    [InlineData("sha1", "abc", "a9993e364706816aba3e25717850c26c9cd0d89d")]
    [InlineData("md5", "abc", "900150983cd24fb0d6963f7d28e17f72")]
    public void ItMatchesTheKnownDigests(string kind, string text, string expected) =>
        Assert.Equal(expected, TextHasher.Hash(text, Enum.Parse<HashKind>(kind, true)));

    [Fact]
    public void Sha512HasOneHundredTwentyEightDigits() => Assert.Equal(128, TextHasher.Hash("abc", HashKind.Sha512).Length);

    [Fact]
    public void ItCanWriteCapitals() => Assert.Equal("900150983CD24FB0D6963F7D28E17F72", TextHasher.Hash("abc", HashKind.Md5, true));

    [Fact]
    public void ItHashesTheUtf8Bytes() =>
        Assert.Equal(Convert.ToHexStringLower(System.Security.Cryptography.SHA256.HashData([0xc3, 0xa9])), TextHasher.Hash("\u00e9", HashKind.Sha256));

    [Fact]
    public void ALineBreakChangesTheDigest() => Assert.NotEqual(TextHasher.Hash("hi", HashKind.Sha256), TextHasher.Hash("hi\n", HashKind.Sha256));

    [Fact]
    public void NullTextIsRejected() => Assert.Throws<ArgumentNullException>(() => TextHasher.Hash(null!, HashKind.Sha256));
}
