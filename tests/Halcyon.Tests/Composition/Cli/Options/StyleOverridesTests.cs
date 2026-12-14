using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class StyleOverridesTests
{
    [Fact]
    public void TryRead_FindsEachPersonsStyleInTheOrderTyped()
    {
        Assert.True(StyleOverrides.TryRead("Ada=shout,G*=question", out var own, out var problem));

        Assert.Null(problem);
        Assert.Equal(["Ada", "G*"], own.Select(entry => entry.Key));
        Assert.Equal(["!!", "?"], own.Select(entry => entry.Value.Terminator));
    }

    [Fact]
    public void TryRead_WithoutAnEquals_SaysWhatIsNeeded()
    {
        Assert.False(StyleOverrides.TryRead("Ada", out var own, out var problem));

        Assert.Empty(own);
        Assert.Contains("name=style", problem);
    }

    [Fact]
    public void TryRead_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => StyleOverrides.TryRead(null!, out _, out _));
}
