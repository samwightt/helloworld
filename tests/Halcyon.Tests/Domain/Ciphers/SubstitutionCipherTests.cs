using Halcyon.Domain.Ciphers;

namespace Halcyon.Tests.Domain.Ciphers;

public class SubstitutionCipherTests
{
    private const string Key = "EFYZKUMDXHIRPQNCLWGJOSAVTB";

    [Fact]
    public void LettersAreReplacedByTheirPlaceInTheKey() =>
        Assert.Equal("PKKJ PK EJ QNNQ, FT JDK NRZ FWXZMK.", new SubstitutionCipher(Key).Encode("Meet me at noon, by the old bridge."));

    [Fact]
    public void DecodingReversesEncoding()
    {
        var cipher = new SubstitutionCipher(Key);

        Assert.Equal("THE QUICK BROWN FOX, 1 TIME!", cipher.Decode(cipher.Encode("The quick brown fox, 1 time!")));
    }

    [Fact]
    public void KeysMayBeWrittenInAnyCase() =>
        Assert.Equal(new SubstitutionCipher(Key).Encode("abc"), new SubstitutionCipher(Key.ToLowerInvariant()).Encode("abc"));

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(99)]
    public void RandomKeysArePermutationsWithNoFixedLetters(int seed)
    {
        var key = SubstitutionCipher.RandomKey(new Random(seed));

        Assert.Equal(26, key.Distinct().Count());
        Assert.All(Enumerable.Range(0, 26), index => Assert.NotEqual((char)('A' + index), key[index]));
    }

    [Fact]
    public void TheSameSeedMakesTheSameKey() =>
        Assert.Equal(SubstitutionCipher.RandomKey(new Random(7)), SubstitutionCipher.RandomKey(new Random(7)));

    [Theory]
    [InlineData("")]
    [InlineData("ABC")]
    [InlineData("AACDEFGHIJKLMNOPQRSTUVWXYZ")]
    [InlineData("1BCDEFGHIJKLMNOPQRSTUVWXYZ")]
    public void BadKeysAreRejected(string key) => Assert.Throws<ArgumentException>(() => new SubstitutionCipher(key));
}
