using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli;

public class NameListTests
{
    [Fact]
    public void TrySplit_ReturnsTheTrimmedNamesInOrder()
    {
        Assert.True(NameList.TrySplit(" Ada , Grace,Linus", out var names));
        Assert.Equal(["Ada", "Grace", "Linus"], names);
    }

    [Theory]
    [InlineData("Ada,")]
    [InlineData("Ada,,Grace")]
    [InlineData(",")]
    public void TrySplit_RefusesAnEmptyName(string typed) =>
        Assert.False(NameList.TrySplit(typed, out _));

    [Fact]
    public void TrySplit_RejectsNull() =>
        Assert.Equal("text", Assert.Throws<ArgumentNullException>(() => NameList.TrySplit(null!, out _)).ParamName);
}
