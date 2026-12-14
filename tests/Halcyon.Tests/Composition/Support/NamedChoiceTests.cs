using Halcyon.Composition.Support;
using Halcyon.Composition;
using Halcyon.Composition.Decoration;
using Halcyon.Composition.Profiles;

namespace Halcyon.Tests.Composition.Support;

public class NamedChoiceTests
{
    private abstract class Family(string name) : NamedChoice(name);

    private sealed class Choice(string name) : Family(name);

    private sealed class Other(string name) : NamedChoice(name);

    [Fact]
    public void ToString_ReturnsTheName() =>
        Assert.Equal("Alpha", new Choice("Alpha").ToString());

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_RejectsBlankNames(string? name) =>
        Assert.ThrowsAny<ArgumentException>(() => new Choice(name!));

    [Fact]
    public void RealChoices_AreNamedChoices()
    {
        Assert.IsAssignableFrom<NamedChoice>(FailureHandling.Report);
        Assert.IsAssignableFrom<NamedChoice>(ApplicationProfile.Production);
    }

    [Fact]
    public void ToString_TrimsTheName() =>
        Assert.Equal("Padded", new Choice("  Padded ").ToString());

    [Fact]
    public void ChoicesExplainThemselvesByName() =>
        Assert.Equal("Explained", Halcyon.Domain.Patterns.Diagnostics.Explanations.Of(new Choice("Explained")));

    [Fact]
    public void Constructor_RefusesAMultiLineOrTooLongName()
    {
        Assert.ThrowsAny<ArgumentException>(() => new Choice("two\nlines"));
        Assert.ThrowsAny<ArgumentException>(() => new Choice(new string('n', 65)));
    }

    [Fact]
    public void Constructor_RefusesANameAnotherChoiceOfTheFamilyHas()
    {
        _ = new Choice("Taken");
        _ = new Choice("Another");

        var refused = Assert.Throws<InvalidOperationException>(() => new Choice(" TAKEN "));

        Assert.StartsWith("Two Family choices are both called \"TAKEN\". Already named: ", refused.Message);
        Assert.Contains("Taken", refused.Message);
        Assert.Contains("Another", refused.Message);
    }

    [Fact]
    public void TheSameNameInAnotherFamilyIsFine()
    {
        _ = new Choice("Shared");

        Assert.Equal("Shared", new Other("Shared").ToString());
    }

    [Fact]
    public void AFailedClaimDoesNotUseUpTheName()
    {
        _ = new Choice("Retried");

        Assert.Throws<InvalidOperationException>(() => new Choice("retried"));
        Assert.Throws<InvalidOperationException>(() => new Choice("RETRIED"));
    }

    [Fact]
    public async Task ChoicesMadeOnManyThreadsAtOnceClaimEachNameOnce()
    {
        var made = await Task.WhenAll(Enumerable.Range(0, 32).Select(i => Task.Run(() =>
        {
            try { _ = new Choice($"Racing {i % 4}"); return true; } catch (InvalidOperationException) { return false; }
        })));

        Assert.Equal(4, made.Count(ok => ok));
    }
}
