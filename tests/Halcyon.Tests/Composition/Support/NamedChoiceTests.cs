using Halcyon.Composition.Support;
using Halcyon.Composition;
using Halcyon.Composition.Decoration;
using Halcyon.Composition.Profiles;

namespace Halcyon.Tests.Composition.Support;

public class NamedChoiceTests
{
    private sealed class Choice(string name) : NamedChoice(name);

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
}
