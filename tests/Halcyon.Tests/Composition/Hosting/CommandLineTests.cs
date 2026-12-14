using Halcyon.Composition.Hosting;
using Halcyon.Domain;

namespace Halcyon.Tests.Composition.Hosting;

public class CommandLineTests
{
    private static string? ProblemOf(params string[] args) =>
        CommandLine.Parse(args).Match<string?>(_ => null, problem => problem);

    private static Recipient? RecipientOf(params string[] args) =>
        CommandLine.Parse(args).Match<Recipient?>(recipient => recipient, _ => null);

    [Fact]
    public void Parse_WithNoArguments_GreetsTheWorld()
    {
        Assert.Null(ProblemOf());
        Assert.Equal(Recipient.World, RecipientOf());
    }

    [Fact]
    public void Parse_WithAName_GreetsThatName()
    {
        Assert.Null(ProblemOf("--name", "Ada"));
        Assert.Equal(new Recipient("Ada"), RecipientOf("--name", "Ada"));
    }

    [Fact]
    public void Parse_WithANameWithSpaces_KeepsItWhole() =>
        Assert.Equal(new Recipient("Ada Lovelace"), RecipientOf("--name", "Ada Lovelace"));

    [Theory]
    [InlineData("--bogus", "Unknown argument '--bogus'.")]
    [InlineData("Ada", "Unknown argument 'Ada'.")]
    public void Parse_WithAnUnknownArgument_SaysSo(string arg, string problem) =>
        Assert.Equal(problem, ProblemOf(arg));

    [Fact]
    public void Parse_WithNameButNoValue_SaysTheNameIsNeeded() =>
        Assert.Equal("--name needs a name.", ProblemOf("--name"));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_WithABlankName_SaysItMustNotBeBlank(string name) =>
        Assert.Equal("--name needs a name that is not blank.", ProblemOf("--name", name));

    [Fact]
    public void Parse_WithTheNameTwice_SaysSo() =>
        Assert.Equal("--name was given more than once.", ProblemOf("--name", "A", "--name", "B"));

    [Fact]
    public void Parse_AcceptedAndRefused_NeverTakeTheOtherPath()
    {
        Assert.Null(RecipientOf("--bogus"));
        Assert.Null(ProblemOf());
    }

    [Fact]
    public void Match_RejectsAMissingPath()
    {
        var accepted = CommandLine.Parse([]);
        var refused = CommandLine.Parse(["--bogus"]);

        Assert.Equal("accepted", Assert.Throws<ArgumentNullException>(() => accepted.Match<int>(null!, _ => 0)).ParamName);
        Assert.Equal("rejected", Assert.Throws<ArgumentNullException>(() => refused.Match<int>(_ => 0, null!)).ParamName);
    }

    [Fact]
    public void Parse_RejectsNull()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => CommandLine.Parse(null!));

        Assert.Equal("args", failure.ParamName);
    }
}
