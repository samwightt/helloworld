using Halcyon.Domain.Text.Typos;

namespace Halcyon.Tests.Domain.Text.Typos;

public class TypistTests
{
    private const string Sample = "The Quick brown fox, 42 times! jumps over the lazy dog.";

    [Fact]
    public void AZeroRateChangesNothing() => Assert.Equal(Sample, Typist.Spoil(Sample, 0, new Random(1)));

    [Fact]
    public void AFullRateChangesLetters() => Assert.NotEqual(Sample, Typist.Spoil(Sample, 100, new Random(1)));

    [Fact]
    public void TheSameSeedGivesTheSameMistakes() =>
        Assert.Equal(Typist.Spoil(Sample, 50, new Random(7)), Typist.Spoil(Sample, 50, new Random(7)));

    [Fact]
    public void DifferentSeedsGiveDifferentMistakes() =>
        Assert.NotEqual(Typist.Spoil(Sample, 100, new Random(1)), Typist.Spoil(Sample, 100, new Random(2)));

    [Fact]
    public void OnlyLettersAreEverTouched()
    {
        const string punctuation = "12 -- !? ... \n\t é ☃";

        Assert.Equal(punctuation, Typist.Spoil(punctuation, 100, new Random(3)));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void MistakesStayCloseToTheOriginal(int seed)
    {
        var spoiled = Typist.Spoil(Sample, 100, new Random(seed));

        Assert.InRange(spoiled.Length, Sample.Length - Sample.Count(char.IsAsciiLetter), Sample.Length + Sample.Count(char.IsAsciiLetter));
        Assert.All(spoiled, character => Assert.True(character < 128));
    }

    [Fact]
    public void AMisHitKeyKeepsTheCase()
    {
        // With a single letter, only drop, double or mis-hit are possible; across seeds a changed capital must stay capital.
        for (var seed = 0; seed < 50; seed++)
        {
            Assert.All(Typist.Spoil("Q", 100, new Random(seed)), character => Assert.True(char.IsUpper(character)));
        }
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void ARateOutsideZeroToOneHundredIsRejected(int percent) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Typist.Spoil("a", percent, new Random(1)));
}
