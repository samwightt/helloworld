using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class EchoOverridesTests
{
    [Fact]
    public void TryRead_ReadsEachCount()
    {
        Assert.True(EchoOverrides.TryRead("Ada=3, B*=10", out var own, out var problem));
        Assert.Null(problem);
        Assert.Equal([KeyValuePair.Create("Ada", 3), KeyValuePair.Create("B*", 10)], own);
    }

    [Fact]
    public void TryRead_RefusesAMalformedPair()
    {
        Assert.False(EchoOverrides.TryRead("Ada", out var own, out var problem));
        Assert.Empty(own);
        Assert.Equal("--echo-for needs comma-separated name=times pairs, not 'Ada'.", problem);
    }

    [Theory]
    [InlineData("Ada=0")]
    [InlineData("Ada=11")]
    [InlineData("Ada=-1")]
    [InlineData("Ada=x")]
    public void TryRead_RefusesACountOutOfRange(string text)
    {
        Assert.False(EchoOverrides.TryRead(text, out _, out var problem));
        Assert.StartsWith("--echo-for needs a whole number from 1 to 10 for Ada", problem);
    }

    [Fact]
    public void TryRead_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => EchoOverrides.TryRead(null!, out _, out _));
}
