using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Hosting;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class NamedTableTests
{
    private static NamedTable<int> Sample() => new(("one", 1), ("two", 2), ("three", 3));

    [Fact]
    public void Names_AreInTheOrderGiven() =>
        Assert.Equal(["one", "two", "three"], Sample().Names);

    [Theory]
    [InlineData("two", 2)]
    [InlineData("TWO", 2)]
    [InlineData("Three", 3)]
    public void TryFind_FindsANameInAnyCase(string name, int expected)
    {
        Assert.True(Sample().TryFind(name, out var value));
        Assert.Equal(expected, value);
    }

    [Fact]
    public void TryFind_RefusesAnUnknownName() =>
        Assert.False(Sample().TryFind("four", out _));

    [Fact]
    public void TryFind_RejectsNull() =>
        Assert.Equal("name", Assert.Throws<ArgumentNullException>(() => Sample().TryFind(null!, out _)).ParamName);

    [Fact]
    public void Constructor_RejectsNullEntries() =>
        Assert.Equal("entries", Assert.Throws<ArgumentNullException>(() => new NamedTable<int>(null!)).ParamName);

    [Fact]
    public void Constructor_RejectsADuplicateNameIgnoringCase()
    {
        var failure = Assert.Throws<ArgumentException>(() => new NamedTable<int>(("a", 1), ("A", 2)));

        Assert.Contains("'A' appears more than once", failure.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_RejectsABlankName(string name) =>
        Assert.Throws<ArgumentException>(() => new NamedTable<int>((name, 1)));

    [Fact]
    public void AnEmptyTable_HasNoNames() =>
        Assert.Empty(new NamedTable<int>().Names);
}
