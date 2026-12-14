using System.Text;
using Halcyon.Domain.Text.Compression;

namespace Halcyon.Tests.Domain.Text.Compression;

public class HammingCodeTests
{
    [Fact]
    public void HiEncodesToTheKnownWords() => Assert.Equal(["1001100", "1110000", "1100110", "0011001"], HammingCode.Encode("Hi"u8.ToArray()));

    [Fact]
    public void EveryByteRoundTrips()
    {
        var bytes = Enumerable.Range(0, 256).Select(value => (byte)value).ToArray();
        var (data, repaired) = HammingCode.Decode(HammingCode.Encode(bytes));
        Assert.Equal(bytes, data);
        Assert.Equal(0, repaired);
    }

    [Fact]
    public void AnySingleFlippedBitInAnyPositionIsRepaired()
    {
        foreach (var nibble in Enumerable.Range(0, 16))
        {
            var word = HammingCode.Encode([(byte)(nibble << 4)])[0];
            for (var position = 0; position < 7; position++)
            {
                var chars = word.ToCharArray();
                chars[position] = chars[position] == '0' ? '1' : '0';
                var (data, repaired) = HammingCode.Decode([new string(chars), HammingCode.Encode([0])[1]]);
                Assert.Equal((byte)(nibble << 4), data[0]);
                Assert.Equal(1, repaired);
            }
        }
    }

    [Fact]
    public void DamageHitsExactlyTheRequestedNumberOfWords()
    {
        var words = HammingCode.Encode(Encoding.UTF8.GetBytes("error correcting"));
        var damaged = HammingCode.Damage(words, 9, new Random(1));
        Assert.Equal(9, words.Zip(damaged).Count(pair => pair.First != pair.Second));
        Assert.All(words.Zip(damaged), pair => Assert.True(pair.First.Zip(pair.Second).Count(bits => bits.First != bits.Second) <= 1));
    }

    [Fact]
    public void DamagedTextIsFullyRecovered()
    {
        var words = HammingCode.Encode(Encoding.UTF8.GetBytes("héllo wörld"));
        var (data, repaired) = HammingCode.Decode(HammingCode.Damage(words, words.Count, new Random(7)));
        Assert.Equal("héllo wörld", Encoding.UTF8.GetString(data));
        Assert.Equal(words.Count, repaired);
    }

    [Fact]
    public void DamagingTheSameSeedTwiceGivesTheSameResult() =>
        Assert.Equal(HammingCode.Damage(HammingCode.Encode("abc"u8.ToArray()), 3, new Random(5)), HammingCode.Damage(HammingCode.Encode("abc"u8.ToArray()), 3, new Random(5)));

    [Theory]
    [InlineData("101010")]
    [InlineData("10101012")]
    [InlineData("abcdefg")]
    public void MalformedWordsAreRefused(string word) => Assert.Throws<FormatException>(() => HammingCode.Decode([word, "0000000"]));

    [Fact]
    public void AnOddNumberOfWordsIsRefused() => Assert.Throws<FormatException>(() => HammingCode.Decode(["0000000"]));

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void DamageCountsAreBounded(int count) => Assert.Throws<ArgumentOutOfRangeException>(() => HammingCode.Damage(HammingCode.Encode("a"u8.ToArray()), count, new Random(1)));
}
