using Halcyon.Composition.Hosting;
using Halcyon.Domain;

namespace Halcyon.Tests.Composition.Hosting;

public class CommandLineTests
{
    [Fact]
    public void Parse_WithNoArguments_GreetsTheWorld()
    {
        var commandLine = CommandLine.Parse([]);

        Assert.Null(commandLine.Problem);
        Assert.Equal(Recipient.World, commandLine.Recipient);
    }

    [Fact]
    public void Parse_WithAName_GreetsThatName()
    {
        var commandLine = CommandLine.Parse(["--name", "Ada"]);

        Assert.Null(commandLine.Problem);
        Assert.Equal(new Recipient("Ada"), commandLine.Recipient);
    }

    [Fact]
    public void Parse_WithANameWithSpaces_KeepsItWhole() =>
        Assert.Equal(new Recipient("Ada Lovelace"), CommandLine.Parse(["--name", "Ada Lovelace"]).Recipient);

    [Theory]
    [InlineData("--bogus", "Unknown argument '--bogus'.")]
    [InlineData("Ada", "Unknown argument 'Ada'.")]
    public void Parse_WithAnUnknownArgument_SaysSo(string arg, string problem) =>
        Assert.Equal(problem, CommandLine.Parse([arg]).Problem);

    [Fact]
    public void Parse_WithNameButNoValue_SaysTheNameIsNeeded() =>
        Assert.Equal("--name needs a name.", CommandLine.Parse(["--name"]).Problem);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_WithABlankName_SaysItMustNotBeBlank(string name) =>
        Assert.Equal("--name needs a name that is not blank.", CommandLine.Parse(["--name", name]).Problem);

    [Fact]
    public void Parse_WithTheNameTwice_SaysSo() =>
        Assert.Equal("--name was given more than once.", CommandLine.Parse(["--name", "A", "--name", "B"]).Problem);

    [Fact]
    public void Recipient_AfterAProblem_Throws() =>
        Assert.Throws<InvalidOperationException>(() => CommandLine.Parse(["--bogus"]).Recipient);

    [Fact]
    public void Parse_RejectsNull()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => CommandLine.Parse(null!));

        Assert.Equal("args", failure.ParamName);
    }
}
