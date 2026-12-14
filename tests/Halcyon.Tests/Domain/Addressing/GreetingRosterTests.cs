using Halcyon.Domain;
using Halcyon.Domain.Addressing;
using Halcyon.Domain.Text.Casing;

namespace Halcyon.Tests.Domain.Addressing;

public class GreetingRosterTests
{
    private static readonly Func<string, string> AsTyped = text => text;

    private static GreetingRoster Roster(NameGrouping grouping, NameCasing? casing = null, Func<string, string>? whole = null, params string[] names) =>
        GreetingRoster.Of(names, grouping, "and", false, casing ?? new NameCasing(AsTyped, []), whole ?? AsTyped);

    [Fact]
    public void Of_PhrasesTheNamesTogether()
    {
        var roster = Roster(NameGrouping.Together, null, null, "Ada", "Grace", "Linus");
        Assert.Equal(["Ada, Grace and Linus"], roster.Phrases);
        Assert.Equal(["Ada, Grace and Linus"], roster.Recipients.Select(recipient => recipient.ToString()));
    }

    [Fact]
    public void Of_WritesEachPersonInTheirCaseThenTheWholeCase()
    {
        var casing = new NameCasing(LetterCases.Lower, [KeyValuePair.Create<string, Func<string, string>>("Ada", LetterCases.Upper)]);
        var roster = Roster(NameGrouping.Each, casing, LetterCases.Reverse, "Ada", "Grace");
        Assert.Equal(["ADA", "ecarg"], roster.Recipients.Select(recipient => recipient.ToString()));
        Assert.Equal(["Ada", "Grace"], roster.Phrases);
    }

    [Fact]
    public void AbsentFromCasing_NamesAPersonNotGreeted()
    {
        var casing = new NameCasing(AsTyped, [KeyValuePair.Create<string, Func<string, string>>("Bob", LetterCases.Upper)]);
        Assert.Equal("Bob", Roster(NameGrouping.Each, casing, null, "Ada").AbsentFromCasing());
        Assert.Null(Roster(NameGrouping.Each, casing, null, "bob").AbsentFromCasing());
    }

    [Fact]
    public void AbsentFromSalutations_NamesAPersonNotGreeted()
    {
        var roster = Roster(NameGrouping.Each, null, null, "Ada");
        Assert.Equal("Bob", roster.AbsentFromSalutations(Salutation.Hello, [KeyValuePair.Create("Bob", new Salutation("Hi"))]));
        Assert.Null(roster.AbsentFromSalutations(Salutation.Hello, [KeyValuePair.Create("ada", new Salutation("Hi"))]));
    }

