using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text;

public class PalindromesTests
{
    [Theory]
    [InlineData("Ada", true)]
    [InlineData("ANNA", true)]
    [InlineData("Never odd or even", true)]
    [InlineData("Bo", false)]
    [InlineData("Grace", false)]
    [InlineData("A", false)]
    [InlineData("", false)]
    [InlineData("-!-", false)]
    public void Is_ComparesLettersAndDigitsIgnoringCase(string text, bool expected) =>
        Assert.Equal(expected, Palindromes.Is(text));

    [Fact]
    public void Is_NullText_Throws() =>
        Assert.Throws<ArgumentNullException>(() => Palindromes.Is(null!));
}
