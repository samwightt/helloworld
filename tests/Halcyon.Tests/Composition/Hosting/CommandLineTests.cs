using Halcyon.Composition.Hosting;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Hosting;

public class CommandLineTests
{
    private static string? ProblemOf(params string[] args) =>
        CommandLine.Parse(args).Match<string?>(_ => null, problem => problem, () => null);

    private static Greeting? GreetingOf(params string[] args) =>
        RequestOf(args)?.Greeting;

    private static GreetingRequest? RequestOf(params string[] args) =>
        CommandLine.Parse(args).Match<GreetingRequest?>(request => request, _ => null, () => null);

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
    [InlineData("--repeat")]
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
    [InlineData("--repeat")]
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
    public void Parse_WithNoRepeat_PrintsOnce() =>
        Assert.Equal(1, RequestOf()!.Times);

    [Theory]
    [InlineData("1", 1)]
    [InlineData("3", 3)]
    [InlineData("100", 100)]
    public void Parse_WithRepeat_PrintsThatManyTimes(string value, int times) =>
        Assert.Equal(times, RequestOf("--repeat", value)!.Times);

    [Theory]
    [InlineData("0")]
    [InlineData("101")]
    [InlineData("-1")]
    [InlineData("two")]
    [InlineData("1.5")]
    [InlineData("99999999999")]
    public void Parse_WithABadRepeat_SaysWhatIsNeeded(string value) =>
        Assert.Equal($"--repeat needs a whole number from 1 to 100, not '{value}'.", ProblemOf("--repeat", value));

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

        Assert.Equal("accepted", Assert.Throws<ArgumentNullException>(() => accepted.Match<int>(null!, _ => 0, () => 0)).ParamName);
        Assert.Equal("rejected", Assert.Throws<ArgumentNullException>(() => refused.Match<int>(_ => 0, null!, () => 0)).ParamName);
    }

    private static bool AsksForHelp(params string[] args) =>
        CommandLine.Parse(args).Match(_ => false, _ => false, () => true);

    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    public void Parse_WithAHelpOption_AsksForHelp(string option) =>
        Assert.True(AsksForHelp(option));

    [Fact]
    public void Parse_WithHelpAmongOtherArguments_StillAsksForHelp()
    {
        Assert.True(AsksForHelp("--name", "Ada", "--help"));
        Assert.True(AsksForHelp("--bogus", "-h"));
    }

    [Fact]
    public void Parse_WithoutHelp_DoesNotAskForIt() =>
        Assert.False(AsksForHelp("--name", "Ada"));

    [Fact]
    public void Match_RejectsAMissingHelpPath() =>
        Assert.Equal("helpRequested", Assert.Throws<ArgumentNullException>(() => CommandLine.Parse(["-h"]).Match<int>(_ => 0, _ => 0, null!)).ParamName);

    [Fact]
    public void HelpText_ListsEveryOptionAndStyle()
    {
        foreach (var option in new[] { "--name", "--salutation", "--style", "--repeat", "--help" })
        {
            Assert.Contains(option, CommandLine.HelpText);
        }

        foreach (var style in GreetingStyles.Names)
        {
            Assert.Contains(style, CommandLine.HelpText);
        }
    }

    [Fact]
    public void Parse_RejectsNull()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => CommandLine.Parse(null!));

        Assert.Equal("args", failure.ParamName);
    }
}
