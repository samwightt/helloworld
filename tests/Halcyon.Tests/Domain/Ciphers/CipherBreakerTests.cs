using Halcyon.Domain.Ciphers;

namespace Halcyon.Tests.Domain.Ciphers;

public class CipherBreakerTests
{
    private const string Plain =
        "It was the best of times, it was the worst of times, it was the age of wisdom, it was the age of foolishness, "
        + "it was the epoch of belief, it was the epoch of incredulity, it was the season of light, it was the season of darkness, "
        + "it was the spring of hope, it was the winter of despair, we had everything before us, we had nothing before us.";

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(13)]
    [InlineData(25)]
    public void RankShifts_PutsTheTrueShiftFirst(int shift)
    {
        var cipher = new ShiftCipher(shift).Encode(Plain);

        var ranked = CipherBreaker.RankShifts(cipher);

        Assert.Equal(shift, ranked[0].Shift);
        Assert.Equal(26, ranked.Count);
        Assert.Equal(26, ranked.Select(entry => entry.Shift).Distinct().Count());
        Assert.True(ranked[0].Score < ranked[1].Score);
    }

    [Fact]
    public void RankShifts_OfTextWithoutLettersIsStillAFullRanking() => Assert.Equal(26, CipherBreaker.RankShifts("123 !?").Count);

    [Theory]
    [InlineData("LEMON")]
    [InlineData("KEY")]
    [InlineData("SECRET")]
    public void FindVigenereKey_RecoversTheKey(string key)
    {
        var cipher = new VigenereCipher(key).Encode(Plain);

        Assert.Equal(key, CipherBreaker.FindVigenereKey(cipher, 12));
    }

    [Fact]
    public void FindVigenereKey_OfAShiftCipherIsASingleLetter() =>
        Assert.Equal("D", CipherBreaker.FindVigenereKey(new ShiftCipher(3).Encode(Plain), 12));

    [Fact]
    public void FindVigenereKey_RejectsBadArguments()
    {
        Assert.Throws<ArgumentNullException>(() => CipherBreaker.FindVigenereKey(null!, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => CipherBreaker.FindVigenereKey("abc", 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => CipherBreaker.FindVigenereKey("abc", 21));
        Assert.Throws<InvalidOperationException>(() => CipherBreaker.FindVigenereKey("123", 5));
        Assert.Throws<ArgumentNullException>(() => CipherBreaker.RankShifts(null!));
    }
}
