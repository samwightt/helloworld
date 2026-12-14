using Halcyon.Domain.Addressing;

namespace Halcyon.Tests.Domain.Addressing;

public class NameGroupingTests
{
    private static readonly string[] Names = ["Ada", "Grace", "alan", "Linus", "Anna"];

    [Fact]
    public void Together_PutsEveryoneOnOneLine() =>
        Assert.Equal([Names], NameGrouping.Together.Partition(Names));

    [Fact]
    public void Each_PutsEveryoneOnALineOfTheirOwn() =>
        Assert.Equal(Names.Select(name => new[] { name }), NameGrouping.Each.Partition(Names));

    [Fact]
    public void ByInitial_PutsNamesWithTheSameFirstLetterTogetherIgnoringCase() =>
        Assert.Equal([["Ada", "alan", "Anna"], ["Grace"], ["Linus"]], NameGrouping.ByInitial.Partition(Names));

    [Fact]
    public void ByInitial_KeepsAnAccentedLetterWhole() =>
        Assert.Equal([["éa", "éb"], ["ea"]], NameGrouping.ByInitial.Partition(["éa", "ea", "éb"]).Select(line => line.ToArray()));

    [Fact]
    public void BySurname_PutsPeopleWhoShareTheLastWordTogetherInOrderOfFirstAppearance() =>
        Assert.Equal([["Ada Lovelace", "Bo LOVELACE"], ["Grace Hopper"], ["Zed"]], NameGrouping.BySurname.Partition(["Ada Lovelace", "Grace Hopper", "Zed", "Bo LOVELACE"]).Select(line => line.ToArray()));

    [Fact]
    public void PerLine_PutsAFewNamesOnEachLineWithTheLeftoversLast() =>
        Assert.Equal([["Ada", "Grace"], ["alan", "Linus"], ["Anna"]], NameGrouping.PerLine(2).Partition(Names).Select(line => line.ToArray()));

    [Fact]
    public void PerLine_OfOne_IsEachPerson()
    {
        Assert.True(NameGrouping.PerLine(1).EachPerson);
        Assert.False(NameGrouping.PerLine(2).EachPerson);
    }

    [Fact]
    public void PerLine_RejectsLessThanOne() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NameGrouping.PerLine(0));

    [Fact]
    public void OnlyEach_IsEachPerson()
    {
        Assert.True(NameGrouping.Each.EachPerson);
        Assert.False(NameGrouping.Together.EachPerson);
        Assert.False(NameGrouping.ByInitial.EachPerson);
        Assert.False(NameGrouping.BySurname.EachPerson);
    }

    [Fact]
    public void OnlyTogether_IsTheDefaultOthersMayRefine()
    {
        Assert.True(NameGrouping.Together.IsTogether);
        Assert.False(NameGrouping.Each.IsTogether);
        Assert.False(NameGrouping.PerLine(3).IsTogether);
    }

    [Fact]
    public void Names_SayWhatTheyAre() =>
        Assert.Equal(["together", "each", "initial", "surname", "2 per line"], new[] { NameGrouping.Together, NameGrouping.Each, NameGrouping.ByInitial, NameGrouping.BySurname, NameGrouping.PerLine(2) }.Select(grouping => grouping.Name));

    [Fact]
    public void Partition_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => NameGrouping.Together.Partition(null!));
}
