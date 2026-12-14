using Halcyon.Composition.Hosting;
using Halcyon.Composition.Hosting.Expansion;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class EnvironmentNameExpanderTests
{
    private static ProcessContext With(params (string Name, string Value)[] variables) =>
        ProcessContext.Real.WithEnvironment(name => variables.Where(v => v.Name == name).Select(v => v.Value).FirstOrDefault());

    private static readonly ProcessContext Nobody = ProcessContext.Real.WithEnvironment(_ => throw new InvalidOperationException("The environment must not be read."));

    private readonly EnvironmentNameExpander expander = EnvironmentNameExpander.User;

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
    public void Host_ReplacesItsMarkerFromHostname() =>
        Assert.Equal(["--name", "Ada,box"], EnvironmentNameExpander.Host.Expand(["--name", "Ada, :host"], With(("HOSTNAME", "box"))).Args);

    [Fact]
    public void Host_FallsBackToComputername() =>
        Assert.Equal(["--name", "pc"], EnvironmentNameExpander.Host.Expand(["--name", ":HOST"], With(("COMPUTERNAME", "pc"))).Args);

    [Fact]
    public void Host_WithNothingSet_SaysSo() =>
        Assert.Equal(":host needs to know this computer's name, but HOSTNAME and COMPUTERNAME are not set.", EnvironmentNameExpander.Host.Expand(["--name", ":host"], With()).Problem);

    [Fact]
    public void Host_LeavesTheUserMarkerAlone() =>
        Assert.Equal(["--name", ":user"], EnvironmentNameExpander.Host.Expand(["--name", ":user"], Nobody).Args);

    [Fact]
    public void Standard_PipelineGreetsUserAndHostTogether() =>
        Assert.Equal(["--name", "grace,box"], ExpansionPipeline.Standard.Run(["--name", ":user,:host"], With(("USER", "grace"), ("HOSTNAME", "box"))).Args);

    [Fact]
    public void Standard_PipelineGreetsTheUser() =>
        Assert.Equal(["--name", "grace"], ExpansionPipeline.Standard.Run(["--name", ":user"], With(("USER", "grace"))).Args);
}
