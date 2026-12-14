using Halcyon.Domain.Ciphers;

namespace Halcyon.Tests.Domain.Ciphers;

public class CipherTests
{
    [Theory]
    [InlineData(3, "Hello, World!", "Khoor, Zruog!")]
    [InlineData(13, "Hello", "Uryyb")]
    [InlineData(0, "same", "same")]
    [InlineData(26, "same", "same")]
    [InlineData(-1, "bcd", "abc")]
    [InlineData(29, "abc", "def")]
    [InlineData(1, "xyz XYZ 123", "yza YZA 123")]
    public void ShiftCipher_RotatesLettersAndKeepsEverythingElse(int shift, string plain, string coded)
    {
        var cipher = new ShiftCipher(shift);

        Assert.Equal(coded, cipher.Encode(plain));
        Assert.Equal(plain, cipher.Decode(coded));
    }

    [Fact]
    public void ShiftCipher_LeavesNonAsciiLettersAlone() =>
        Assert.Equal("é中 b", new ShiftCipher(1).Encode("é中 a"));

    [Fact]
    public void Atbash_MirrorsTheAlphabetAndIsItsOwnInverse()
    {
        var cipher = new AtbashCipher();

        Assert.Equal("Svool, Dliow! 42", cipher.Encode("Hello, World! 42"));
        Assert.Equal("Hello", cipher.Decode(cipher.Encode("Hello")));
    }

    [Fact]
    public void Vigenere_MatchesTheClassicExample()
    {
        var cipher = new VigenereCipher("LEMON");

        Assert.Equal("LXFOPV EF RNHR", cipher.Encode("ATTACK AT DAWN"));
        Assert.Equal("ATTACK AT DAWN", cipher.Decode("LXFOPV EF RNHR"));
    }

    [Fact]
    public void Vigenere_KeepsCaseAndAdvancesTheKeyOnlyOnLetters()
    {
        var cipher = new VigenereCipher("b");

        Assert.Equal("Bc, d1!", cipher.Encode("Ab, c1!"));
        Assert.Equal("Ab, c1!", cipher.Decode("Bc, d1!"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("a1")]
    [InlineData("é")]
    public void Vigenere_RefusesAKeyThatIsNotLetters(string key) =>
        Assert.Equal("key", Assert.Throws<ArgumentException>(() => new VigenereCipher(key)).ParamName);

    [Fact]
    public void Morse_EncodesLettersAndDigitsAndSeparatesWords()
    {
        var cipher = new MorseCode();

        Assert.Equal("... --- ... / .---- ..---", cipher.Encode("sos  12"));
        Assert.Equal("SOS 12", cipher.Decode("... --- ... / .---- ..---"));
        Assert.Equal("", cipher.Encode("   "));
    }

    [Fact]
    public void Morse_RefusesWhatItCannotCode()
    {
        var cipher = new MorseCode();

        Assert.Contains("no symbol for '!'", Assert.Throws<ArgumentException>(() => cipher.Encode("hi!")).Message);
        Assert.Contains("'.-.-.-.' is not a Morse letter", Assert.Throws<ArgumentException>(() => cipher.Decode(".-.-.-.")).Message);
    }

    [Fact]
    public void EveryCipher_RejectsNull()
    {
        foreach (var cipher in new ITextCipher[] { new ShiftCipher(1), new AtbashCipher(), new VigenereCipher("a"), new MorseCode() })
        {
            Assert.Throws<ArgumentNullException>(() => cipher.Encode(null!));
            Assert.Throws<ArgumentNullException>(() => cipher.Decode(null!));
        }

        Assert.Throws<ArgumentNullException>(() => new VigenereCipher(null!));
    }
}
