using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Tests.Domain.Patterns.Guarding;

public class PresenceTests
{
    [Fact]
    public void NotBlank_ReturnsTextWithAVisibleCharacter() => Assert.Equal(" a ", Presence.NotBlank(" a ", "A name"));

    [Fact]
    public void NotBlank_SaysWhatWasMissingWhenNull()
    {
        string? name = null;
        var failure = Assert.Throws<ArgumentNullException>(() => Presence.NotBlank(name, "A layer's name"));
        Assert.Equal("name", failure.ParamName);
        Assert.Contains("A layer's name cannot be blank, and was null.", failure.Message);
    }

    [Theory]
    [InlineData("", "empty")]
    [InlineData(" ", "only white space (1 character)")]
    [InlineData(" \t\n", "only white space (3 characters)")]
    public void NotBlank_SaysWhetherTheTextWasEmptyOrWhiteSpace(string value, string found)
    {
        var failure = Assert.Throws<ArgumentException>(() => Presence.NotBlank(value, "A name", "label"));
        Assert.IsNotType<ArgumentNullException>(failure);
        Assert.Equal("label", failure.ParamName);
        Assert.Contains($"A name cannot be blank, but was {found}.", failure.Message);
    }
}
