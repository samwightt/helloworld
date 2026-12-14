using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class EchoCycleTests
{
    [Fact]
    public void TryRead_ReadsEachCountInOrder()
    {
        Assert.True(EchoCycle.TryRead("1, 3,10", out var cycle, out var problem));
        Assert.Null(problem);
        Assert.Equal([1, 3, 10], cycle);
    }

    [Fact]
    public void TryRead_RefusesAnEmptyEntry()
    {
        Assert.False(EchoCycle.TryRead("1,", out var cycle, out var problem));
        Assert.Empty(cycle);
        Assert.Equal("--echo-cycle has an empty count in its list.", problem);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("11")]
    [InlineData("-1")]
    [InlineData("two")]
    public void TryRead_RefusesABadCount(string text)
    {
        Assert.False(EchoCycle.TryRead(text, out _, out var problem));
        Assert.Equal($"--echo-cycle needs whole numbers from 1 to 10, not '{text}'.", problem);
    }

    [Fact]
    public void TryRead_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => EchoCycle.TryRead(null!, out _, out _));
}
