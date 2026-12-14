using Halcyon.Domain.Text.Rules;
using Halcyon.Domain.Text;

namespace Halcyon.Tests.Domain.Text.Rules;

public class NonBlankTextTests
{
    [Theory]
    [InlineData("World", "World")]
    [InlineData("  padded \t", "padded")]
    [InlineData("two words", "two words")]
    public void Normalize_TrimsSurroundingWhitespace(string raw, string expected) =>
        Assert.Equal(expected, NonBlankText.Normalize(raw));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Normalize_RejectsBlankText(string raw) =>
        Assert.Throws<ArgumentException>(() => NonBlankText.Normalize(raw));

    [Fact]
    public void Normalize_RejectsNullWithANullArgumentException() =>
        Assert.Throws<ArgumentNullException>(() => NonBlankText.Normalize(null!));
}
