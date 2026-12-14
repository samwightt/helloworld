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
}
