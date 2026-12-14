using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class NameStepsTests
{
    private static string[] Apply(INameStep step, params string[] names) => step.Apply(names).ToArray();

    [Fact]
    public void Unique_KeepsTheFirstSpellingIgnoringCase() =>
        Assert.Equal(["Ada", "bo"], Apply(NameSteps.Unique("u"), "Ada", "bo", "ADA", "Bo"));

    [Fact]
    public void Only_AndExclude_FilterIgnoringCase()
    {
        Assert.Equal(["Ada"], Apply(NameSteps.Only("o", ["ADA"]), "Ada", "Bo"));
        Assert.Equal(["Bo"], Apply(NameSteps.Exclude("e", ["ada"]), "Ada", "Bo"));
    }

    [Fact]
    public void Only_AndExclude_AcceptPatterns()
    {
        Assert.Equal(["Ada", "Al"], Apply(NameSteps.Only("o", ["A*"]), "Ada", "Bo", "Al"));
        Assert.Equal(["Bo"], Apply(NameSteps.Exclude("e", ["a*", "*z"]), "Ada", "Bo", "Al", "Liz"));
    }

    [Fact]
    public void Rename_AcceptsPatternsAndTheLastMatchingPairWins() =>
        Assert.Equal(["Robin", "Robert", "Ada"], Apply(NameSteps.Rename("r", [("Rob*", "Robin"), ("Robert", "Robert")]), "Rob", "Robert", "Ada"));

    [Fact]
    public void Rename_SwapsNamesIgnoringCaseAndTheLastPairWins() =>
        Assert.Equal(["Robert", "Ada"], Apply(NameSteps.Rename("r", [("bob", "Rob"), ("BOB", "Robert")]), "Bob", "Ada"));

    [Fact]
    public void NotStartingWithAndNotEndingWith_DropMatchesIgnoringCase()
    {
        Assert.Equal(["Bo", "Ada"], Apply(NameSteps.NotStartingWith("s", "GR"), "Grace", "Bo", "Ada"));
        Assert.Equal(["Bo", "Grace"], Apply(NameSteps.NotEndingWith("e", "DA"), "Ada", "Bo", "Grace"));
    }

    [Fact]
    public void AsciiOnly_KeepsOnlyNamesOfPlainAsciiCharacters() =>
        Assert.Equal(["Ada", "a b-c"], Apply(NameSteps.AsciiOnly("a"), "Ada", "Jos\u00e9", "a b-c", "x\U0001F600"));

    [Fact]
    public void NotContaining_DropsNamesWithTheTextIgnoringCase() =>
        Assert.Equal(["Bo"], Apply(NameSteps.NotContaining("n", "AN"), "Ana", "Bo", "Grant"));

    [Fact]
    public void InitialIn_MatchesTheFirstLetterIgnoringCase() =>
        Assert.Equal(["Ada", "eve"], Apply(NameSteps.InitialIn("i", "AE"), "Ada", "Bob", "eve", "Dae"));

    [Fact]
    public void MinAndMaxWords_CountWordsIgnoringExtraSpaces()
    {
        Assert.Equal(["Ada Lovelace", "  Grace   Brewster  Hopper"], Apply(NameSteps.MinWords("w", 2), "Ada", "Ada Lovelace", "  Grace   Brewster  Hopper"));
        Assert.Equal(["Ada", "Ada Lovelace"], Apply(NameSteps.MaxWords("w", 2), "Ada", "Ada Lovelace", "Grace Brewster Hopper"));
    }

    [Fact]
    public void MinAndMaxLength_CountVisibleCharacters()
    {
        Assert.Equal(["éé"], Apply(NameSteps.MinLength("m", 2), "é", "éé"));
        Assert.Equal(["é"], Apply(NameSteps.MaxLength("m", 1), "é", "éé"));
    }

    [Fact]
    public void TextFilters_IgnoreCase()
    {
        Assert.Equal(["Grace"], Apply(NameSteps.Containing("c", "RAC"), "Ada", "Grace"));
        Assert.Equal(["Grace"], Apply(NameSteps.StartingWith("s", "gr"), "Ada", "Grace"));
        Assert.Equal(["Grace"], Apply(NameSteps.EndingWith("e", "CE"), "Ada", "Grace"));
    }

    [Fact]
    public void Filters_MustLeaveSomeone_ButReshapesNeedNot()
    {
        Assert.True(NameSteps.Only("o", ["x"]).MustLeaveSomeone);
        Assert.True(NameSteps.Skip("s", 1).MustLeaveSomeone);
        Assert.False(NameSteps.Unique("u").MustLeaveSomeone);
        Assert.False(NameSteps.Titled("t", "Dr").MustLeaveSomeone);
    }

    [Fact]
    public void PositionSteps_PickByPosition()
    {
        var names = new[] { "a", "b", "c", "d", "e" };

        Assert.Equal(["c", "d", "e"], Apply(NameSteps.Skip("s", 2), names));
        Assert.Equal(["a", "c", "e"], Apply(NameSteps.Every("e", 2), names));
        Assert.Equal(["a", "b"], Apply(NameSteps.First("f", 2), names));
        Assert.Equal(["d", "e"], Apply(NameSteps.Last("l", 2), names));
    }

    [Fact]
    public void Ordered_AppliesTheOrdering() =>
        Assert.Equal(["b", "a"], Apply(NameSteps.Ordered("o", NameOrders.Reversed), "a", "b"));

    [Fact]
    public void Shuffle_IsRepeatableForASeedAndKeepsEveryName()
    {
        var names = new[] { "a", "b", "c", "d", "e", "f", "g", "h" };

        Assert.Equal(Apply(NameSteps.Shuffle("s", 5), names), Apply(NameSteps.Shuffle("s", 5), names));
        Assert.Equal(names, Apply(NameSteps.Shuffle("s", 5), names).Order());
    }

    [Fact]
    public void WordSteps_ReduceNames()
    {
        Assert.Equal(["Ada"], Apply(NameSteps.FirstWords("f"), "Ada Lovelace"));
        Assert.Equal(["Lovelace"], Apply(NameSteps.LastWords("l"), "Ada Lovelace"));
        Assert.Equal(["A.L."], Apply(NameSteps.Initials("i"), "Ada Lovelace"));
        Assert.Equal(["Jose"], Apply(NameSteps.Unaccented("u"), "Jos\u00e9"));
        Assert.Equal(["Lovelace, Ada"], Apply(NameSteps.SurnameFirst("s"), "Ada Lovelace"));
        Assert.Equal(["Ada Lovelace"], Apply(NameSteps.Tidied("t"), "Ada   Lovelace"));
        Assert.Equal(["A", "B"], Apply(NameSteps.SkipLast("s", 1), "A", "B", "C"));
        Assert.True(NameSteps.SkipLast("s", 1).MustLeaveSomeone);
    }

    [Fact]
    public void Truncating_CutsAtVisibleCharactersAndMarksIt()
    {
        Assert.Equal(["Gra..."], Apply(NameSteps.Truncating("t", 3), "Grace"));
        Assert.Equal(["Ada"], Apply(NameSteps.Truncating("t", 3), "Ada"));
        Assert.Equal(["éé..."], Apply(NameSteps.Truncating("t", 2), "ééé"));
    }

    [Fact]
    public void Titled_PutsTheTitleInFront() =>
        Assert.Equal(["Dr Ada"], Apply(NameSteps.Titled("t", "Dr"), "Ada"));

    [Fact]
    public void Steps_KeepTheirLabel() =>
        Assert.Equal("--only", NameSteps.Only("--only", ["x"]).Label);
}
