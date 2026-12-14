using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingFormatsTests
{
    [Theory]
    [InlineData("text", LineFormat.Text)]
    [InlineData("JSON", LineFormat.Json)]
    [InlineData("Csv", LineFormat.Csv)]
    public void TryFind_FindsAFormatInAnyCase(string name, LineFormat expected)
    {
        Assert.True(GreetingFormats.TryFind(name, out var found));
        Assert.Equal(expected, found);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingFormats.TryFind("xml", out _));

    [Fact]
    public void Names_AreInOrder() =>
        Assert.Equal(["text", "json", "csv"], GreetingFormats.Names);
}
