using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli;

public class EnvironmentDefaultsTests
{
    [Fact]
    public void Fill_AddsAnOptionAndValueForEachVariableSet()
    {
        var filling = EnvironmentDefaults.Fill([], name => name switch { "HALCYON_NAME" => "Ada", "HALCYON_STYLE" => "shout", _ => null });

        Assert.Equal(["--name", "Ada", "--style", "shout"], filling.Arguments);
        Assert.Equal(["HALCYON_NAME", "HALCYON_STYLE"], filling.Variables);
    }

    [Fact]
    public void Fill_LetsAnArgumentBeatItsVariable()
    {
        var filling = EnvironmentDefaults.Fill(["--name", "Grace"], name => name == "HALCYON_NAME" ? "Ada" : null);

        Assert.Empty(filling.Arguments);
        Assert.Empty(filling.Variables);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Fill_TreatsABlankVariableAsUnset(string blank) =>
        Assert.Empty(EnvironmentDefaults.Fill([], _ => blank).Variables);

    [Fact]
    public void Fill_RejectsNulls()
    {
        Assert.Equal("args", Assert.Throws<ArgumentNullException>(() => EnvironmentDefaults.Fill(null!, _ => null)).ParamName);
        Assert.Equal("environment", Assert.Throws<ArgumentNullException>(() => EnvironmentDefaults.Fill([], null!)).ParamName);
    }

    [Fact]
    public void Variables_ListsOneVariablePerEnvironmentOption() =>
        Assert.All(EnvironmentDefaults.Variables, variable => Assert.StartsWith("HALCYON_", variable));
}
