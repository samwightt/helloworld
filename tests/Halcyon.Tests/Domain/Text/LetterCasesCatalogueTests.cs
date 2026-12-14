using Halcyon.Domain.Text.Casing;

namespace Halcyon.Tests.Domain.Text;

public class LetterCasesCatalogueTests
{
    [Fact]
    public void EveryListedName_HasARule()
    {
        foreach (var name in LetterCases.Names)
        {
            Assert.True(LetterCases.TryFind(name, out _), name);
        }
    }

    [Fact]
    public void TryFind_IgnoresCaseAndReturnsTheRule()
    {
        Assert.True(LetterCases.TryFind("UPPER", out var rule));
        Assert.Equal("ADA", rule("ada"));
    }

    [Fact]
    public void TryFind_RefusesAnUnknownNameAndNull()
    {
        Assert.False(LetterCases.TryFind("bogus", out var rule));
        Assert.Equal("x", rule("x"));
        Assert.Throws<ArgumentNullException>(() => LetterCases.TryFind(null!, out _));
    }

    [Fact]
    public void Names_AreDistinctAndStartWithUpper()
    {
        Assert.Equal("upper", LetterCases.Names[0]);
        Assert.Equal(LetterCases.Names.Count, LetterCases.Names.Distinct().Count());
    }
}
