using Halcyon.Composition.Hosting;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Hosting;

public class CommandLineTests
{
    private static string? ProblemOf(params string[] args) =>
        CommandLine.Parse(args).Match<string?>(_ => null, problem => problem);

    private static Greeting? GreetingOf(params string[] args) =>
        RequestOf(args)?.Greeting;

    private static GreetingRequest? RequestOf(params string[] args) =>
        CommandLine.Parse(args).Match<GreetingRequest?>(request => request, _ => null);

    [Fact]
    public void Parse_WithNoArguments_IsHelloWorld()
    {
        Assert.Null(ProblemOf());
        Assert.Equal(Greeting.HelloWorld, GreetingOf());
    }

    [Fact]
    public void Parse_WithAName_GreetsThatName() =>
        Assert.Equal(Greeting.Of(Salutation.Hello, new Recipient("Ada")), GreetingOf("--name", "Ada"));

    [Fact]
    public void Parse_WithASalutation_KeepsTheDefaultRecipient() =>
        Assert.Equal(Greeting.Of(new Salutation("Howdy"), Recipient.World), GreetingOf("--salutation", "Howdy"));

    [Fact]
    public void Parse_WithBothInEitherOrder_BuildsTheSameGreeting()
    {
        var expected = Greeting.Of(new Salutation("Howdy"), new Recipient("Ada"));

        Assert.Equal(expected, GreetingOf("--name", "Ada", "--salutation", "Howdy"));
        Assert.Equal(expected, GreetingOf("--salutation", "Howdy", "--name", "Ada"));
    }

    [Fact]
    public void Parse_WithANameWithSpaces_KeepsItWhole() =>
        Assert.Equal(new Recipient("Ada Lovelace"), GreetingOf("--name", "Ada Lovelace")!.Recipient);

    [Theory]
    [InlineData("--bogus", "Unknown argument '--bogus'.")]
    [InlineData("Ada", "Unknown argument 'Ada'.")]
    public void Parse_WithAnUnknownArgument_SaysSo(string arg, string problem) =>
        Assert.Equal(problem, ProblemOf(arg));

    [Theory]
    [InlineData("--name")]
    [InlineData("--salutation")]
    [InlineData("--style")]
    public void Parse_WithAnOptionButNoValue_SaysAValueIsNeeded(string option) =>
        Assert.Equal($"{option} needs a value.", ProblemOf(option));

    [Theory]
    [InlineData("--name", "")]
    [InlineData("--name", "   ")]
    [InlineData("--salutation", "")]
    [InlineData("--salutation", " ")]
    [InlineData("--style", " ")]
    public void Parse_WithABlankValue_SaysItMustNotBeBlank(string option, string value) =>
        Assert.Equal($"{option} needs a value that is not blank.", ProblemOf(option, value));

    [Theory]
    [InlineData("--name")]
    [InlineData("--salutation")]
    [InlineData("--style")]
    public void Parse_WithAnOptionTwice_SaysSo(string option) =>
        Assert.Equal($"{option} was given more than once.", ProblemOf(option, "A", option, "B"));

    [Fact]
    public void Parse_WithNoStyle_UsesTheClassicLayout() =>
        Assert.Equal(GreetingLayout.Classic, RequestOf()!.Layout);

    [Theory]
    [InlineData("classic", ", ", "!")]
    [InlineData("formal", ", ", ".")]
    [InlineData("excited", ", ", "!!!")]
    [InlineData("casual", " ", "")]
    [InlineData("FORMAL", ", ", ".")]
    public void Parse_WithAStyle_UsesThatLayout(string style, string separator, string terminator)
    {
        var layout = RequestOf("--style", style)!.Layout;

        Assert.Equal(separator, layout.Separator);
        Assert.Equal(terminator, layout.Terminator);
    }

    [Fact]
    public void Parse_WithAnUnknownStyle_ListsTheKnownOnes() =>
        Assert.Equal("Unknown style 'loud'. Choose one of: classic, formal, excited, casual.", ProblemOf("--style", "loud"));

    [Fact]
    public void Parse_StyleDoesNotChangeTheGreeting() =>
        Assert.Equal(Greeting.HelloWorld, GreetingOf("--style", "formal"));

    [Fact]
    public void Parse_AcceptedAndRefused_NeverTakeTheOtherPath()
    {
        Assert.Null(GreetingOf("--bogus"));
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
