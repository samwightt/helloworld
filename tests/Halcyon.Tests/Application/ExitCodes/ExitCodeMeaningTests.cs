using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Application.ExitCodes;

public class ExitCodeMeaningTests
{
    [Theory]
    [InlineData(0, "success")]
    [InlineData(1, "failure")]
    [InlineData(2, "misuse")]
    [InlineData(126, "not executable")]
    [InlineData(127, "not found")]
    [InlineData(128, "custom")]
    [InlineData(129, "signal 1")]
    [InlineData(143, "signal 15")]
    [InlineData(255, "signal 127")]
    [InlineData(3, "custom")]
    [InlineData(100, "custom")]
    public void Meaning_NamesTheConventionalBands(int value, string expected) =>
        Assert.Equal(expected, new ExitCode(value).Meaning);

    [Fact]
    public void Describe_PutsTheMeaningBesideTheNumber()
    {
        Assert.Equal("1 (failure)", ExitCode.Failure.Describe());
        Assert.Equal("143 (signal 15)", ExitCode.Of(143).Describe());
        Assert.Equal("7 (custom)", new ExitCode(7).Describe());
    }
}
