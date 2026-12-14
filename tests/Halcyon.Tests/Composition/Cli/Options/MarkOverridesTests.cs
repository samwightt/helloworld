using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class MarkOverridesTests
{
    [Fact]
    public void TryRead_ReadsEachPersonsMark()
    {
        Assert.True(MarkOverrides.TryRead("Ada=*, G*=>>", out var own, out var problem));

        Assert.Null(problem);
        Assert.Equal([KeyValuePair.Create("Ada", "*"), KeyValuePair.Create("G*", ">>")], own);
    }

    [Fact]
    public void TryRead_WithAnUnprintableMark_NamesItAndThePerson()
    {
        Assert.False(MarkOverrides.TryRead("Ada=a\u0007b", out var own, out var problem));

        Assert.Empty(own);
        Assert.StartsWith("--mark-for cannot use 'a\u0007b' for Ada: ", problem);
    }

    [Fact]
    public void TryRead_WithoutAnEquals_SaysWhatIsNeeded()
    {
        Assert.False(MarkOverrides.TryRead("Ada", out _, out var problem));

        Assert.Contains("name=mark", problem);
    }

    [Fact]
    public void TryRead_ForAnotherOption_NamesThatOptionAndNounInProblems()
    {
        Assert.False(MarkOverrides.TryRead("Ada", "--tag-for", "tag", out _, out var problem));

        Assert.Contains("--tag-for", problem);
        Assert.Contains("name=tag", problem);
    }

    [Fact]
    public void TryRead_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => MarkOverrides.TryRead(null!, out _, out _));
}
