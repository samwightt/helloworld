using Halcyon.Domain.Text.Huffman;

namespace Halcyon.Tests.Domain.Text.Huffman;

public class HuffmanCodeTests
{
    [Fact]
    public void For_GivesFrequentCharactersShorterCodes()
    {
        var table = HuffmanCode.For("aaaabbc").Table;

        Assert.Equal('a', table[0].Symbol);
        Assert.Equal(1, table[0].Bits.Length);
        Assert.Equal(2, table[1].Bits.Length);
        Assert.Equal(2, table[2].Bits.Length);
    }

    [Fact]
    public void For_IsDeterministic() => Assert.Equal(HuffmanCode.For("hello world").Table, HuffmanCode.For("hello world").Table);

    [Fact]
    public void For_ProducesAPrefixFreeCode()
    {
        var codes = HuffmanCode.For("the quick brown fox jumps over the lazy dog").Table.Select(entry => entry.Bits).ToArray();

        foreach (var a in codes)
        {
            Assert.DoesNotContain(codes, b => b != a && b.StartsWith(a, StringComparison.Ordinal));
        }
    }

    [Fact]
    public void For_OneDistinctCharacterGetsTheCodeZero()
    {
        var code = HuffmanCode.For("aaaa");

        Assert.Equal([('a', 4, "0")], code.Table);
        Assert.Equal("0000", code.Encode("aaaa"));
        Assert.Equal("aaaa", code.Decode("0000"));
    }

    [Theory]
    [InlineData("abracadabra")]
    [InlineData("hello, world!")]
    [InlineData("héllo ✓")]
    [InlineData("a")]
    public void Encode_ThenDecode_RoundTrips(string text)
    {
        var code = HuffmanCode.For(text);

        Assert.Equal(text, code.Decode(code.Encode(text)));
        Assert.Equal(code.EncodedLength, code.Encode(text).Length);
    }

    [Fact]
    public void EncodedLength_BeatsFixedWidthAndRespectsTheEntropyBound()
    {
        var code = HuffmanCode.For("aaaaaaaabbbbccd");

        Assert.True(code.EncodedLength < 15 * 2);
        Assert.True(code.EncodedLength >= code.Entropy - 1e-9);
    }

    [Fact]
    public void Decode_IgnoresWhitespace()
    {
        var code = HuffmanCode.For("aabc");

        Assert.Equal("aabc", code.Decode(string.Join(' ', code.Encode("aabc").ToCharArray())));
    }

    [Fact]
    public void Decode_RejectsBadBits()
    {
        var code = HuffmanCode.For("aaabbc");
        var cEnd = code.Encode("c");

        Assert.Throws<FormatException>(() => code.Decode("2"));
        Assert.Throws<FormatException>(() => code.Decode(cEnd[..^1].Length == 0 ? "1" : cEnd[..^1]));
    }

    [Fact]
    public void Encode_RejectsUnknownCharacters() => Assert.Throws<ArgumentException>(() => HuffmanCode.For("ab").Encode("abc"));

    [Fact]
    public void RejectsBadArguments()
    {
        Assert.Throws<ArgumentNullException>(() => HuffmanCode.For(null!));
        Assert.Throws<ArgumentException>(() => HuffmanCode.For(""));
        Assert.Throws<ArgumentNullException>(() => HuffmanCode.For("a").Encode(null!));
        Assert.Throws<ArgumentNullException>(() => HuffmanCode.For("a").Decode(null!));
    }
}
