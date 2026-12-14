using Halcyon.Domain.Addressing;
using Halcyon.Domain.Text.Casing;

namespace Halcyon.Tests.Domain.Addressing;

public class NameCasingTests
{
    private static readonly NameCasing Casing = new(
        LetterCases.Lower,
        [KeyValuePair.Create<string, Func<string, string>>("Ada", LetterCases.Upper)]);

    [Fact]
    public void Apply_UsesAPersonsOwnRuleIgnoringCase() =>
        Assert.Equal("ADA", Casing.Apply("aDa"));

    [Fact]
    public void Apply_UsesTheDefaultRuleForEveryoneElse() =>
        Assert.Equal("grace", Casing.Apply("GRACE"));

    [Fact]
    public void Apply_IgnoresSurroundingSpaceWhenMatching() =>
        Assert.Equal(" ADA ", Casing.Apply(" Ada "));

    [Fact]
    public void ApplyAll_WithoutACycle_UsesTheFallbackForEveryoneWithoutTheirOwnRule() =>
        Assert.Equal(["ADA", "grace", "linus"], Casing.ApplyAll(["Ada", "Grace", "LINUS"]));

    [Fact]
    public void ApplyAll_HandsTheCycleOutInTurnAndOwnRulesSkipATurn()
    {
        var casing = new NameCasing(
            LetterCases.Lower,
            [KeyValuePair.Create<string, Func<string, string>>("Ada", LetterCases.Swap)],
            [LetterCases.Upper, LetterCases.Title]);

        Assert.True(casing.Cycles);
        Assert.Equal(["aDA", "GRACE", "Linus", "KEN"], casing.ApplyAll(["Ada", "grace", "linus", "ken"]));
    }

    [Fact]
    public void Cycles_IsFalseWithoutACycle() =>
        Assert.False(Casing.Cycles);

    [Fact]
    public void ApplyAll_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => Casing.ApplyAll(null!));

    [Fact]
    public void HasOwnRules_SaysWhetherAnyoneHasOne()
    {
        Assert.True(Casing.HasOwnRules);
        Assert.False(new NameCasing(LetterCases.Lower, []).HasOwnRules);
    }

    [Fact]
    public void Unmatched_ListsPeopleNotBeingGreeted()
    {
        var casing = new NameCasing(LetterCases.Lower, [KeyValuePair.Create<string, Func<string, string>>("Ada", LetterCases.Upper), KeyValuePair.Create<string, Func<string, string>>("Bob", LetterCases.Upper)]);
        Assert.Equal(["Bob"], casing.Unmatched(["ada", "Grace"]));
        Assert.Empty(casing.Unmatched(["ADA", "bob"]));
    }

    [Fact]
    public void LaterEntriesForTheSamePersonWin()
    {
        var casing = new NameCasing(LetterCases.Lower, [KeyValuePair.Create<string, Func<string, string>>("Ada", LetterCases.Upper), KeyValuePair.Create<string, Func<string, string>>("ada", LetterCases.Reverse)]);
        Assert.Equal("adA", casing.Apply("Ada"));
    }

    [Fact]
    public void Members_RejectNulls()
    {
        Assert.Throws<ArgumentNullException>(() => new NameCasing(null!, []));
        Assert.Throws<ArgumentNullException>(() => new NameCasing(LetterCases.Lower, null!));
        Assert.Throws<ArgumentNullException>(() => new NameCasing(LetterCases.Lower, [KeyValuePair.Create<string, Func<string, string>>("Ada", null!)]));
        Assert.Throws<ArgumentNullException>(() => Casing.Apply(null!));
        Assert.Throws<ArgumentNullException>(() => Casing.Unmatched(null!));
    }

    [Fact]
    public void Apply_WithAPattern_UsesItsRuleForEveryoneItMatches()
    {
        var casing = new NameCasing(LetterCases.Lower, [KeyValuePair.Create<string, Func<string, string>>("*a", LetterCases.Upper)]);
        Assert.Equal("ADA", casing.Apply("Ada"));
        Assert.Equal("linus", casing.Apply("Linus"));
        Assert.Equal(["Z*"], new NameCasing(LetterCases.Lower, [KeyValuePair.Create<string, Func<string, string>>("Z*", LetterCases.Upper)]).Unmatched(["Ada"]));
    }
}
