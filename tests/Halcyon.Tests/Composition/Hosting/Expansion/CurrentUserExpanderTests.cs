using Halcyon.Composition.Hosting;
using Halcyon.Composition.Hosting.Expansion;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class CurrentUserExpanderTests
{
    private static ProcessContext With(params (string Name, string Value)[] variables) =>
        ProcessContext.Real.WithEnvironment(name => variables.Where(v => v.Name == name).Select(v => v.Value).FirstOrDefault());

    private static readonly ProcessContext Nobody = ProcessContext.Real.WithEnvironment(_ => throw new InvalidOperationException("The environment must not be read."));

    private readonly CurrentUserExpander expander = new();

    [Fact]
    public void Expand_WithoutTheMarker_ReturnsTheArgumentsWithoutReadingTheEnvironment()
    {
        var args = new[] { "--name", "Ada", "--style", ":user" };

        Assert.Same(args, expander.Expand(args, Nobody).Args);
    }

    [Fact]
    public void Expand_ReplacesTheMarkerWithTheUser() =>
        Assert.Equal(["--name", "grace"], expander.Expand(["--name", ":user"], With(("USER", "grace"))).Args);

    [Fact]
    public void Expand_ReplacesTheMarkerInsideAListIgnoringCaseAndSpaces() =>
        Assert.Equal(["--name", "Ada,grace,Zed"], expander.Expand(["--name", "Ada, :USER ,Zed"], With(("USER", "grace"))).Args);

    [Fact]
    public void Expand_FallsBackToUsername() =>
        Assert.Equal(["--name", "bob"], expander.Expand(["--name", ":user"], With(("USER", " "), ("USERNAME", "bob"))).Args);

    [Fact]
    public void Expand_WithNoUserSet_SaysSo() =>
        Assert.Equal(":user needs to know who you are, but USER and USERNAME are not set.", expander.Expand(["--name", ":user"], With()).Problem);

    [Fact]
    public void Expand_WithNullArguments_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => expander.Expand(null!, Nobody));
        Assert.Throws<ArgumentNullException>(() => expander.Expand([], null!));
    }

    [Fact]
    public void Standard_PipelineGreetsTheUser() =>
        Assert.Equal(["--name", "grace"], ExpansionPipeline.Standard.Run(["--name", ":user"], With(("USER", "grace"))).Args);
}
