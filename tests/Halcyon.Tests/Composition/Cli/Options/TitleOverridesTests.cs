using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class TitleOverridesTests
{
    [Fact]
    public void TryRead_ReadsEachTitle()
    {
        Assert.True(TitleOverrides.TryRead("Ada=Dr, G*=Prof", out var own, out var problem));
        Assert.Null(problem);
        Assert.Equal([KeyValuePair.Create("Ada", "Dr"), KeyValuePair.Create("G*", "Prof")], own);
    }

    [Fact]
    public void TryRead_RefusesAMalformedPair()
    {
        Assert.False(TitleOverrides.TryRead("Ada", out var own, out var problem));
        Assert.Empty(own);
        Assert.Equal("--title-for needs comma-separated name=title pairs, not 'Ada'.", problem);
    }

    [Fact]
    public void TryRead_RefusesATitleThatCannotBePrinted()
    {
        Assert.False(TitleOverrides.TryRead("Ada=a\u0001b", out _, out var problem));
        Assert.StartsWith("--title-for cannot use 'a\u0001b' for Ada: ", problem);
    }

    [Fact]
    public void TryRead_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => TitleOverrides.TryRead(null!, out _, out _));
}
