using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class PersonalRulesTests
{
    private static PersonalRules<int> Rules(params (string Who, int Value)[] entries) =>
        new(entries.Select(entry => KeyValuePair.Create(entry.Who, entry.Value)));

    [Fact]
    public void TryFind_ReturnsTheLastMatchingEntry()
    {
        var rules = Rules(("A*", 1), ("Ada", 2), ("*", 3));
        Assert.True(rules.TryFind("Ada", out var value));
        Assert.Equal(3, value);
        Assert.True(Rules(("A*", 1), ("Ada", 2)).TryFind("ada", out value));
        Assert.Equal(2, value);
    }

    [Fact]
    public void TryFind_RefusesAPersonNoEntryMatches()
    {
        Assert.False(Rules(("A*", 1)).TryFind("Bo", out var value));
        Assert.Equal(0, value);
    }

    [Fact]
    public void Unmatched_ListsEachEntryPickingOutNobodyOnceInOrder() =>
        Assert.Equal(["Z*", "Bob"], Rules(("A*", 1), ("Z*", 1), ("Bob", 1), ("z*", 2)).Unmatched(["Ada", "Eve"]));

    [Fact]
    public void IsEmpty_SaysWhetherThereAreEntries()
    {
        Assert.True(Rules().IsEmpty);
        Assert.False(Rules(("A", 1)).IsEmpty);
    }

    [Fact]
    public void Members_RejectNullAndBlank()
    {
        Assert.Throws<ArgumentNullException>(() => new PersonalRules<int>(null!));
        Assert.Throws<ArgumentException>(() => Rules((" ", 1)));
        Assert.Throws<ArgumentNullException>(() => Rules().TryFind(null!, out _));
        Assert.Throws<ArgumentNullException>(() => Rules().Unmatched(null!));
    }
}
