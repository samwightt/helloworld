using Halcyon.Composition.Hosting.Expansion;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Hosting;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class StandardInputNamesTests
{
    private sealed class UnreadableInput : TextReader
    {
        public override string ReadLine() => throw new InvalidOperationException("The input must not be read.");
    }

    [Fact]
    public void Expand_ReplacesTheDashWithTheLinesJoinedByCommas() =>
        Assert.Equal(
            ["--name", "Ada,Grace", "--style", "formal"],
            StandardInputNames.Expand(["--name", "-", "--style", "formal"], new StringReader("Ada\nGrace\n")));

    [Fact]
    public void Expand_TrimsLinesAndSkipsBlankOnes() =>
        Assert.Equal(
            ["--name", "Ada,Grace"],
            StandardInputNames.Expand(["--name", "-"], new StringReader("  Ada \n\n   \nGrace")));

    [Fact]
    public void Expand_WithNoNamesOnTheInput_LeavesAnEmptyValueForTheParserToRefuse() =>
        Assert.Equal(["--name", ""], StandardInputNames.Expand(["--name", "-"], new StringReader("\n\n")));

    [Fact]
    public void Expand_WithoutADash_ReturnsTheArgumentsWithoutReadingTheInput()
    {
        var args = new[] { "--name", "Ada" };

        Assert.Same(args, StandardInputNames.Expand(args, new UnreadableInput()));
    }

    [Fact]
    public void Expand_OnADashForSomeOtherOption_DoesNotRead() =>
        Assert.Equal(["--style", "-"], StandardInputNames.Expand(["--style", "-"], new UnreadableInput()));

    [Fact]
    public void Expand_WithNoArguments_ReturnsThem() =>
        Assert.Empty(StandardInputNames.Expand([], new UnreadableInput()));

    [Fact]
    public void Expand_RejectsNulls()
    {
        Assert.Equal("args", Assert.Throws<ArgumentNullException>(() => StandardInputNames.Expand(null!, TextReader.Null)).ParamName);
        Assert.Equal("input", Assert.Throws<ArgumentNullException>(() => StandardInputNames.Expand([], null!)).ParamName);
    }
}
