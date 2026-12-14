using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text;

public class VowelsTests
{
    [Theory]
    [InlineData('a', true)]
    [InlineData('E', true)]
    [InlineData('u', true)]
    [InlineData('b', false)]
    [InlineData('y', false)]
    [InlineData('é', false)]
    [InlineData('1', false)]
    public void Is_KnowsTheFiveVowelsInEitherCase(char letter, bool expected) =>
        Assert.Equal(expected, Vowels.Is(letter));

    [Theory]
    [InlineData("", 0)]
    [InlineData("Ada", 2)]
    [InlineData("Rhythm", 0)]
    [InlineData("Queue 42", 4)]
    public void Count_CountsTheVowels(string text, int expected) =>
        Assert.Equal(expected, Vowels.Count(text));

    [Theory]
    [InlineData("", 0)]
    [InlineData("Ada", 1)]
    [InlineData("Rhythm", 6)]
    [InlineData("Queue 42, Bo!", 2)]
    public void CountConsonants_CountsOnlyLettersThatAreNotVowels(string text, int expected) =>
        Assert.Equal(expected, Vowels.CountConsonants(text));

    [Fact]
    public void Counting_NullText_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Vowels.Count(null!));
        Assert.Throws<ArgumentNullException>(() => Vowels.CountConsonants(null!));
    }
}
