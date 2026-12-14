using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Tests.Composition.Cli.Choices;

public class ListingTopicsTests
{
    private static ListingTopics Topics() => new(["--a", "--b"], ["--c"]);

    [Fact]
    public void Names_ListTheTopicsInOrder() =>
        Assert.Equal(
            ["styles", "cases", "languages", "times", "days", "groups", "orders", "alignments", "output-modes", "numberings", "formats", "options", "timestamps", "variables", "placeholders", "modifiers", "codes", "round-orders", "per-person"],
            Topics().Names);

    [Fact]
    public void TryFind_GivesTheOptionsAndPerPersonListsThatWereSupplied()
    {
        var topics = Topics();

        Assert.True(topics.TryFind("OPTIONS", out var options));
        Assert.Equal(["--a", "--b"], options);
        Assert.True(topics.TryFind("per-person", out var perPerson));
        Assert.Equal(["--c"], perPerson);
    }

    [Fact]
    public void TryFind_DelegatesToTheChoiceTables()
    {
        Assert.True(Topics().TryFind("round-orders", out var orders));
        Assert.Equal(["same", "rotate", "alternate"], orders);
        Assert.True(Topics().TryFind("styles", out var styles));
        Assert.Equal(GreetingStyles.Names, styles);
    }

    [Fact]
    public void TryFind_WithAnUnknownTopic_ReturnsFalse() =>
        Assert.False(Topics().TryFind("nope", out _));

    [Fact]
    public void Constructor_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => new ListingTopics(null!, []));
        Assert.Throws<ArgumentNullException>(() => new ListingTopics([], null!));
    }
}
