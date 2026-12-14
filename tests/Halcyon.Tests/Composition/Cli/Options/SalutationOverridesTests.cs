using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class SalutationOverridesTests
{
    [Fact]
    public void TryRead_TurnsEachPairIntoASalutation()
    {
        Assert.True(SalutationOverrides.TryRead("Ada=Howdy, Grace=Ahoy there", text => text.ToUpperInvariant(), out var own, out var problem));
        Assert.Null(problem);
        Assert.Equal(["Ada", "Grace"], own.Select(pair => pair.Key));
        Assert.Equal(["HOWDY", "AHOY THERE"], own.Select(pair => pair.Value.ToString()));
    }

    [Fact]
    public void TryRead_RefusesAMalformedPair()
    {
        Assert.False(SalutationOverrides.TryRead("Ada", text => text, out var own, out var problem));
        Assert.Empty(own);
        Assert.Equal("--salutation-for needs comma-separated name=words pairs, not 'Ada'.", problem);
    }

    [Fact]
    public void TryRead_RefusesWordsThatCannotBeUsed()
    {
        Assert.False(SalutationOverrides.TryRead("Ada=a\u0001b", text => text, out _, out var problem));
        Assert.StartsWith("--salutation-for cannot use 'a\u0001b' for Ada: ", problem);
    }

    [Fact]
    public void TryRead_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => SalutationOverrides.TryRead(null!, text => text, out _, out _));
        Assert.Throws<ArgumentNullException>(() => SalutationOverrides.TryRead("a=b", null!, out _, out _));
    }
}
