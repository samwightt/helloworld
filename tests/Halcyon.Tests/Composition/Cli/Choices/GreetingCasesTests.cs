using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Hosting;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class GreetingCasesTests
{
    [Fact]
    public void TheTable_OffersSpacedCase()
    {
        Assert.True(GreetingCases.TryFind("spaced", out var rule));
        Assert.Equal("H e l l o   W", rule("Hello W"));
        Assert.Equal("é a", rule("éa"));
        Assert.Equal("", rule(""));
    }

    [Fact]
    public void TheTable_OffersDotCase()
    {
        Assert.True(GreetingCases.TryFind("dot", out var rule));
        Assert.Equal("good.morning", rule("Good  Morning"));
    }

    [Fact]
    public void TheTable_OffersFlatCase()
    {
        Assert.True(GreetingCases.TryFind("flat", out var rule));
        Assert.Equal("goodmorning", rule("Good  Morning"));
        Assert.Equal("", rule(""));
    }

    [Fact]
    public void TheTable_OffersCobolCase()
    {
        Assert.True(GreetingCases.TryFind("cobol", out var rule));
        Assert.Equal("GOOD-MORNING", rule("good  morning"));
        Assert.Equal("", rule(""));
    }

    [Fact]
    public void TheTable_OffersPascalSnakeCase()
    {
        Assert.True(GreetingCases.TryFind("pascal-snake", out var rule));
        Assert.Equal("Good_Morning", rule("good  MORNING"));
        Assert.Equal("", rule(""));
    }

    [Fact]
    public void TheTable_OffersUpperDotCase()
    {
        Assert.True(GreetingCases.TryFind("upper-dot", out var rule));
        Assert.Equal("GOOD.MORNING", rule("good  morning"));
        Assert.Equal("", rule(""));
    }

    [Fact]
    public void TheTable_OffersColonCase()
    {
        Assert.True(GreetingCases.TryFind("colon", out var rule));
        Assert.Equal("good:morning", rule("Good  MORNING"));
        Assert.Equal("", rule(""));
    }

    [Fact]
    public void TheTable_OffersPipeCase()
    {
        Assert.True(GreetingCases.TryFind("pipe", out var rule));
        Assert.Equal("good|morning", rule("Good  MORNING"));
        Assert.Equal("", rule(""));
    }

    [Fact]
    public void TheTable_OffersSlashCase()
    {
        Assert.True(GreetingCases.TryFind("slash", out var rule));
        Assert.Equal("good/morning", rule("Good  Morning"));
        Assert.Equal("", rule(""));
    }

    [Fact]
    public void TheTable_OffersConstantCase()
    {
        Assert.True(GreetingCases.TryFind("constant", out var rule));
        Assert.Equal("GOOD_MORNING", rule("good  morning"));
    }

    [Fact]
    public void TheTable_OffersTrainCase()
    {
        Assert.True(GreetingCases.TryFind("train", out var rule));
        Assert.Equal("Good-Morning", rule("good morning"));
    }

    [Fact]
    public void EveryListedName_HasARule()
    {
        foreach (var name in GreetingCases.Names)
        {
            Assert.True(GreetingCases.TryFind(name, out _), name);
        }
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(GreetingCases.TryFind("bogus", out _));

    [Fact]
    public void TryFind_RejectsNull() =>
        Assert.Equal("name", Assert.Throws<ArgumentNullException>(() => GreetingCases.TryFind(null!, out _)).ParamName);
}
