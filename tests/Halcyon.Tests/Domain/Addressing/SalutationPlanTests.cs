using Halcyon.Domain;
using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class SalutationPlanTests
{
    private static readonly Salutation Hello = new("Hello");
    private static readonly Salutation Bonjour = new("Bonjour");
    private static readonly Salutation Hallo = new("Hallo");

    private static SalutationPlan Plan(params (string Name, Salutation Salutation)[] own) =>
        new(Hello, own.Select(pair => KeyValuePair.Create(pair.Name, pair.Salutation)));

    [Fact]
    public void For_GivesAPersonTheirOwnSalutationIgnoringCase() =>
        Assert.Equal(Bonjour, Plan(("ada", Bonjour)).For(new Recipient("ADA")));

    [Fact]
    public void For_GivesEveryoneElseTheDefault() =>
        Assert.Equal(Hello, Plan(("Ada", Bonjour)).For(new Recipient("Grace")));

    [Fact]
    public void For_LaterEntriesForTheSameNameWin() =>
        Assert.Equal(Hallo, Plan(("Ada", Bonjour), ("ADA", Hallo)).For(new Recipient("Ada")));

    [Fact]
    public void Greet_PairsEachRecipientWithTheirSalutationInOrder()
    {
        var greetings = Plan(("Grace", Hallo)).Greet([new Recipient("Ada"), new Recipient("Grace")]);

        Assert.Equal([Greeting.Of(Hello, new Recipient("Ada")), Greeting.Of(Hallo, new Recipient("Grace"))], greetings);
    }

    [Fact]
    public void HasOwnSalutations_SaysWhetherAnyoneHasOne()
    {
        Assert.False(Plan().HasOwnSalutations);
        Assert.True(Plan(("Ada", Bonjour)).HasOwnSalutations);
    }

    [Fact]
    public void Unmatched_ListsPeopleWhoAreNotGreeted() =>
        Assert.Equal(["Zed"], Plan(("Ada", Bonjour), ("Zed", Hallo)).Unmatched([new Recipient("ada"), new Recipient("Grace")]));

    [Fact]
    public void Unmatched_IsEmptyWhenEveryoneIsGreeted() =>
        Assert.Empty(Plan(("Ada", Bonjour)).Unmatched([new Recipient("Ada")]));

    [Fact]
    public void Constructor_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => new SalutationPlan(null!, []));
        Assert.Throws<ArgumentNullException>(() => new SalutationPlan(Hello, null!));
    }

    [Fact]
    public void For_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => Plan().For(null!));

    [Fact]
    public void Greet_WithACycle_HandsOutSalutationsInTurnAndStartsOver()
    {
        var plan = new SalutationPlan(Salutation.Hello, [], [new Salutation("Hola"), new Salutation("Ciao")]);
        var greetings = plan.Greet([new Recipient("A"), new Recipient("B"), new Recipient("C")]);
        Assert.Equal(["Hola", "Ciao", "Hola"], greetings.Select(greeting => greeting.Salutation.ToString()));
        Assert.True(plan.Cycles);
    }

    [Fact]
    public void Greet_WithACycle_SkipsPeopleWithTheirOwnSalutationWithoutUsingUpATurn()
    {
        var plan = new SalutationPlan(Salutation.Hello, [KeyValuePair.Create("B", new Salutation("Yo"))], [new Salutation("Hola"), new Salutation("Ciao")]);
        var greetings = plan.Greet([new Recipient("A"), new Recipient("B"), new Recipient("C")]);
        Assert.Equal(["Hola", "Yo", "Ciao"], greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Greet_WithoutACycle_UsesTheFallbackAndDoesNotCycle()
    {
        var plan = new SalutationPlan(Salutation.Hello, [], null);
        Assert.False(plan.Cycles);
        Assert.Equal(["Hello", "Hello"], plan.Greet([new Recipient("A"), new Recipient("B")]).Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Constructor_RefusesACycleHoldingNull() =>
        Assert.Throws<ArgumentNullException>(() => new SalutationPlan(Salutation.Hello, [], [null!]));

    [Fact]
    public void For_WithAPattern_GreetsEveryoneItMatches()
    {
        var plan = new SalutationPlan(Salutation.Hello, [KeyValuePair.Create("A*", new Salutation("Ahoy"))]);
        Assert.Equal(["Ahoy", "Hello", "Ahoy"], plan.Greet([new Recipient("Ada"), new Recipient("Bea"), new Recipient("Al")]).Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void For_WhenSeveralEntriesMatch_TheLaterOneWins()
    {
        var plan = new SalutationPlan(Salutation.Hello, [KeyValuePair.Create("A*", new Salutation("Ahoy")), KeyValuePair.Create("Ada", new Salutation("Yo"))]);
        Assert.Equal(["Yo", "Ahoy"], plan.Greet([new Recipient("Ada"), new Recipient("Al")]).Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Unmatched_ListsPatternsThatMatchNobody()
    {
        var plan = new SalutationPlan(Salutation.Hello, [KeyValuePair.Create("A*", new Salutation("Ahoy")), KeyValuePair.Create("Z*", new Salutation("Yo"))]);
        Assert.Equal(["Z*"], plan.Unmatched([new Recipient("Ada")]));
    }
}
