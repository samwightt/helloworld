using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingStreamsTests
{
    [Theory]
    [InlineData("stdout", false)]
    [InlineData("stderr", true)]
    [InlineData("STDERR", true)]
    public void TryFind_SaysWhetherItIsTheErrorStream(string name, bool expected)
    {
        Assert.True(GreetingStreams.TryFind(name, out var error));
        Assert.Equal(expected, error);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingStreams.TryFind("stdin", out _));

    [Fact]
    public void Names_AreInOrder() =>
        Assert.Equal(["stdout", "stderr"], GreetingStreams.Names);
}
