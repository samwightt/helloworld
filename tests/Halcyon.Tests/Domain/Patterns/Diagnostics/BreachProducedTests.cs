using Halcyon.Domain.Patterns.Diagnostics;

namespace Halcyon.Tests.Domain.Patterns.Diagnostics;

public class BreachProducedTests
{
    private sealed class Maker;

    [Fact]
    public void Produced_NamesTheMakerTheProductAndWhatItWasAskedAbout() =>
        Assert.Equal("Maker produced no greeting for \"World\".", Breach.Produced(new Maker(), "greeting", "World").Message);

    [Fact]
    public void Produced_LeavesOutTheForClauseWhenThereIsNothingToSay()
    {
        Assert.Equal("Maker produced no factory.", Breach.Produced(new Maker(), "factory").Message);
        Assert.Equal("Maker produced no factory.", Breach.Produced(new Maker(), "factory.", "  ").Message);
    }

    [Theory]
    [InlineData("a greeting")]
    [InlineData("An apple")]
    [InlineData("the factory")]
    [InlineData("no factory")]
    public void Produced_RefusesAProductThatAlreadyHasAnArticleOrNo(string product) =>
        Assert.Throws<ArgumentException>(() => Breach.Produced(new Maker(), product));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Produced_RefusesABlankProduct(string product) =>
        Assert.Throws<ArgumentException>(() => Breach.Produced(new Maker(), product));

    [Fact]
    public void Produced_RefusesAMissingMaker() =>
        Assert.Throws<ArgumentNullException>(() => Breach.Produced(null!, "greeting"));

    [Fact]
    public void Produced_BuildsAnExceptionTheCallersCanThrow() =>
        Assert.IsType<InvalidOperationException>(Breach.Produced(new Maker(), "greeting").ToException());

    [Fact]
    public void Produced_CutsALongSubjectSoTheSentenceStaysReadable()
    {
        var message = Breach.Produced(new Maker(), "greeting", new string('x', 100)).Message;
        Assert.Equal($"Maker produced no greeting for \"{new string('x', 39)}…\".", message);
    }

    [Fact]
    public void Produced_QuotesASubjectAtTheLimitInFull() =>
        Assert.Contains(new string('y', 40), Breach.Produced(new Maker(), "greeting", new string('y', 40)).Message);
}