    [Fact]
    public void Greet_UsesThePlan()
    {
        var roster = Roster(NameGrouping.Each, null, null, "Ada", "Grace");
        var greetings = roster.Greet(new SalutationPlan(Salutation.Hello, [KeyValuePair.Create("Grace", new Salutation("Ahoy"))]));
        Assert.Equal(["Hello", "Ahoy"], greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Members_RejectNulls()
    {
        var casing = new NameCasing(AsTyped, []);
        Assert.Throws<ArgumentNullException>(() => GreetingRoster.Of(null!, NameGrouping.Each, "and", false, casing, AsTyped));
        Assert.Throws<ArgumentNullException>(() => GreetingRoster.Of(["a"], null!, "and", false, casing, AsTyped));
        Assert.Throws<ArgumentNullException>(() => GreetingRoster.Of(["a"], NameGrouping.Each, null!, false, casing, AsTyped));
        Assert.Throws<ArgumentNullException>(() => GreetingRoster.Of(["a"], NameGrouping.Each, "and", false, null!, AsTyped));
        Assert.Throws<ArgumentNullException>(() => GreetingRoster.Of(["a"], NameGrouping.Each, "and", false, casing, null!));
        Assert.Throws<ArgumentNullException>(() => Roster(NameGrouping.Each, null, null, "a").Greet(null!));
    }

    [Fact]
    public void Greet_WithAnEcho_SaysEachGreetingThatManyTimesInARow()
    {
        var roster = Roster(NameGrouping.Each, null, null, "Ada", "Grace");
        var greetings = roster.Greet(new SalutationPlan(Salutation.Hello, []), 2);
        Assert.Equal(["Ada", "Ada", "Grace", "Grace"], greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Greet_RefusesAnEchoBelowOne() =>
        Assert.Equal("echo", Assert.Throws<ArgumentOutOfRangeException>(() => Roster(NameGrouping.Each, null, null, "Ada").Greet(new SalutationPlan(Salutation.Hello, []), 0)).ParamName);

    [Fact]
    public void Greet_WithEchoFor_GivesThosePeopleACountOfTheirOwn()
    {
        var roster = Roster(NameGrouping.Each, null, null, "Ada", "Al", "Grace");
        var greetings = roster.Greet(new SalutationPlan(Salutation.Hello, []), 1, [KeyValuePair.Create("A*", 2), KeyValuePair.Create("Al", 3)]);
        Assert.Equal(["Ada", "Ada", "Al", "Al", "Al", "Grace"], greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Greet_RefusesAnEchoForBelowOne() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Roster(NameGrouping.Each, null, null, "Ada").Greet(new SalutationPlan(Salutation.Hello, []), 1, [KeyValuePair.Create("Ada", 0)]));

    [Fact]
    public void Absent_NamesTheFirstPatternPickingOutNobody()
    {
        var roster = Roster(NameGrouping.Each, null, null, "Ada", "Grace");
        Assert.Equal("Z*", roster.Absent(["A*", "Z*", "Bob"]));
        Assert.Null(roster.Absent(["A*", "grace"]));
        Assert.Throws<ArgumentNullException>(() => roster.Absent(null!));
    }

    [Fact]
    public void Greet_WithTitles_PutsThemBeforeTheirPeoplesNamesAfterTheCaseRules()
    {
        var casing = new NameCasing(LetterCases.Lower, []);
        var roster = GreetingRoster.Of(["Ada", "Grace", "Al"], NameGrouping.Each, "and", false, casing, LetterCases.Upper, [KeyValuePair.Create("A*", "Dr"), KeyValuePair.Create("Al", "Mr")]);
        var greetings = roster.Greet(new SalutationPlan(Salutation.Hello, [KeyValuePair.Create("Ada", new Salutation("Hi"))]));
        Assert.Equal(["DR ADA", "GRACE", "MR AL"], greetings.Select(greeting => greeting.Recipient.ToString()));
        Assert.Equal("Hi", greetings[0].Salutation.ToString());
        Assert.Null(roster.AbsentFromTitles());
    }

    [Fact]
    public void Greet_WithATitleCycle_HandsTitlesOutInTurnAndOwnTitlesSkipATurn()
    {
        var roster = GreetingRoster.Of(["Ada", "Grace", "Linus", "Ken"], NameGrouping.Each, "and", false, new NameCasing(AsTyped, []), AsTyped, [KeyValuePair.Create("Grace", "Sir")], ["Dr", "Prof"]);
        var greetings = roster.Greet(new SalutationPlan(Salutation.Hello, []));
        Assert.Equal(["Dr Ada", "Sir Grace", "Prof Linus", "Dr Ken"], greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Greet_WithAnEchoCycle_HandsCountsOutInTurnAndEchoForSkipsATurn()
    {
        var roster = GreetingRoster.Of(["A", "B", "C", "D"], NameGrouping.Each, "and", false, new NameCasing(AsTyped, []), AsTyped);
        var greetings = roster.Greet(new SalutationPlan(Salutation.Hello, []), 1, [KeyValuePair.Create("B", 1)], [2, 3]);
        Assert.Equal(["A", "A", "B", "C", "C", "C", "D", "D"], greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Greet_WithABadEchoCycle_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Roster(NameGrouping.Each, null, null, "a").Greet(new SalutationPlan(Salutation.Hello, []), 1, null, [0]));

    [Fact]
    public void AbsentFromTitles_NamesATitleNobodyGreetedHas()
    {
        var roster = GreetingRoster.Of(["Ada"], NameGrouping.Each, "and", false, new NameCasing(AsTyped, []), AsTyped, [KeyValuePair.Create("Z*", "Dr")]);
        Assert.Equal("Z*", roster.AbsentFromTitles());
    }
}
