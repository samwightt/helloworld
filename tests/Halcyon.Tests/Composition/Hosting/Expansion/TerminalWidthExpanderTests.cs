using Halcyon.Composition.Hosting;
using Halcyon.Composition.Hosting.Expansion;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class TerminalWidthExpanderTests
{
    private static ProcessContext Columns(string? value) => ProcessContext.Real.WithEnvironment(name => name == "COLUMNS" ? value : null);

    private readonly TerminalWidthExpander expander = new();

    [Fact]
    public void Expand_WithoutTheMarker_DoesNotReadTheEnvironment()
    {
        var args = new[] { "--width", "40", "--name", "auto" };
        var context = ProcessContext.Real.WithEnvironment(_ => throw new InvalidOperationException("The environment must not be read."));

        Assert.Same(args, expander.Expand(args, context).Args);
    }

    [Theory]
    [InlineData("120", "120")]
    [InlineData(" 64 ", "64")]
    [InlineData("500", "200")]
    [InlineData("0", "1")]
    public void Expand_UsesTheColumnsClampedToWhatWidthAccepts(string columns, string expected) =>
        Assert.Equal(["--align", "right", "--width", expected], expander.Expand(["--align", "right", "--width", "AUTO"], Columns(columns)).Args);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("wide")]
    [InlineData("-5")]
    public void Expand_FallsBackToTheDefaultWidth(string? columns) =>
        Assert.Equal(["--width", "80"], expander.Expand(["--width", "auto"], Columns(columns)).Args);

    [Fact]
    public void Expand_WithNullArguments_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => expander.Expand(null!, Columns("1")));
        Assert.Throws<ArgumentNullException>(() => expander.Expand([], null!));
    }

    [Fact]
    public void Standard_PipelineResolvesTheWidth() =>
        Assert.Equal(["--width", "72"], ExpansionPipeline.Standard.Run(["--width", "auto"], Columns("72")).Args);
}
