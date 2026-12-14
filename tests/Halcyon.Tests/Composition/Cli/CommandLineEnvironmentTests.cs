using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Hosting;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Cli;

public class CommandLineEnvironmentTests
{
    private static Func<string, string?> Env(params (string Name, string Value)[] variables)
    {
        var map = variables.ToDictionary(variable => variable.Name, variable => variable.Value);
        return name => map.GetValueOrDefault(name);
    }

    private static GreetingRequest? RequestOf(Func<string, string?> env, params string[] args) =>
        CommandLine.Parse(args, env).Match<GreetingRequest?>(request => request, _ => null, _ => null);

    private static string? ProblemOf(Func<string, string?> env, params string[] args) =>
        CommandLine.Parse(args, env).Match<string?>(_ => null, problem => problem, _ => null);

    [Theory]
    [InlineData("--name", "HALCYON_NAME")]
    [InlineData("--salutation", "HALCYON_SALUTATION")]
    [InlineData("--language", "HALCYON_LANGUAGE")]
    [InlineData("--list", "HALCYON_LIST")]
    [InlineData("--time-of-day", "HALCYON_TIME_OF_DAY")]
    [InlineData("--on", "HALCYON_ON")]
    public void VariableFor_NamesTheVariableAfterTheOption(string option, string variable) =>
        Assert.Equal(variable, EnvironmentDefaults.VariableFor(option));

    [Fact]
    public void VariableFor_RejectsNull() =>
        Assert.Equal("option", Assert.Throws<ArgumentNullException>(() => EnvironmentDefaults.VariableFor(null!)).ParamName);

    [Fact]
    public void NothingSet_ChangesNothing() =>
        Assert.Equal(GreetingRequest.Default, RequestOf(Env()));

    [Fact]
    public void Variables_SupplyTheDefaults()
    {
        var request = RequestOf(Env(
            ("HALCYON_NAME", "Ada"), ("HALCYON_LANGUAGE", "spanish"), ("HALCYON_STYLE", "excited"),
            ("HALCYON_REPEAT", "2"), ("HALCYON_CASE", "upper")))!;

        Assert.Equal("HOLA", request.Greeting.Salutation.ToString());
        Assert.Equal("ADA", request.Greeting.Recipient.ToString());
        Assert.Equal("!!!", request.Layout.Terminator);
        Assert.Equal(2, request.Times);
    }

    [Fact]
    public void AnArgument_BeatsItsVariable() =>
        Assert.Equal(new Recipient("Grace"), RequestOf(Env(("HALCYON_NAME", "Ada")), "--name", "Grace")!.Greeting.Recipient);

    [Fact]
    public void AVariable_OnlyFillsWhatTheArgumentsLeaveOut()
    {
        var greeting = RequestOf(Env(("HALCYON_NAME", "Ada"), ("HALCYON_SALUTATION", "Hi")), "--name", "Grace")!.Greeting;

        Assert.Equal("Grace", greeting.Recipient.ToString());
        Assert.Equal("Hi", greeting.Salutation.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ABlankVariable_CountsAsUnset(string blank) =>
        Assert.Equal(GreetingRequest.Default, RequestOf(Env(("HALCYON_NAME", blank))));

    [Fact]
    public void ABadVariable_IsBlamedOnTheEnvironment() =>
        Assert.Equal(
            "Unknown style 'loud'. Choose one of: classic, formal, excited, casual, question, dramatic, dash, colon, shout, surprised, cheerful, wavy, sparkle, hearty, grin, wink, kiss. (Check the environment: HALCYON_STYLE.)",
            ProblemOf(Env(("HALCYON_STYLE", "loud"))));

    [Fact]
    public void ABadVariable_IsIgnoredWhenAnArgumentOverridesIt() =>
        Assert.Equal(GreetingRequest.Default.Layout, RequestOf(Env(("HALCYON_STYLE", "loud")), "--style", "classic")!.Layout);

    [Fact]
    public void AMistakeInTheArguments_IsReportedWithoutBlamingTheEnvironment() =>
        Assert.Equal("Unknown argument '--bogus'.", ProblemOf(Env(("HALCYON_NAME", "Ada")), "--bogus"));

    [Fact]
    public void Help_StillWinsOverTheEnvironment() =>
        Assert.Equal(
            CommandLineHelp.HelpText,
            CommandLine.Parse(["--help"], Env(("HALCYON_STYLE", "loud"))).Match<string?>(_ => null, _ => null, text => text));

    [Fact]
    public void Variables_SupplyGroupOrderNumberAndFormat()
    {
        var request = RequestOf(Env(
            ("HALCYON_NAME", "Zed,Ada"), ("HALCYON_GROUP", "each"), ("HALCYON_ORDER", "ascending"),
            ("HALCYON_NUMBER", "dot"), ("HALCYON_FORMAT", "text")))!;

        Assert.Equal(["Ada", "Zed"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
        Assert.Equal(LineNumbering.Dot, request.Numbering);
    }

    [Fact]
    public void Variables_SupplyTimeOfDayAlignmentAndPunctuation()
    {
        var request = RequestOf(Env(
            ("HALCYON_TIME_OF_DAY", "evening"), ("HALCYON_ALIGN", "right"), ("HALCYON_WIDTH", "30"),
            ("HALCYON_PREFIX", "> "), ("HALCYON_SUFFIX", " <"), ("HALCYON_SEPARATOR", "; "), ("HALCYON_TERMINATOR", "?")))!;

        Assert.Equal("Good evening", request.Greeting.Salutation.ToString());
        Assert.Equal(new LineAlignment(GreetingAlignment.Right, 30), request.Alignment);
        Assert.Equal(new LineFrame("> ", " <"), request.Frame);
        Assert.Equal("; ", request.Layout.Separator);
        Assert.Equal("?", request.Layout.Terminator);
    }

    [Fact]
    public void Variables_ForWidthWithoutAlignAreBlamedOnTheEnvironment() =>
        Assert.Equal("--width needs --align, to say where in that width the line goes. (Check the environment: HALCYON_WIDTH.)", ProblemOf(Env(("HALCYON_WIDTH", "30"))));

    [Fact]
    public void Variables_ForGroupAreOverriddenByArguments() =>
        Assert.Single(RequestOf(Env(("HALCYON_NAME", "Ada,Grace"), ("HALCYON_GROUP", "each")), "--group", "together")!.Greetings);

    [Fact]
    public void Variables_ForFormatAreBlamedOnTheEnvironmentWhenBad() =>
        Assert.Equal(
            "Unknown format 'toml'. Choose one of: text, json, csv, xml, html, yaml. (Check the environment: HALCYON_FORMAT.)",
            ProblemOf(Env(("HALCYON_FORMAT", "toml"))));

    [Fact]
    public void Parse_RejectsANullEnvironment() =>
        Assert.Equal("environment", Assert.Throws<ArgumentNullException>(() => CommandLine.Parse([], null!)).ParamName);

    [Fact]
    public void HelpText_NamesTheEnvironmentVariables()
    {
        Assert.Equal(18, EnvironmentDefaults.Variables.Count);
        foreach (var variable in EnvironmentDefaults.Variables)
        {
            Assert.Contains(variable, CommandLineHelp.HelpText);
        }
    }
}
