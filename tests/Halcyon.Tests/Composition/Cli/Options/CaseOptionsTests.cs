using Halcyon.Composition.Cli.Options;

namespace Halcyon.Tests.Composition.Cli.Options;

public class CaseOptionsTests
{
    private static bool Read(out CaseRules rules, out string? problem, params (string Option, string Value)[] given) =>
        CaseOptions.TryRead(given.ToDictionary(pair => pair.Option, pair => pair.Value), out rules, out problem);

    [Fact]
    public void TryRead_WithNothingGiven_LeavesTextAsTyped()
    {
        Assert.True(Read(out var rules, out var problem));
        Assert.Null(problem);
        Assert.Equal("Hi Ada", rules.Whole("Hi Ada"));
        Assert.Equal("Hi Ada", rules.Name("Hi Ada"));
        Assert.Equal("Hi Ada", rules.Opening("Hi Ada"));
    }

    [Fact]
    public void TryRead_ReadsEachRule()
    {
        Assert.True(Read(out var rules, out _, ("--case", "reverse"), ("--name-case", "upper"), ("--salutation-case", "lower")));
        Assert.Equal("cba", rules.Whole("abc"));
        Assert.Equal("ABC", rules.Name("abc"));
        Assert.Equal("abc", rules.Salutation("ABC"));
    }

    [Fact]
    public void Opening_AppliesTheSalutationRuleThenTheWholeRule()
    {
        Assert.True(Read(out var rules, out _, ("--case", "reverse"), ("--salutation-case", "upper")));
        Assert.Equal("CBA", rules.Opening("abc"));
    }

    [Theory]
    [InlineData("--case", "Unknown case 'bogus'. Choose one of: ")]
    [InlineData("--name-case", "Unknown case 'bogus' for --name-case. Choose one of: ")]
    [InlineData("--salutation-case", "Unknown case 'bogus' for --salutation-case. Choose one of: ")]
    public void TryRead_RefusesAnUnknownCase(string option, string start)
    {
        Assert.False(Read(out _, out var problem, (option, "bogus")));
        Assert.StartsWith(start, problem);
    }

    [Fact]
    public void Methods_RejectNulls()
    {
        Assert.Throws<ArgumentNullException>(() => CaseOptions.TryRead(null!, out _, out _));
        Assert.True(Read(out var rules, out _));
        Assert.Throws<ArgumentNullException>(() => rules.Opening(null!));
    }
}
