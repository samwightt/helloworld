using Halcyon.Domain.Text.Similarity;

namespace Halcyon.Tests.Domain.Text.Similarity;

public class PhoneticCodeTests
{
    [Theory]
    [InlineData("Robert", "R163")]
    [InlineData("Rupert", "R163")]
    [InlineData("Rubin", "R150")]
    [InlineData("Ashcraft", "A261")]
    [InlineData("Ashcroft", "A261")]
    [InlineData("Tymczak", "T522")]
    [InlineData("Pfister", "P236")]
    [InlineData("Honeyman", "H555")]
    [InlineData("Lee", "L000")]
    [InlineData("Gutierrez", "G362")]
    [InlineData("Jackson", "J250")]
    public void SoundexMatchesTheReferenceCodes(string word, string expected) => Assert.Equal(expected, PhoneticCode.Encode(word, PhoneticAlgorithm.Soundex));

    [Theory]
    [InlineData("Braz", "B1905")]
    [InlineData("Caren", "C30908")]
    [InlineData("Hayers", "H093")]
    [InlineData("Lambrette", "L70819060")]
    public void RefinedSoundexMatchesTheReferenceCodes(string word, string expected) => Assert.Equal(expected, PhoneticCode.Encode(word, PhoneticAlgorithm.Refined));

    [Fact]
    public void CaseAndPunctuationAreIgnored() => Assert.Equal(PhoneticCode.Encode("OBrien", PhoneticAlgorithm.Soundex), PhoneticCode.Encode("o'BRIEN", PhoneticAlgorithm.Soundex));

    [Fact]
    public void WordsWithoutLettersAreRefused() => Assert.Throws<ArgumentException>(() => PhoneticCode.Encode("1234", PhoneticAlgorithm.Soundex));

    [Fact]
    public void GroupsCollectSoundAlikesOrderedByCode()
    {
        var groups = PhoneticCode.Group(["Robert", "Smith", "Rupert", "smyth", "robert", "42"], PhoneticAlgorithm.Soundex);
        Assert.Equal(["R163", "S530"], groups.Select(group => group.Code));
        Assert.Equal(["Robert", "Rupert"], groups[0].Words);
        Assert.Equal(["Smith", "smyth"], groups[1].Words);
    }
}
