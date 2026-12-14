using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Tests.Domain.Generation.Prose;

public class AcrosticTests
{
    private static MarkovChain Chain() =>
        MarkovChain.Learn("apple banana cherry apple banana cherry date apple banana cherry", 1);

    [Fact]
    public void EachLineStartsWithItsLetter()
    {
        var lines = Acrostic.Write("Cab", Chain(), 3, new Random(1));

        Assert.Equal(3, lines.Count);
        Assert.StartsWith("cherry", lines[0]);
        Assert.StartsWith("apple", lines[1]);
        Assert.StartsWith("banana", lines[2]);
        Assert.All(lines, line => Assert.Equal(3, line.Split(' ').Length));
    }

    [Fact]
    public void ItSkipsCharactersThatAreNotLetters() =>
        Assert.Equal(2, Acrostic.Write("a-b 1!", Chain(), 1, new Random(1)).Count);

    [Fact]
    public void TheSameSeedWritesTheSameLines() =>
        Assert.Equal(Acrostic.Write("abc", Chain(), 6, new Random(5)), Acrostic.Write("abc", Chain(), 6, new Random(5)));

    [Fact]
    public void ALetterWithNoWordIsRefused() =>
        Assert.Contains("starts with 'z'", Assert.Throws<ArgumentException>(() => Acrostic.Write("z", Chain(), 1, new Random(1))).Message);

    [Theory]
    [InlineData("")]
    [InlineData("123 -")]
    public void NothingToSpellIsRefused(string word) => Assert.Throws<ArgumentException>(() => Acrostic.Write(word, Chain(), 1, new Random(1)));

    [Fact]
    public void TooManyLettersAreRefused() =>
        Assert.Throws<ArgumentException>(() => Acrostic.Write(new string('a', 61), Chain(), 1, new Random(1)));

    [Fact]
    public void BadArgumentsAreRefused()
    {
        Assert.Throws<ArgumentNullException>(() => Acrostic.Write(null!, Chain(), 1, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => Acrostic.Write("a", null!, 1, new Random(1)));
        Assert.Throws<ArgumentNullException>(() => Acrostic.Write("a", Chain(), 1, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => Acrostic.Write("a", Chain(), 0, new Random(1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => Acrostic.Write("a", Chain(), 41, new Random(1)));
    }
}
