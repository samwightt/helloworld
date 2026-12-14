using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Hosting;
using Halcyon.Domain;
using Halcyon.Domain.Addressing;
using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Composition.Cli;

public class CommandLineTests
{
    private static string? ProblemOf(params string[] args) =>
        CommandLine.Parse(args).Match<string?>(_ => null, problem => problem, _ => null);

    private static Greeting? GreetingOf(params string[] args) =>
        RequestOf(args)?.Greeting;

    private static GreetingRequest? RequestOf(params string[] args) =>
        CommandLine.Parse(args).Match<GreetingRequest?>(request => request, _ => null, _ => null);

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
    [InlineData("--round-gap")]
    [InlineData("--header")]
    [InlineData("--footer")]
    [InlineData("--case")]
    [InlineData("--language")]
    [InlineData("--list")]
    [InlineData("--group")]
    [InlineData("--order")]
    [InlineData("--limit")]
    [InlineData("--exclude")]
    [InlineData("--only")]
    [InlineData("--skip")]
    [InlineData("--per-line")]
    [InlineData("--at")]
    [InlineData("--template")]
    [InlineData("--language-for")]
    [InlineData("--tail")]
    [InlineData("--shuffle")]
    [InlineData("--title")]
    [InlineData("--rename")]
    [InlineData("--ends-with")]
    [InlineData("--starts-with")]
    [InlineData("--contains")]
    [InlineData("--max-length")]
    [InlineData("--min-length")]
    [InlineData("--every")]
    [InlineData("--truncate")]
    [InlineData("--conjunction")]
    [InlineData("--time-of-day")]
    [InlineData("--separator")]
    [InlineData("--terminator")]
    [InlineData("--align")]
    [InlineData("--width")]
    [InlineData("--fill")]
    [InlineData("--indent")]
    [InlineData("--output")]
    [InlineData("--output-mode")]
    [InlineData("--stream")]
    [InlineData("--prefix")]
    [InlineData("--suffix")]
    [InlineData("--number")]
    [InlineData("--number-from")]
    [InlineData("--number-step")]
    [InlineData("--number-width")]
    [InlineData("--number-restart")]
    [InlineData("--round-header")]
    [InlineData("--round-footer")]
    [InlineData("--round-divider")]
    [InlineData("--round-order")]
    [InlineData("--format")]
    public void Parse_WithAnOptionButNoValue_SaysAValueIsNeeded(string option) =>
        Assert.Equal($"{option} needs a value.", ProblemOf(option));

    [Theory]
    [InlineData("--name", "")]
    [InlineData("--name", "   ")]
    [InlineData("--salutation", "")]
    [InlineData("--salutation", " ")]
    [InlineData("--style", " ")]
    [InlineData("--output", " ")]
    public void Parse_WithABlankValue_SaysItMustNotBeBlank(string option, string value) =>
        Assert.Equal($"{option} needs a value that is not blank.", ProblemOf(option, value));

    [Theory]
    [InlineData("--name")]
    [InlineData("--salutation")]
    [InlineData("--style")]
    [InlineData("--repeat")]
    [InlineData("--round-gap")]
    [InlineData("--case")]
    [InlineData("--language")]
    [InlineData("--list")]
    [InlineData("--group")]
    [InlineData("--order")]
    [InlineData("--limit")]
    [InlineData("--exclude")]
    [InlineData("--only")]
    [InlineData("--skip")]
    [InlineData("--per-line")]
    [InlineData("--at")]
    [InlineData("--template")]
    [InlineData("--language-for")]
    [InlineData("--tail")]
    [InlineData("--shuffle")]
    [InlineData("--title")]
    [InlineData("--rename")]
    [InlineData("--ends-with")]
    [InlineData("--starts-with")]
    [InlineData("--contains")]
    [InlineData("--max-length")]
    [InlineData("--min-length")]
    [InlineData("--every")]
    [InlineData("--time-of-day")]
    [InlineData("--separator")]
    [InlineData("--terminator")]
    [InlineData("--align")]
    [InlineData("--width")]
    [InlineData("--fill")]
    [InlineData("--indent")]
    [InlineData("--output")]
    [InlineData("--output-mode")]
    [InlineData("--stream")]
    [InlineData("--prefix")]
    [InlineData("--suffix")]
    [InlineData("--number")]
    [InlineData("--number-from")]
    [InlineData("--number-step")]
    [InlineData("--number-width")]
    [InlineData("--number-restart")]
    [InlineData("--round-header")]
    [InlineData("--format")]
    public void Parse_WithAnOptionTwice_SaysSo(string option) =>
        Assert.Equal($"{option} was given more than once.", ProblemOf(option, "A", option, "B"));

    [Theory]
    [InlineData("ascending", "Ada,Grace,Zed")]
    [InlineData("descending", "Zed,Grace,Ada")]
    [InlineData("given", "Zed,Ada,Grace")]
    [InlineData("reversed", "Grace,Ada,Zed")]
    public void Parse_WithOrder_SortsTheNamesBeforeJoining(string order, string sortedCsv)
    {
        var request = RequestOf("--name", "Zed,Ada,Grace", "--order", order)!;

        Assert.Equal(GreetingOf("--name", sortedCsv), request.Greeting);
    }

    [Fact]
    public void Parse_WithOrderAndGroupEach_GreetsInThatOrder() =>
        Assert.Equal(
            [GreetingOf("--name", "Ada"), GreetingOf("--name", "Zed")],
            RequestOf("--name", "Zed,Ada", "--order", "ascending", "--group", "each")!.Singles().Select(single => single.Greeting));

    [Fact]
    public void Parse_WithAnUnknownOrder_ListsTheChoices() =>
        Assert.Equal("Unknown order 'random'. Choose one of: given, ascending, descending, reversed, shortest, longest, surname, outside-in, length-alpha, interleaved, vowels, middle-out, short-long, rotated, consonants, palindromes, last-letter, distinct-letters.", ProblemOf("--order", "random"));

    [Fact]
    public void Parse_WithListOrders_ListsThem() =>
        Assert.Equal(["given", "ascending", "descending", "reversed", "shortest", "longest", "surname", "outside-in", "length-alpha", "interleaved", "vowels", "middle-out", "short-long", "rotated", "consonants", "palindromes", "last-letter", "distinct-letters"], InformationOf("--list", "orders")!.Split(Environment.NewLine));

    [Fact]
    public void Parse_WithUnique_DropsRepeatedNamesIgnoringCase() =>
        Assert.Equal(GreetingOf("--name", "Ada,grace"), GreetingOf("--name", "Ada,grace,ADA,Grace", "--unique"));

    [Fact]
    public void Parse_WithoutUnique_KeepsRepeatedNames() =>
        Assert.NotEqual(GreetingOf("--name", "Ada"), GreetingOf("--name", "Ada,Ada"));

    [Fact]
    public void Parse_WithUniqueAndOrder_DedupesThenSorts() =>
        Assert.Equal(GreetingOf("--name", "Ada,Zed"), GreetingOf("--name", "Zed,Ada,zed", "--unique", "--order", "ascending"));

    [Fact]
    public void Parse_WithUniqueTwice_SaysSo() =>
        Assert.Equal("--unique was given more than once.", ProblemOf("--unique", "--unique"));

    [Fact]
    public void Parse_WithLimit_KeepsOnlyTheFirstNames() =>
        Assert.Equal(GreetingOf("--name", "Zed,Ada"), GreetingOf("--name", "Zed,Ada,Grace", "--limit", "2"));

    [Fact]
    public void Parse_WithLimitBeyondTheNames_KeepsAll() =>
        Assert.Equal(GreetingOf("--name", "Ada,Grace"), GreetingOf("--name", "Ada,Grace", "--limit", "9"));

    [Fact]
    public void Parse_WithLimitAndOrder_KeepsTheFirstOfTheSortedNames() =>
        Assert.Equal(GreetingOf("--name", "Ada"), GreetingOf("--name", "Zed,Ada,Grace", "--order", "ascending", "--limit", "1"));

    [Theory]
    [InlineData("0")]
    [InlineData("1001")]
    [InlineData("-1")]
    [InlineData("two")]
    public void Parse_WithABadLimit_SaysWhatIsAllowed(string value) =>
        Assert.Equal($"--limit needs a whole number from 1 to 1000, not '{value}'.", ProblemOf("--limit", value));

    [Fact]
    public void Parse_WithExclude_LeavesOutThoseNamesIgnoringCase() =>
        Assert.Equal(GreetingOf("--name", "Ada,Zed"), GreetingOf("--name", "Ada,Grace,Zed", "--exclude", "grace"));

    [Fact]
    public void Parse_WithExcludeAndLimit_ExcludesFirst() =>
        Assert.Equal(GreetingOf("--name", "Grace"), GreetingOf("--name", "Ada,Grace,Zed", "--exclude", "Ada", "--limit", "1"));

    [Fact]
    public void Parse_WithExcludeOfNobodyListed_ChangesNothing() =>
        Assert.Equal(GreetingOf("--name", "Ada"), GreetingOf("--name", "Ada", "--exclude", "Bob"));

    [Fact]
    public void Parse_WithExcludeOfEveryone_IsRefused() =>
        Assert.Equal("--exclude leaves no one to greet.", ProblemOf("--name", "Ada", "--exclude", "ADA"));

    [Fact]
    public void Parse_WithAnEmptyExcludedName_IsRefused() =>
        Assert.Equal("--exclude has an empty name in its list.", ProblemOf("--exclude", "Ada,,Bob"));

    [Fact]
    public void Parse_WithMinLength_DropsShortNames() =>
        Assert.Equal(GreetingOf("--name", "Grace"), GreetingOf("--name", "Al,Grace", "--min-length", "3"));

    [Fact]
    public void Parse_WithMaxLength_DropsLongNames() =>
        Assert.Equal(GreetingOf("--name", "Al"), GreetingOf("--name", "Al,Grace", "--max-length", "3"));

    [Fact]
    public void Parse_WithContains_KeepsMatchingNames() =>
        Assert.Equal(GreetingOf("--name", "Grace"), GreetingOf("--name", "Ada,Grace", "--contains", "rac"));

    [Fact]
    public void Parse_WithStartsWith_KeepsMatchingNames() =>
        Assert.Equal(GreetingOf("--name", "Grace"), GreetingOf("--name", "Ada,Grace", "--starts-with", "gr"));

    [Fact]
    public void Parse_WithEndsWith_KeepsMatchingNames() =>
        Assert.Equal(GreetingOf("--name", "Grace"), GreetingOf("--name", "Ada,Grace", "--ends-with", "CE"));

    [Fact]
    public void Parse_WithRename_GreetsTheNewName() =>
        Assert.Equal(GreetingOf("--name", "Robert,Ada"), GreetingOf("--name", "Bob,Ada", "--rename", "bob=Robert"));

    [Fact]
    public void Parse_WithTitle_GreetsTitledNames() =>
        Assert.Equal("Dr Ada and Dr Grace", GreetingOf("--name", "Ada,Grace", "--title", "Dr")!.Recipient.ToString());

    [Fact]
    public void Parse_WithShuffle_IsRepeatableForASeed() =>
        Assert.Equal(GreetingOf("--name", "a,b,c,d,e,f", "--shuffle", "5"), GreetingOf("--name", "a,b,c,d,e,f", "--shuffle", "5"));

    [Fact]
    public void Parse_WithTail_GreetsTheLastNames() =>
        Assert.Equal(GreetingOf("--name", "Grace,Zed"), GreetingOf("--name", "Ada,Grace,Zed", "--tail", "2"));

    [Fact]
    public void Parse_WithLanguageFor_GreetsThosePeopleInTheirLanguage()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--language", "spanish", "--language-for", "ada=french,GRACE=german")!;

        Assert.Equal(["Bonjour", "Hallo", "Hola"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithLanguageFor_BeatsAnExplicitSalutation() =>
        Assert.Equal(["Yo", "Bonjour"], RequestOf("--name", "Ada,Grace", "--group", "each", "--salutation", "Yo", "--language-for", "Grace=french")!.Greetings.Select(greeting => greeting.Salutation.ToString()));

    [Fact]
    public void Parse_WithLanguageForAndTheCase_WritesTheSalutationInThatCase() =>
        Assert.Equal(["BONJOUR"], RequestOf("--name", "Ada", "--group", "each", "--case", "upper", "--language-for", "Ada=french")!.Greetings.Select(greeting => greeting.Salutation.ToString()));

    [Fact]
    public void Parse_WithLanguageForButNotEach_SaysItNeedsGroupEach() =>
        Assert.Equal("--language-for needs --group each, to greet each person in their own language.", ProblemOf("--name", "Ada,Grace", "--language-for", "Ada=french"));

    [Fact]
    public void Parse_WithLanguageForNamingSomeoneNotGreeted_SaysSo() =>
        Assert.Equal("--language-for names 'Zed', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--language-for", "Zed=french"));

    [Fact]
    public void Parse_WithLanguageForAnUnknownLanguage_ListsTheChoices() =>
        Assert.StartsWith("Unknown language 'klingon'. Choose one of:", ProblemOf("--name", "Ada", "--group", "each", "--language-for", "Ada=klingon"));

    [Fact]
    public void Parse_WithTemplate_WritesTheLineFromIt()
    {
        var request = RequestOf("--name", "Ada", "--template", "{salutation}, dear {name}!")!;

        Assert.Equal("Hello, dear Ada!", request.Presentation.Formatter.Format(request.Greeting));
    }

    [Fact]
    public void Parse_WithATemplateModifier_UsesTheCaseRule()
    {
        var request = RequestOf("--name", "ada lovelace", "--template", "{salutation:upper}, {name:title}!")!;

        Assert.Equal("HELLO, Ada Lovelace!", request.Presentation.Formatter.Format(request.Greeting));
    }

    [Fact]
    public void Parse_WithAnUnknownTemplateModifier_IsRefused() =>
        Assert.Equal("--template cannot be used: The template has an unknown modifier 'loud' in {name:loud}.", ProblemOf("--template", "{name:loud}"));

    [Fact]
    public void Parse_WithTemplateAndCase_FillsInTheRecasedParts()
    {
        var request = RequestOf("--name", "ada", "--case", "upper", "--template", "<{name}|{salutation}>")!;

        Assert.Equal("<ADA|HELLO>", request.Presentation.Formatter.Format(request.Greeting));
    }

    [Fact]
    public void Parse_WithTemplateAndPrefix_StillFramesTheLine()
    {
        var request = RequestOf("--name", "Ada", "--template", "{name}", "--prefix", "> ")!;

        Assert.Equal("> Ada", request.Presentation.Formatter.Format(request.Greeting));
    }

    [Fact]
    public void Parse_WithABadTemplate_SaysWhy() =>
        Assert.Equal("--template cannot be used: The template must contain {name}, to say who is greeted.", ProblemOf("--template", "hello"));

    [Theory]
    [InlineData("--style", "formal")]
    [InlineData("--separator", "-")]
    [InlineData("--terminator", "?")]
    [InlineData("--format", "json")]
    public void Parse_WithTemplateAndAClashingOption_IsRefused(string option, string value) =>
        Assert.Equal($"{option} has no effect with --template, which writes its own line; leave one out.", ProblemOf("--template", "{name}", option, value));

    [Fact]
    public void Parse_WithAt_OpensWithThatPartOfTheDay() =>
        Assert.Equal("Good afternoon", GreetingOf("--at", "14")!.Salutation.ToString());

    [Fact]
    public void Parse_WithAtAndALanguage_LetsTheDayPartWin() =>
        Assert.Equal("Good morning", GreetingOf("--language", "japanese", "--at", "9")!.Salutation.ToString());

    [Fact]
    public void Parse_WithAtAndASalutation_LetsTheSalutationWin() =>
        Assert.Equal("Yo", GreetingOf("--salutation", "Yo", "--at", "9")!.Salutation.ToString());

    [Fact]
    public void Parse_WithABadAt_SaysSo() =>
        Assert.Equal("--at needs an hour from 0 to 23 (or 1 to 12 with am or pm), not '25'.", ProblemOf("--at", "25"));

    [Fact]
    public void Parse_WithPerLine_GreetsAFewNamesPerLine() =>
        Assert.Equal(["Ada and Grace", "Linus"], RequestOf("--name", "Ada,Grace,Linus", "--per-line", "2")!.Greetings.Select(greeting => greeting.Recipient.ToString()));

    [Fact]
    public void Parse_WithPerLineAndAConjunction_UsesItOnEveryLine() =>
        Assert.Equal(["Ada & Grace", "Linus & Alan"], RequestOf("--name", "Ada,Grace,Linus,Alan", "--per-line", "2", "--conjunction", "&")!.Greetings.Select(greeting => greeting.Recipient.ToString()));

    [Fact]
    public void Parse_WithPerLineAfterNameShaping_GroupsTheSelectedNames() =>
        Assert.Equal(["Grace and Linus"], RequestOf("--name", "Ada,Grace,Linus", "--skip", "1", "--per-line", "5")!.Greetings.Select(greeting => greeting.Recipient.ToString()));

    [Theory]
    [InlineData("0")]
    [InlineData("many")]
    [InlineData("1001")]
    public void Parse_WithABadPerLine_IsAProblem(string value) =>
        Assert.Equal($"--per-line needs a whole number from 1 to 1000, not '{value}'.", ProblemOf("--per-line", value));

    [Fact]
    public void Parse_WithPerLineAndGroupEach_IsRefused() =>
        Assert.Equal("--per-line already says how many names share a line; leave out --group each.", ProblemOf("--per-line", "2", "--group", "each"));

    [Fact]
    public void Parse_WithEvery_GreetsEveryNthName() =>
        Assert.Equal(GreetingOf("--name", "Ada,Zed"), GreetingOf("--name", "Ada,Grace,Zed", "--every", "2"));

    [Fact]
    public void Parse_WithSkip_DropsTheFirstNames() =>
        Assert.Equal(GreetingOf("--name", "Grace,Zed"), GreetingOf("--name", "Ada,Grace,Zed", "--skip", "1"));

    [Fact]
    public void Parse_WithSkipAndLimit_PicksAWindow() =>
        Assert.Equal(GreetingOf("--name", "Grace"), GreetingOf("--name", "Ada,Grace,Zed", "--skip", "1", "--limit", "1"));

    [Fact]
    public void Parse_WithSkipAndOrder_SkipsAfterSorting() =>
        Assert.Equal(GreetingOf("--name", "Grace,Zed"), GreetingOf("--name", "Zed,Ada,Grace", "--order", "ascending", "--skip", "1"));

    [Fact]
    public void Parse_WithSkipOfEveryone_IsRefused() =>
        Assert.Equal("--skip leaves no one to greet.", ProblemOf("--name", "Ada,Grace", "--skip", "2"));

    [Theory]
    [InlineData("0")]
    [InlineData("1001")]
    [InlineData("many")]
    public void Parse_WithABadSkip_SaysWhatIsAllowed(string value) =>
        Assert.Equal($"--skip needs a whole number from 1 to 1000, not '{value}'.", ProblemOf("--skip", value));

    [Fact]
    public void Parse_WithTruncate_ShortensOnlyLongNames() =>
        Assert.Equal(GreetingOf("--name", "Alex...,Ada"), GreetingOf("--name", "Alexander,Ada", "--truncate", "4"));

    [Theory]
    [InlineData("0")]
    [InlineData("x")]
    public void Parse_WithABadTruncate_SaysWhatIsAllowed(string value) =>
        Assert.Equal($"--truncate needs a whole number from 1 to 1000, not '{value}'.", ProblemOf("--truncate", value));

    [Fact]
    public void Parse_WithSummary_AsksForOne()
    {
        Assert.False(RequestOf()!.Summary);
        Assert.True(RequestOf("--summary", "--name", "Ada")!.Summary);
    }

    [Fact]
    public void Parse_WithSummaryTwice_SaysSo() =>
        Assert.Equal("--summary was given more than once.", ProblemOf("--summary", "--summary"));

    [Fact]
    public void Parse_WithConjunction_JoinsTheLastNameWithIt() =>
        Assert.Equal("Ada, Grace & Zed", GreetingOf("--name", "Ada,Grace,Zed", "--conjunction", "&")!.Recipient.ToString());

    [Fact]
    public void Parse_WithConjunctionAndOneName_ChangesNothing() =>
        Assert.Equal(GreetingOf("--name", "Ada"), GreetingOf("--name", "Ada", "--conjunction", "y"));

    [Fact]
    public void Parse_WithConjunctionAndGroupEach_HasNothingToJoin() =>
        Assert.Equal(
            [GreetingOf("--name", "Ada"), GreetingOf("--name", "Grace")],
            RequestOf("--name", "Ada,Grace", "--group", "each", "--conjunction", "y")!.Singles().Select(single => single.Greeting));

    [Fact]
    public void Parse_WithABlankConjunction_IsRefused() =>
        Assert.Equal("--conjunction needs a value that is not blank.", ProblemOf("--conjunction", " "));

    [Fact]
    public void Parse_WithAnUnprintableConjunction_IsRefused() =>
        Assert.StartsWith("--conjunction cannot be used:", ProblemOf("--conjunction", "a\tb"));

    [Fact]
    public void Parse_WithOxfordComma_PutsACommaBeforeTheConjunction() =>
        Assert.Equal("Ada, Grace, and Zed", GreetingOf("--name", "Ada,Grace,Zed", "--oxford-comma")!.Recipient.ToString());

    [Fact]
    public void Parse_WithOxfordCommaAndConjunction_UsesBoth() =>
        Assert.Equal("Ada, Grace, & Zed", GreetingOf("--name", "Ada,Grace,Zed", "--oxford-comma", "--conjunction", "&")!.Recipient.ToString());

    [Fact]
    public void Parse_WithOxfordCommaAndTwoNames_AddsNoComma() =>
        Assert.Equal("Ada and Grace", GreetingOf("--name", "Ada,Grace", "--oxford-comma")!.Recipient.ToString());

    [Fact]
    public void Parse_WithOxfordCommaTwice_SaysSo() =>
        Assert.Equal("--oxford-comma was given more than once.", ProblemOf("--oxford-comma", "--oxford-comma"));

    [Fact]
    public void Parse_WithListOptions_ListsEveryOptionIncludingFlags()
    {
        var listed = InformationOf("--list", "options")!.Split(Environment.NewLine);

        Assert.Contains("--name", listed);
        Assert.Contains("--dry-run", listed);
        Assert.Contains("--list", listed);
        Assert.Equal(listed.Length, listed.Distinct().Count());
    }

    [Fact]
    public void Parse_WithListTimestamps_ListsThem() =>
        Assert.Equal(["time", "seconds", "date", "datetime", "iso", "long"], InformationOf("--list", "timestamps")!.Split(Environment.NewLine));

    [Fact]
    public void Parse_WithListVariables_ListsEveryEnvironmentVariable() =>
        Assert.Equal(EnvironmentDefaults.Variables, InformationOf("--list", "variables")!.Split(Environment.NewLine));

    [Fact]
    public void Help_MentionsEveryListTopic()
    {
        foreach (var topic in new[] { "styles", "cases", "languages", "times", "days", "groups", "orders", "alignments", "output-modes", "numberings", "formats", "options", "timestamps", "variables", "placeholders", "modifiers", "codes", "per-person" })
        {
            Assert.Contains(topic, CommandLineHelp.HelpText);
        }
    }

    [Fact]
    public void Parse_WithListPlaceholders_ListsWhatATemplateCanFillIn() =>
        Assert.Equal(["{salutation}", "{name}"], InformationOf("--list", "placeholders")!.Split(Environment.NewLine));

    [Fact]
    public void Parse_WithListModifiers_ListsTheCasesATemplateCanApply() =>
        Assert.Equal(GreetingCases.Names, InformationOf("--list", "modifiers")!.Split(Environment.NewLine));

    [Fact]
    public void Parse_WithCheck_AsksOnlyForAValidation()
    {
        Assert.False(RequestOf()!.Check);
        Assert.True(RequestOf("--check")!.Check);
        Assert.Equal("--check was given more than once.", ProblemOf("--check", "--check"));
    }

    [Fact]
    public void Parse_WithInitials_GreetsByInitials() =>
        Assert.Equal("A.L. and G.H.", GreetingOf("--name", "Ada Lovelace,Grace Hopper", "--initials")!.Recipient.ToString());

    [Fact]
    public void Parse_WithFirstNames_GreetsByFirstName() =>
        Assert.Equal("Ada and Grace", GreetingOf("--name", "Ada Lovelace,Grace Hopper", "--first-names")!.Recipient.ToString());

    [Fact]
    public void Parse_WithLastNames_GreetsByLastName() =>
        Assert.Equal("Lovelace and Hopper", GreetingOf("--name", "Ada Lovelace,Grace Hopper", "--last-names")!.Recipient.ToString());

    [Fact]
    public void Parse_WithLastNamesTwice_SaysSo() =>
        Assert.Equal("--last-names was given more than once.", ProblemOf("--last-names", "--last-names"));

    [Fact]
    public void Parse_WithFirstAndLastNames_SaysTheyClash() =>
        Assert.Equal("--first-names and --last-names cannot be used together.", ProblemOf("--first-names", "--last-names"));

    [Fact]
    public void Parse_WithFirstNamesTwice_SaysSo() =>
        Assert.Equal("--first-names was given more than once.", ProblemOf("--first-names", "--first-names"));

    [Fact]
    public void Parse_WithInitialsTwice_SaysSo() =>
        Assert.Equal("--initials was given more than once.", ProblemOf("--initials", "--initials"));

    [Theory]
    [InlineData("0", 0)]
    [InlineData("3", 3)]
    [InlineData("10", 10)]
    public void Parse_WithARoundGap_AsksForThatManyBlankLines(string value, int expected) =>
        Assert.Equal(expected, RequestOf("--round-gap", value)!.RoundGap);

    [Fact]
    public void Parse_WithNoRoundGap_AsksForNone() =>
        Assert.Equal(0, RequestOf()!.RoundGap);

    [Theory]
    [InlineData("11")]
    [InlineData("-1")]
    [InlineData("some")]
    public void Parse_WithABadRoundGap_SaysWhatIsAllowed(string value) =>
        Assert.Equal($"--round-gap needs a whole number from 0 to 10, not '{value}'.", ProblemOf("--round-gap", value));

    [Fact]
    public void Parse_WithOnly_KeepsOnlyThoseNamesIgnoringCaseInTheTypedOrder() =>
        Assert.Equal(GreetingOf("--name", "Zed,Ada"), GreetingOf("--name", "Zed,Grace,Ada", "--only", "ada, ZED"));

    [Fact]
    public void Parse_WithOnlyAndExclude_AppliesBoth() =>
        Assert.Equal(GreetingOf("--name", "Ada"), GreetingOf("--name", "Ada,Grace,Zed", "--only", "Ada,Grace", "--exclude", "Grace"));

    [Fact]
    public void Parse_WithOnlyOfNobodyListed_IsRefused() =>
        Assert.Equal("--only leaves no one to greet.", ProblemOf("--name", "Ada", "--only", "Bob"));

    [Fact]
    public void Parse_WithAnEmptyOnlyName_IsRefused() =>
        Assert.Equal("--only has an empty name in its list.", ProblemOf("--only", "Ada,,Bob"));

    [Theory]
    [InlineData("0", 0)]
    [InlineData("4", 4)]
    [InlineData("40", 40)]
    public void Parse_WithAnIndent_AsksForThatManySpaces(string value, int expected) =>
        Assert.Equal(expected, RequestOf("--indent", value)!.Presentation.Indent);

    [Theory]
    [InlineData("3", 3)]
    [InlineData("200", 200)]
    public void Parse_WithAClip_AsksForThatManyCharacters(string value, int expected) =>
        Assert.Equal(expected, RequestOf("--clip", value)!.Presentation.Clip);

    [Fact]
    public void Parse_WithoutAClip_LeavesLinesWhole() =>
        Assert.Null(RequestOf("--name", "Ada")!.Presentation.Clip);

    [Theory]
    [InlineData("2")]
    [InlineData("201")]
    [InlineData("short")]
    public void Parse_WithABadClip_SaysWhatIsAllowed(string value) =>
        Assert.Equal($"--clip needs a whole number from 3 to 200, not '{value}'.", ProblemOf("--clip", value));

    [Theory]
    [InlineData("41")]
    [InlineData("-2")]
    [InlineData("deep")]
    public void Parse_WithABadIndent_SaysWhatIsAllowed(string value) =>
        Assert.Equal($"--indent needs a whole number from 0 to 40, not '{value}'.", ProblemOf("--indent", value));

    [Fact]
    public void Parse_WithAHeaderAndFooter_CarriesThem()
    {
        var request = RequestOf("--header", "== Guests ==", "--footer", "")!;

        Assert.Equal("== Guests ==", request.Header);
        Assert.Equal("", request.Footer);
        Assert.Null(RequestOf()!.Header);
        Assert.Null(RequestOf()!.Footer);
    }

    [Fact]
    public void Parse_WithAnUnprintableHeader_IsRefused() =>
        Assert.StartsWith("--header cannot be used:", ProblemOf("--header", "a\u0007b"));

    [Fact]
    public void Parse_WithARoundHeader_FillsItOncePerRound()
    {
        Assert.Equal(["Round 1/3", "Round 2/3", "Round 3/3"], RequestOf("--repeat", "3", "--round-header", "Round {round}/{rounds}")!.RoundHeaders);
        Assert.Empty(RequestOf()!.RoundHeaders);
    }

    [Fact]
    public void Parse_WithARoundFooter_FillsItOncePerRound()
    {
        Assert.Equal(["End of 1", "End of 2"], RequestOf("--repeat", "2", "--round-footer", "End of {round}")!.RoundFooters);
        Assert.Empty(RequestOf()!.RoundFooters);
    }

    [Fact]
    public void Parse_WithABadRoundFooter_NamesTheOption() =>
        Assert.StartsWith("--round-footer cannot be used: {nope} is not a placeholder;", ProblemOf("--round-footer", "{nope}"));

    [Fact]
    public void Parse_WithARoundDivider_FillsItOncePerRound()
    {
        Assert.Equal(["before 1", "before 2"], RequestOf("--repeat", "2", "--round-divider", "before {round}")!.RoundDividers);
        Assert.Empty(RequestOf()!.RoundDividers);
    }

    [Fact]
    public void Parse_WithABadRoundDivider_NamesTheOption() =>
        Assert.StartsWith("--round-divider cannot be used: {nope} is not a placeholder;", ProblemOf("--round-divider", "{nope}"));

    [Theory]
    [InlineData("same", RoundOrder.Same)]
    [InlineData("ROTATE", RoundOrder.Rotate)]
    [InlineData("alternate", RoundOrder.Alternate)]
    public void Parse_WithARoundOrder_SetsIt(string name, RoundOrder expected)
    {
        Assert.Equal(expected, RequestOf("--round-order", name)!.RoundOrder);
        Assert.Equal(RoundOrder.Same, RequestOf()!.RoundOrder);
    }

    [Fact]
    public void Parse_WithAnUnknownRoundOrder_ListsTheChoices() =>
        Assert.Equal("Unknown round order 'zigzag'. Choose one of: same, rotate, alternate.", ProblemOf("--round-order", "zigzag"));

    [Fact]
    public void Parse_WithABadRoundHeader_SaysSo() =>
        Assert.StartsWith("--round-header cannot be used: {nope} is not a placeholder;", ProblemOf("--round-header", "{nope}"));

    [Fact]
    public void Parse_WithARoundPlaceholderInTheHeader_SaysItBelongsToTheRoundHeader() =>
        Assert.Equal("--header cannot be used: {round} can only be used in --round-header, --round-footer and --round-divider.", ProblemOf("--header", "{round}"));

    [Fact]
    public void Parse_WithNumberFrom_StartsCountingThere()
    {
        Assert.Equal(1, RequestOf()!.Numbers.From);
        Assert.Equal(5, RequestOf("--number", "dot", "--number-from", "5")!.Numbers.From);
    }

    [Fact]
    public void Parse_WithNumberFromButNoNumbering_SaysItNeedsNumber() =>
        Assert.Equal("--number-from needs --number, to say how the lines are numbered.", ProblemOf("--number-from", "5"));

    [Theory]
    [InlineData("0")]
    [InlineData("1001")]
    [InlineData("many")]
    public void Parse_WithABadNumberFrom_SaysWhatIsAllowed(string value) =>
        Assert.Equal($"--number-from needs a whole number from 1 to 1000, not '{value}'.", ProblemOf("--number", "dot", "--number-from", value));

    [Fact]
    public void Parse_WithAStream_PicksTheErrorStreamOrNot()
    {
        Assert.False(RequestOf()!.ToStandardError);
        Assert.False(RequestOf("--stream", "stdout")!.ToStandardError);
        Assert.True(RequestOf("--stream", "STDERR")!.ToStandardError);
    }

    [Fact]
    public void Parse_WithAnUnknownStream_ListsTheChoices() =>
        Assert.Equal("Unknown stream 'stdin'. Choose one of: stdout, stderr.", ProblemOf("--stream", "stdin"));

    [Fact]
    public void Parse_WithAStreamAndAFile_IsRefusedUnlessItIsADryRunOrTheScreen()
    {
        Assert.Equal("--stream picks a screen stream, but --output sends the greetings to a file; leave one out.", ProblemOf("--stream", "stderr", "--output", "o.txt"));
        Assert.Null(ProblemOf("--stream", "stderr", "--output", "-"));
        Assert.Null(ProblemOf("--stream", "stderr", "--output", "o.txt", "--dry-run"));
    }

    [Fact]
    public void Parse_WithNoDryRun_IsARealRun() =>
        Assert.False(RequestOf()!.DryRun);

    [Fact]
    public void Parse_WithDryRun_MarksTheRequestAndTakesNoValue()
    {
        var request = RequestOf("--dry-run", "--name", "Ada")!;

        Assert.True(request.DryRun);
        Assert.Equal(GreetingOf("--name", "Ada"), request.Greeting);
    }

    [Fact]
    public void Parse_WithDryRunTwice_SaysSo() =>
        Assert.Equal("--dry-run was given more than once.", ProblemOf("--dry-run", "--dry-run"));

    [Fact]
    public void Parse_WithDryRun_ShowsTheScreenAsTheDestinationButKeepsTheTarget()
    {
        var request = RequestOf("--dry-run", "--output", "out.txt")!;

        Assert.Equal(OutputTarget.Screen, request.Destination);
        Assert.Equal("out.txt", request.Target.Path);
    }

    [Fact]
    public void Parse_WithNoStyle_UsesTheClassicLayout() =>
        Assert.Equal(GreetingLayout.Classic, RequestOf()!.Layout);

    [Theory]
    [InlineData("classic", ", ", "!")]
    [InlineData("formal", ", ", ".")]
    [InlineData("excited", ", ", "!!!")]
    [InlineData("casual", " ", "")]
    [InlineData("question", ", ", "?")]
    [InlineData("dramatic", ", ", "...")]
    [InlineData("dash", " - ", "")]
    [InlineData("colon", ": ", "")]
    [InlineData("shout", ", ", "!!")]
    [InlineData("surprised", ", ", "?!")]
    [InlineData("cheerful", ", ", "! :)")]
    [InlineData("wavy", ", ", "~")]
    [InlineData("sparkle", ", ", "! *")]
    [InlineData("hearty", ", ", "! <3")]
    [InlineData("grin", ", ", "! :D")]
    [InlineData("wink", ", ", "! ;)")]
    [InlineData("kiss", ", ", "! xo")]
    [InlineData("FORMAL", ", ", ".")]
    public void Parse_WithAStyle_UsesThatLayout(string style, string separator, string terminator)
    {
        var layout = RequestOf("--style", style)!.Layout;

        Assert.Equal(separator, layout.Separator);
        Assert.Equal(terminator, layout.Terminator);
    }

    [Fact]
    public void Parse_WithAnUnknownStyle_ListsTheKnownOnes() =>
        Assert.Equal("Unknown style 'loud'. Choose one of: classic, formal, excited, casual, question, dramatic, dash, colon, shout, surprised, cheerful, wavy, sparkle, hearty, grin, wink, kiss.", ProblemOf("--style", "loud"));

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

    [Theory]
    [InlineData("upper", "HOWDY", "ADA LOVELACE")]
    [InlineData("lower", "howdy", "ada lovelace")]
    [InlineData("title", "Howdy", "Ada Lovelace")]
    [InlineData("UPPER", "HOWDY", "ADA LOVELACE")]
    public void Parse_WithACase_RewritesBothWords(string name, string salutation, string recipient)
    {
        var greeting = GreetingOf("--case", name, "--salutation", "hOwDy", "--name", "aDa lOVELACE")!;

        Assert.Equal(salutation, greeting.Salutation.ToString());
        Assert.Equal(recipient, greeting.Recipient.ToString());
    }

    [Fact]
    public void Parse_WithACase_AlsoRewritesTheDefaults()
    {
        Assert.Equal("HELLO", GreetingOf("--case", "upper")!.Salutation.ToString());
        Assert.Equal("world", GreetingOf("--case", "lower")!.Recipient.ToString());
    }

    [Theory]
    [InlineData("upper", "ADA")]
    [InlineData("lower", "ada")]
    [InlineData("reverse", "adA")]
    public void Parse_WithANameCase_RewritesOnlyTheName(string rule, string expected) =>
        Assert.Equal(expected, GreetingOf("--name", "Ada", "--name-case", rule)!.Recipient.ToString());

    [Fact]
    public void Parse_WithANameCaseAndACase_AppliesTheNameCaseFirst() =>
        Assert.Equal(("hELLO", "ADA"), (GreetingOf("--name", "Ada", "--name-case", "lower", "--case", "swap")!.Salutation.ToString(), GreetingOf("--name", "Ada", "--name-case", "lower", "--case", "swap")!.Recipient.ToString()));

    [Theory]
    [InlineData("upper", "HELLO")]
    [InlineData("lower", "hello")]
    [InlineData("train", "Hello")]
    public void Parse_WithASalutationCase_RewritesOnlyTheOpening(string rule, string expected)
    {
        var greeting = GreetingOf("--name", "Ada", "--salutation-case", rule)!;
        Assert.Equal(expected, greeting.Salutation.ToString());
        Assert.Equal("Ada", greeting.Recipient.ToString());
    }

    [Fact]
    public void Parse_WithASalutationCaseAndALanguageFor_RewritesEachPersonsOpening()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--language-for", "Grace=french", "--salutation-case", "upper")!;
        Assert.Equal(["HELLO", "BONJOUR"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithAnUnknownSalutationCase_SaysSo() =>
        Assert.Equal("Unknown case 'bogus' for --salutation-case. Choose one of: upper, lower, title, swap, mocking, snake, kebab, camel, pascal, reverse, sentence, train, constant, dot, spaced, slash, cobol, flat, pascal-snake, pipe, upper-dot, colon.", ProblemOf("--salutation-case", "bogus"));

    [Fact]
    public void Parse_WithCaseFor_WritesThosePeopleInTheirOwnCase()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--name-case", "lower", "--case-for", "ada=upper, GRACE=reverse")!;
        Assert.Equal(["ADA", "ecarG", "linus"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithCaseForAndCase_AppliesTheWholeCaseAfterwards()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--case-for", "Ada=lower", "--case", "title")!;
        Assert.Equal(["Ada", "Grace"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithCaseForWithoutGroupEach_SaysSo() =>
        Assert.Equal("--case-for needs --group each, to write each person's name in their own case.", ProblemOf("--name", "Ada", "--case-for", "Ada=upper"));

    [Fact]
    public void Parse_WithCaseForNamingNobodyGreeted_SaysSo() =>
        Assert.Equal("--case-for names 'Bob', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--case-for", "Bob=upper"));

    [Fact]
    public void Parse_WithCaseForAnUnknownCase_SaysSo() =>
        Assert.StartsWith("Unknown case 'bogus'. Choose one of: upper,", ProblemOf("--name", "Ada", "--group", "each", "--case-for", "Ada=bogus"));

    [Fact]
    public void Parse_WithAMalformedCaseFor_SaysSo() =>
        Assert.Equal("--case-for needs comma-separated name=case pairs, not 'Ada'.", ProblemOf("--name", "Ada", "--group", "each", "--case-for", "Ada"));

    [Fact]
    public void Parse_WithSalutationFor_OpensForThosePeopleWithTheirOwnWords()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--salutation-for", "grace=Ahoy")!;
        Assert.Equal(["Hello", "Ahoy"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithSalutationForAndLanguageFor_LetsTheWordsWin()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--language-for", "Ada=french,Grace=german", "--salutation-for", "Ada=Howdy", "--salutation-case", "upper")!;
        Assert.Equal(["HOWDY", "HALLO"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithSalutationForWithoutGroupEach_SaysSo() =>
        Assert.Equal("--salutation-for needs --group each, to greet each person with their own words.", ProblemOf("--name", "Ada", "--salutation-for", "Ada=Howdy"));

    [Fact]
    public void Parse_WithSalutationForNamingNobodyGreeted_SaysSo() =>
        Assert.Equal("--salutation-for names 'Bob', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--salutation-for", "Bob=Howdy"));

    [Fact]
    public void Parse_WithAMalformedSalutationFor_SaysSo() =>
        Assert.Equal("--salutation-for needs comma-separated name=words pairs, not 'Ada'.", ProblemOf("--name", "Ada", "--group", "each", "--salutation-for", "Ada"));

    [Fact]
    public void Parse_WithUnusableSalutationForWords_SaysSo() =>
        Assert.StartsWith("--salutation-for cannot use 'a\u0001b' for Ada: ", ProblemOf("--name", "Ada", "--group", "each", "--salutation-for", "Ada=a\u0001b"));

    [Fact]
    public void Parse_WithALanguageCycle_GreetsPeopleInTurn()
    {
        var request = RequestOf("--name", "A,B,C", "--group", "each", "--language-cycle", "french,german")!;
        Assert.Equal(["Bonjour", "Hallo", "Bonjour"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithALanguageCycleAndOverrides_LetsTheOverridesWin()
    {
        var request = RequestOf("--name", "A,B,C", "--group", "each", "--language-cycle", "french,german", "--language-for", "A=spanish", "--salutation-for", "B=Yo", "--case", "upper")!;
        Assert.Equal(["HOLA", "YO", "BONJOUR"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithASalutationCycle_GreetsPeopleInTurn()
    {
        var request = RequestOf("--name", "A,B,C,D", "--group", "each", "--salutation-cycle", "Hi,Yo,Hey")!;
        Assert.Equal(["Hi", "Yo", "Hey", "Hi"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithASalutationCycleAndOverrides_LetsTheOverridesWin()
    {
        var request = RequestOf("--name", "A,B,C", "--group", "each", "--salutation-cycle", "Hi,Yo", "--salutation-for", "A=Hey")!;
        Assert.Equal(["Hey", "Hi", "Yo"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithASalutationCycleWithoutGroupEach_SaysSo() =>
        Assert.Equal("--salutation-cycle needs --group each, to greet each person in the next opening.", ProblemOf("--name", "A", "--salutation-cycle", "Hi"));

    [Fact]
    public void Parse_WithBothCycles_SaysTheyClash() =>
        Assert.Equal("--language-cycle and --salutation-cycle cannot be used together; choose one list to hand out.", ProblemOf("--name", "A", "--group", "each", "--language-cycle", "french", "--salutation-cycle", "Hi"));

    [Fact]
    public void Parse_WithAnOnCycle_GreetsPeopleForDaysInTurn()
    {
        var request = RequestOf("--name", "A,B,C", "--group", "each", "--on-cycle", "monday,2026-12-25")!;
        Assert.Equal(["Happy Monday", "Happy Friday", "Happy Monday"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithAnEchoCycle_SaysGreetingsInTurn()
    {
        var request = RequestOf("--name", "A,B,C", "--group", "each", "--echo-cycle", "1,2")!;
        Assert.Equal(["A", "B", "B", "C"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithAnEchoCycleAndEchoFor_LetsEchoForWinWithoutUsingATurn()
    {
        var request = RequestOf("--name", "A,B,C", "--group", "each", "--echo-cycle", "1,2", "--echo-for", "A=3")!;
        Assert.Equal(["A", "A", "A", "B", "C", "C"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithAnEchoCycleWithoutGroupEach_SaysSo() =>
        Assert.Equal("--echo-cycle needs --group each, to say each person's greeting a number of times in turn.", ProblemOf("--name", "A", "--echo-cycle", "2"));

    [Theory]
    [InlineData("0")]
    [InlineData("1,11")]
    [InlineData("x")]
    public void Parse_WithABadEchoCycle_SaysSo(string value) =>
        Assert.StartsWith("--echo-cycle needs whole numbers from 1 to 10, not '", ProblemOf("--name", "A", "--group", "each", "--echo-cycle", value));

    [Theory]
    [InlineData("french", "--time-of-day", "evening", "Bonsoir")]
    [InlineData("es", "--at", "9", "Buenos d\u00edas")]
    [InlineData("japanese", "--at", "9", "Good morning")]
    public void Parse_WithALanguageAndATimeOfDay_CombinesThem(string language, string option, string value, string expected) =>
        Assert.Equal(expected, GreetingOf("--language", language, option, value)!.Salutation.ToString());

    [Fact]
    public void Parse_WithALanguageAndTimeOfDayAndASalutation_LetsTheSalutationWin() =>
        Assert.Equal("Yo", GreetingOf("--language", "french", "--time-of-day", "evening", "--salutation", "Yo")!.Salutation.ToString());

    [Fact]
    public void Parse_WithALanguageAndTimeFor_UsesTheLanguagesDayPartWords()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--language", "french", "--time-for", "Ada=evening,Grace=9")!;
        Assert.Equal(["Bonsoir", "Bonjour"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithALanguageAndATimeCycle_UsesTheLanguagesDayPartWords()
    {
        var request = RequestOf("--name", "A,B,C", "--group", "each", "--language", "de", "--time-cycle", "morning,night")!;
        Assert.Equal(["Guten Morgen", "Gute Nacht", "Guten Morgen"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithAnUnsupportedLanguageAndTimeFor_KeepsTheEnglishWords()
    {
        var request = RequestOf("--name", "Ada", "--group", "each", "--language", "japanese", "--time-for", "Ada=night")!;
        Assert.Equal("Good night", request.Greeting.Salutation.ToString());
    }

    [Fact]
    public void Parse_WithAsciiOnly_DropsNamesWithOtherCharacters() =>
        Assert.Equal(["Ada"], RequestOf("--name", "Ada,Jos\u00e9", "--group", "each", "--ascii-only")!.Greetings.Select(greeting => greeting.Recipient.ToString()));

    [Fact]
    public void Parse_WithAsciiOnlyAndUnaccent_KeepsTheUnaccentedName() =>
        Assert.Equal(["Ada", "Jose"], RequestOf("--name", "Ada,Jos\u00e9", "--group", "each", "--unaccent", "--ascii-only")!.Greetings.Select(greeting => greeting.Recipient.ToString()));

    [Theory]
    [InlineData("french", "friday", "Bon vendredi")]
    [InlineData("de", "2026-12-25", "Sch\u00f6nen Freitag")]
    [InlineData("japanese", "friday", "Happy Friday")]
    public void Parse_WithALanguageAndADay_UsesTheLanguagesDayWords(string language, string day, string expected) =>
        Assert.Equal(expected, GreetingOf("--language", language, "--on", day)!.Salutation.ToString());

    [Fact]
    public void Parse_WithALanguageAndOnForAndOnCycle_UsesTheLanguagesDayWords()
    {
        var forPeople = RequestOf("--name", "A,B", "--group", "each", "--language", "es", "--on-for", "A=monday")!;
        Assert.Equal(["Feliz lunes", "Hola"], forPeople.Greetings.Select(greeting => greeting.Salutation.ToString()));
        var cycle = RequestOf("--name", "A,B", "--group", "each", "--language", "it", "--on-cycle", "monday,sunday")!;
        Assert.Equal(["Buon luned\u00ec", "Buona domenica"], cycle.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithATitleCycle_PutsTitlesBeforeNamesInTurn()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--title-cycle", "Dr,Prof")!;
        Assert.Equal(["Dr Ada", "Prof Grace", "Dr Linus"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithATitleCycleAndTitleFor_LetsTitleForWinWithoutUsingATurn()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--title-cycle", "Dr,Prof", "--title-for", "Ada=Sir")!;
        Assert.Equal(["Sir Ada", "Dr Grace", "Prof Linus"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithATitleCycleWithoutGroupEach_SaysSo() =>
        Assert.Equal("--title-cycle needs --group each, to put a title before each person's name.", ProblemOf("--name", "Ada", "--title-cycle", "Dr"));

    [Fact]
    public void Parse_WithAnEmptyTitleInTheTitleCycle_SaysSo() =>
        Assert.Equal("--title-cycle has an empty title in its list.", ProblemOf("--name", "Ada", "--group", "each", "--title-cycle", "Dr,"));

    [Fact]
    public void Parse_WithACaseCycle_WritesNamesInTurn()
    {
        var request = RequestOf("--name", "ada,grace,linus,ken", "--group", "each", "--case-cycle", "upper,title")!;
        Assert.Equal(["ADA", "Grace", "LINUS", "Ken"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithACaseCycleAndCaseFor_LetsCaseForWinWithoutUsingATurn()
    {
        var request = RequestOf("--name", "ada,grace,linus", "--group", "each", "--case-cycle", "upper,title", "--case-for", "ada=lower")!;
        Assert.Equal(["ada", "GRACE", "Linus"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithACaseCycleAndATitle_UsesTheCycledCase()
    {
        var request = RequestOf("--name", "ada,grace", "--group", "each", "--case-cycle", "upper,lower", "--title-for", "grace=Dr")!;
        Assert.Equal(["ADA", "Dr grace"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithACaseCycleWithoutGroupEach_SaysSo() =>
        Assert.Equal("--case-cycle needs --group each, to write each person's name in their own case.", ProblemOf("--name", "ada", "--case-cycle", "upper"));

    [Fact]
    public void Parse_WithAnUnknownCaseInTheCaseCycle_SaysSo() =>
        Assert.StartsWith("Unknown case 'bogus'. Choose one of: upper,", ProblemOf("--name", "ada", "--group", "each", "--case-cycle", "bogus"));

    [Fact]
    public void Parse_WithATimeCycle_GreetsPeopleForTimesInTurn()
    {
        var request = RequestOf("--name", "A,B,C", "--group", "each", "--time-cycle", "morning,2pm")!;
        Assert.Equal(["Good morning", "Good afternoon", "Good morning"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithAnUnknownTimeInTheTimeCycle_SaysSo() =>
        Assert.Equal("Unknown time 'dusk'. Choose one of: morning, afternoon, evening, night, or an hour such as 9 or 2pm.", ProblemOf("--name", "A", "--group", "each", "--time-cycle", "dusk"));

    [Fact]
    public void Parse_WithATimeCycleWithoutGroupEach_SaysSo() =>
        Assert.Equal("--time-cycle needs --group each, to greet each person in the next time of day.", ProblemOf("--name", "A", "--time-cycle", "night"));

    [Fact]
    public void Parse_WithATimeCycleAndAnOnCycle_SaysTheyClash() =>
        Assert.Equal("--time-cycle and --on-cycle cannot be used together; choose one list to hand out.", ProblemOf("--name", "A", "--group", "each", "--time-cycle", "night", "--on-cycle", "monday"));

    [Fact]
    public void Parse_WithAnUnknownDayInTheOnCycle_SaysSo() =>
        Assert.Equal("Unknown day 'funday'. Choose one of: monday, tuesday, wednesday, thursday, friday, saturday, sunday, or a date such as 2026-12-25.", ProblemOf("--name", "A", "--group", "each", "--on-cycle", "funday"));

    [Fact]
    public void Parse_WithAnOnCycleWithoutGroupEach_SaysSo() =>
        Assert.Equal("--on-cycle needs --group each, to greet each person in the next day.", ProblemOf("--name", "A", "--on-cycle", "monday"));

    [Fact]
    public void Parse_WithThreeCycles_NamesThemAll() =>
        Assert.Equal("--language-cycle, --salutation-cycle, and --on-cycle cannot be used together; choose one list to hand out.", ProblemOf("--name", "A", "--group", "each", "--language-cycle", "french", "--salutation-cycle", "Hi", "--on-cycle", "monday"));

    [Fact]
    public void Parse_WithAnEmptySalutationInTheCycle_SaysSo() =>
        Assert.Equal("--salutation-cycle has an empty entry in its list.", ProblemOf("--name", "A", "--group", "each", "--salutation-cycle", "Hi,"));

    [Fact]
    public void Parse_WithALanguageCycleWithoutGroupEach_SaysSo() =>
        Assert.Equal("--language-cycle needs --group each, to greet each person in the next language.", ProblemOf("--name", "A,B", "--language-cycle", "french"));

    [Fact]
    public void Parse_WithAnUnknownLanguageInTheCycle_SaysSo() =>
        Assert.StartsWith("Unknown language 'klingon'.", ProblemOf("--name", "A", "--group", "each", "--language-cycle", "french,klingon"));

    [Fact]
    public void Parse_WithAnEmptyLanguageInTheCycle_SaysSo() =>
        Assert.Equal("--language-cycle has an empty language in its list.", ProblemOf("--name", "A", "--group", "each", "--language-cycle", "french,,german"));

    [Fact]
    public void Parse_WithTimeFor_OpensForThosePeopleWithAPartOfTheDay()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--at", "9", "--time-for", "ada=night,Grace=2pm")!;
        Assert.Equal(["Good night", "Good afternoon", "Good morning"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithTimeForAndOtherOverrides_LetsTheLaterOnesWin()
    {
        var request = RequestOf("--name", "A,B", "--group", "each", "--language-for", "A=french,B=french", "--time-for", "A=evening,B=evening", "--salutation-for", "B=Yo")!;
        Assert.Equal(["Good evening", "Yo"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithOnFor_OpensForThosePeopleWithADay()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--on", "monday", "--on-for", "ada=friday,Grace=2026-12-24")!;
        Assert.Equal(["Happy Friday", "Happy Thursday", "Happy Monday"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithOnForAndOtherOverrides_LetsTheLaterOnesWin()
    {
        var request = RequestOf("--name", "A,B,C", "--group", "each", "--time-for", "A=evening,B=evening,C=evening", "--on-for", "A=friday,B=friday", "--salutation-for", "B=Yo")!;
        Assert.Equal(["Happy Friday", "Yo", "Good evening"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithOnForWithoutGroupEach_SaysSo() =>
        Assert.Equal("--on-for needs --group each, to greet each person for their own day.", ProblemOf("--name", "Ada", "--on-for", "Ada=friday"));

    [Fact]
    public void Parse_WithOnForNamingNobodyGreeted_SaysSo() =>
        Assert.Equal("--on-for names 'Bob', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--on-for", "Bob=friday"));

    [Fact]
    public void Parse_WithAnUnknownOnFor_SaysSo() =>
        Assert.Equal("Unknown day 'funday' for Ada. Choose one of: monday, tuesday, wednesday, thursday, friday, saturday, sunday, or a date such as 2026-12-25.", ProblemOf("--name", "Ada", "--group", "each", "--on-for", "Ada=funday"));

    [Fact]
    public void Parse_WithTimeForWithoutGroupEach_SaysSo() =>
        Assert.Equal("--time-for needs --group each, to greet each person for their own time of day.", ProblemOf("--name", "Ada", "--time-for", "Ada=night"));

    [Fact]
    public void Parse_WithTimeForNamingNobodyGreeted_SaysSo() =>
        Assert.Equal("--time-for names 'Bob', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--time-for", "Bob=night"));

    [Fact]
    public void Parse_WithAnUnknownTimeFor_SaysSo() =>
        Assert.Equal("Unknown time 'dusk' for Ada. Choose one of: morning, afternoon, evening, night, or an hour such as 9 or 2pm.", ProblemOf("--name", "Ada", "--group", "each", "--time-for", "Ada=dusk"));

    [Fact]
    public void Parse_WithCountingPlaceholdersInTheBanners_FillsThemIn()
    {
        var request = RequestOf("--name", "A,B,C", "--group", "each", "--repeat", "2", "--header", "{count} x {rounds}", "--footer", "{total} greetings {{done}}")!;
        Assert.Equal("3 x 2", request.Header);
        Assert.Equal("6 greetings {done}", request.Footer);
    }

    [Fact]
    public void Parse_WithFirstAndLastInABanner_NamesTheEndsOfTheRoster()
    {
        var request = RequestOf("--name", "ada,Grace,linus", "--group", "each", "--name-case", "title", "--header", "{first} to {last}")!;
        Assert.Equal("Ada to Linus", request.Header);
    }

    [Fact]
    public void Parse_WithNamesInABanner_ListsEveryoneGreetedAsGreeted()
    {
        var request = RequestOf("--name", "ada,Grace,linus", "--group", "each", "--name-case", "title", "--order", "descending", "--footer", "For {names}")!;
        Assert.Equal("For Linus, Grace, Ada", request.Footer);
    }

    [Theory]
    [InlineData("--header", "Hi {name}", "--header cannot be used: {name} is not a placeholder; use {count}, {rounds}, {total}, {first}, {last}, {names}, {upper}, {sorted}, {initials}, {letters}, {words}, {longest}, {shortest}, {earliest}, {latest}, {distinct}, {palindromes}, {middle}, {reversed}, {vowels}, {consonants}, {average}, {round}, or {{ and }} for braces.")]
    [InlineData("--footer", "oops {count", "--footer cannot be used: {count is not a placeholder; use {count}, {rounds}, {total}, {first}, {last}, {names}, {upper}, {sorted}, {initials}, {letters}, {words}, {longest}, {shortest}, {earliest}, {latest}, {distinct}, {palindromes}, {middle}, {reversed}, {vowels}, {consonants}, {average}, {round}, or {{ and }} for braces.")]
    [InlineData("--footer", "oops }", "--footer cannot be used: a lone } needs doubling (}}) to be printed.")]
    public void Parse_WithABadBannerPlaceholder_SaysSo(string option, string text, string expected) =>
        Assert.Equal(expected, ProblemOf(option, text));

    [Fact]
    public void Parse_WithAPatternInSalutationFor_OpensForEveryoneItMatches()
    {
        var request = RequestOf("--name", "Ada,Grace,Al", "--group", "each", "--salutation-for", "A*=Ahoy")!;
        Assert.Equal(["Ahoy", "Hello", "Ahoy"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithPatternsInLanguageForAndCaseFor_AppliesTheLaterEntryToEachPerson()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--language-for", "*=french,Grace=german", "--case-for", "*=lower,G*=upper")!;
        Assert.Equal(["Bonjour", "Hallo"], request.Greetings.Select(greeting => greeting.Salutation.ToString()));
        Assert.Equal(["ada", "GRACE"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithAPatternMatchingNobody_SaysSo() =>
        Assert.Equal("--salutation-for names 'Z*', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--salutation-for", "Z*=Yo"));

    [Fact]
    public void Parse_WithAnEcho_SaysEachGreetingThatManyTimesInARow()
    {
        var request = RequestOf("--name", "A,B", "--group", "each", "--echo", "3", "--repeat", "2")!;
        Assert.Equal(["A", "A", "A", "B", "B", "B"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
        Assert.Equal(2, request.Times);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("11")]
    [InlineData("twice")]
    public void Parse_WithABadEcho_SaysWhatIsAllowed(string value) =>
        Assert.Equal($"--echo needs a whole number from 1 to 10, not '{value}'.", ProblemOf("--echo", value));

    [Fact]
    public void Parse_WithEchoFor_GivesThosePeopleACountOfTheirOwn()
    {
        var request = RequestOf("--name", "Ada,Bo,Cy", "--group", "each", "--echo", "2", "--echo-for", "A*=1,Cy=3")!;
        Assert.Equal(["Ada", "Bo", "Bo", "Cy", "Cy", "Cy"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithEchoForWithoutGroupEach_SaysSo() =>
        Assert.Equal("--echo-for needs --group each, to say each person's greeting a number of times of their own.", ProblemOf("--name", "Ada", "--echo-for", "Ada=2"));

    [Fact]
    public void Parse_WithEchoForNamingNobodyGreeted_SaysSo() =>
        Assert.Equal("--echo-for names 'Z*', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--echo-for", "Z*=2"));

    [Theory]
    [InlineData("Ada=0")]
    [InlineData("Ada=11")]
    [InlineData("Ada=lots")]
    public void Parse_WithABadEchoFor_SaysWhatIsAllowed(string pair) =>
        Assert.Equal($"--echo-for needs a whole number from 1 to 10 for Ada, not '{pair[4..]}'.", ProblemOf("--name", "Ada", "--group", "each", "--echo-for", pair));

    [Fact]
    public void Parse_WithTitleFor_PutsTitlesBeforeThosePeoplesNames()
    {
        var request = RequestOf("--name", "Ada,Grace,Al", "--group", "each", "--title-for", "A*=Dr,Al=Mr", "--language-for", "Ada=french")!;
        Assert.Equal(["Dr Ada", "Grace", "Mr Al"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
        Assert.Equal("Bonjour", request.Greetings[0].Salutation.ToString());
    }

    [Fact]
    public void Parse_WithTitleForWithoutGroupEach_SaysSo() =>
        Assert.Equal("--title-for needs --group each, to put a title before each person's name.", ProblemOf("--name", "Ada", "--title-for", "Ada=Dr"));

    [Fact]
    public void Parse_WithTitleForNamingNobodyGreeted_SaysSo() =>
        Assert.Equal("--title-for names 'Z*', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--title-for", "Z*=Dr"));

    [Fact]
    public void Parse_WithAMalformedTitleFor_SaysSo() =>
        Assert.Equal("--title-for needs comma-separated name=title pairs, not 'Ada'.", ProblemOf("--name", "Ada", "--group", "each", "--title-for", "Ada"));

    [Fact]
    public void Parse_WithListPerPerson_IncludesTitleFor() =>
        Assert.Contains("--title-for", InformationOf("--list", "per-person")!.Split(Environment.NewLine));

    [Fact]
    public void Parse_WithUnaccent_WritesNamesWithoutAccents() =>
        Assert.Equal("Jose Angstrom", GreetingOf("--name", "Jos\u00e9 \u00c5ngstr\u00f6m", "--unaccent")!.Recipient.ToString());

    [Fact]
    public void Parse_WithUnaccent_RunsBeforeTheLengthFilters() =>
        Assert.Equal("Eve", GreetingOf("--name", "\u00c8ve,Alexandra", "--unaccent", "--max-length", "3")!.Recipient.ToString());

    [Fact]
    public void Parse_WithUnaccentTwice_SaysSo() =>
        Assert.Equal("--unaccent was given more than once.", ProblemOf("--unaccent", "--unaccent"));

    [Fact]
    public void Parse_WithPatternsInOnlyExcludeAndRename_MatchesSeveralNames()
    {
        var request = RequestOf("--name", "Ada,Al,Bo,Robert,Lisa", "--group", "each", "--only", "A*,Rob*,L*", "--exclude", "*sa", "--rename", "Rob*=Bob")!;
        Assert.Equal(["Ada", "Al", "Bob"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithSurnameFirst_WritesNamesSurnameFirst() =>
        Assert.Equal("Lovelace, Ada", GreetingOf("--name", "Ada Lovelace", "--surname-first")!.Recipient.ToString());

    [Fact]
    public void Parse_WithSurnameFirstAndOrder_SortsBySurnameThenWrites()
    {
        var request = RequestOf("--name", "Ada Lovelace,Grace Hopper", "--group", "each", "--order", "surname", "--surname-first")!;
        Assert.Equal(["Hopper, Grace", "Lovelace, Ada"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithSurnameFirstTwice_SaysSo() =>
        Assert.Equal("--surname-first was given more than once.", ProblemOf("--surname-first", "--surname-first"));

    [Fact]
    public void Parse_WithTemplateFor_WritesThosePeoplesLinesFromTheirTemplates()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--template-for", "Ada=Welcome back, {name}!;G*=Dear {name}", "--prefix", "> ")!;
        var formatter = request.Presentation.Formatter;
        Assert.Equal(["> Welcome back, Ada!", "> Dear Grace"], request.Greetings.Select(greeting => formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithTemplateForAndTemplate_UsesTheTemplateForEveryoneElse()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--template", "{name}?", "--template-for", "Ada=!{name}")!;
        Assert.Equal(["!Ada", "Grace?"], request.Greetings.Select(greeting => request.Presentation.Formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithTemplateCycle_HandsTheTemplatesOutInTurn()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--template-cycle", "Hi, {name};Dear {name}")!;
        var formatter = request.Presentation.Formatter;
        Assert.Equal(["Hi, Ada", "Dear Grace", "Hi, Linus"], request.Greetings.Select(greeting => formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithStyleCycle_PunctuatesLinesInTurn()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--style-cycle", "classic,shout")!;
        var formatter = request.Presentation.Formatter;
        Assert.Equal(["Hello, Ada!", "Hello, Grace!!", "Hello, Linus!"], request.Greetings.Select(greeting => formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithStyleCycleAndTemplateFor_LetsTheirTemplateWin()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--style-cycle", "shout,question", "--template-for", "Ada=!{name}")!;
        var formatter = request.Presentation.Formatter;
        Assert.Equal(["!Ada", "Hello, Grace!!"], request.Greetings.Select(greeting => formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithStyleFor_PunctuatesThosePeoplesLinesInTheirStyles()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--style-for", "Ada=shout,G*=question", "--style", "formal")!;
        var formatter = request.Presentation.Formatter;
        Assert.Equal(["Hello, Ada!!", "Hello, Grace?", "Hello, Linus."], request.Greetings.Select(greeting => formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithStyleForAndTemplateFor_LetsTheTemplateWin()
    {
        var request = RequestOf("--name", "Ada", "--group", "each", "--style-for", "Ada=shout", "--template-for", "Ada=!{name}")!;
        Assert.Equal("!Ada", request.Presentation.Formatter.Format(request.Greetings[0]));
    }

    [Fact]
    public void Parse_WithStyleForWithoutGroupEach_SaysSo() =>
        Assert.Equal("--style-for needs --group each, to punctuate each person's line in their own style.", ProblemOf("--name", "Ada", "--style-for", "Ada=shout"));

    [Fact]
    public void Parse_WithStyleForAndAFormat_SaysSo() =>
        Assert.Equal("--format cannot be combined with --style-for, because formatted lines have no punctuation to change; leave one out.", ProblemOf("--name", "Ada", "--group", "each", "--format", "json", "--style-for", "Ada=shout"));

    [Fact]
    public void Parse_WithStyleForNamingNobodyGreeted_SaysSo() =>
        Assert.Equal("--style-for names 'Z*', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--style-for", "Z*=shout"));

    [Fact]
    public void Parse_WithAnUnknownStyleInStyleFor_NamesItAndThePerson() =>
        Assert.StartsWith("--style-for does not know the style 'loud' for Ada. Choose from: classic,", ProblemOf("--name", "Ada", "--group", "each", "--style-for", "Ada=loud"));

    [Fact]
    public void Parse_WithMarkFor_MarksThosePeoplesLinesInsideThePrefix()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--mark-for", "Ada=*", "--prefix", "> ")!;
        var formatter = request.Presentation.Formatter;
        Assert.Equal(["> * Hello, Ada!", "> Hello, Grace!"], request.Greetings.Select(greeting => formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithMarkCycle_HandsMarksOutInTurn()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--mark-cycle", "*,+")!;
        var formatter = request.Presentation.Formatter;
        Assert.Equal(["* Hello, Ada!", "+ Hello, Grace!", "* Hello, Linus!"], request.Greetings.Select(greeting => formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithMarkCycleAndMarkFor_LetsTheirOwnMarkWinAndUseNoTurn()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--mark-cycle", "*,+", "--mark-for", "Ada=>>")!;
        var formatter = request.Presentation.Formatter;
        Assert.Equal([">> Hello, Ada!", "* Hello, Grace!", "+ Hello, Linus!"], request.Greetings.Select(greeting => formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithTagFor_TagsThosePeoplesLinesInsideTheSuffix()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--tag-for", "Ada=(vip)", "--suffix", " <")!;
        var formatter = request.Presentation.Formatter;
        Assert.Equal(["Hello, Ada! (vip) <", "Hello, Grace! <"], request.Greetings.Select(greeting => formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithTagForAndMarkFor_PutsTheMarkBeforeAndTheTagAfter()
    {
        var request = RequestOf("--name", "Ada", "--group", "each", "--mark-for", "Ada=*", "--tag-for", "Ada=(vip)")!;
        Assert.Equal("* Hello, Ada! (vip)", request.Presentation.Formatter.Format(request.Greetings[0]));
    }

    [Fact]
    public void Parse_WithTagCycle_HandsTagsOutInTurnAndTagForUsesNoTurn()
    {
        var request = RequestOf("--name", "Ada,Grace,Linus", "--group", "each", "--tag-cycle", "(a),(b)", "--tag-for", "Ada=(vip)")!;
        var formatter = request.Presentation.Formatter;
        Assert.Equal(["Hello, Ada! (vip)", "Hello, Grace! (a)", "Hello, Linus! (b)"], request.Greetings.Select(greeting => formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithTagCycleWithoutGroupEach_SaysSo() =>
        Assert.Equal("--tag-cycle needs --group each, to put the next tag after each person's line.", ProblemOf("--name", "Ada", "--tag-cycle", "(a)"));

    [Fact]
    public void Parse_WithTagForWithoutGroupEach_SaysSo() =>
        Assert.Equal("--tag-for needs --group each, to put a tag after each person's line.", ProblemOf("--name", "Ada", "--tag-for", "Ada=x"));

    [Fact]
    public void Parse_WithTagForNamingNobodyGreeted_SaysSo() =>
        Assert.Equal("--tag-for names 'Z*', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--tag-for", "Z*=x"));

    [Fact]
    public void Parse_WithAnUnprintableTag_NamesTheOption() =>
        Assert.StartsWith("--tag-for cannot use 'a\u0007b' for Ada: ", ProblemOf("--name", "Ada", "--group", "each", "--tag-for", "Ada=a\u0007b"));

    [Fact]
    public void Parse_WithMarkCycleWithoutGroupEach_SaysSo() =>
        Assert.Equal("--mark-cycle needs --group each, to put the next mark before each person's line.", ProblemOf("--name", "Ada", "--mark-cycle", "*"));

    [Fact]
    public void Parse_WithMarkForWithoutGroupEach_SaysSo() =>
        Assert.Equal("--mark-for needs --group each, to put a mark before each person's line.", ProblemOf("--name", "Ada", "--mark-for", "Ada=*"));

    [Fact]
    public void Parse_WithMarkForNamingNobodyGreeted_SaysSo() =>
        Assert.Equal("--mark-for names 'Z*', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--mark-for", "Z*=*"));

    [Fact]
    public void Parse_WithStyleCycleWithoutGroupEach_SaysSo() =>
        Assert.Equal("--style-cycle needs --group each, to punctuate each person's line in the next style.", ProblemOf("--name", "Ada", "--style-cycle", "shout"));

    [Fact]
    public void Parse_WithStyleCycleAndAStyle_SaysSo() =>
        Assert.Equal("--style cannot be combined with --style-cycle, which sets each line's punctuation; leave one out.", ProblemOf("--name", "Ada", "--group", "each", "--style", "shout", "--style-cycle", "casual"));

    [Fact]
    public void Parse_WithAnUnknownStyleInTheCycle_NamesIt() =>
        Assert.StartsWith("--style-cycle does not know the style 'loud'. Choose from: classic,", ProblemOf("--name", "Ada", "--group", "each", "--style-cycle", "shout,loud"));

    [Fact]
    public void Parse_WithTemplateCycle_KeepsItsPlaceAcrossReadsOfTheFormatter()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--template-cycle", "A {name};B {name}")!;
        Assert.Equal(["A Ada", "B Grace"], request.Greetings.Select(greeting => request.Presentation.Formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithTemplateCycleAndTemplateFor_LetsTheirOwnTemplateWinAndSkipsTheCycleForThem()
    {
        var request = RequestOf("--name", "Ada,Grace", "--group", "each", "--template-cycle", "A {name};B {name}", "--template-for", "Ada=!{name}")!;
        var formatter = request.Presentation.Formatter;
        Assert.Equal(["!Ada", "A Grace"], request.Greetings.Select(greeting => formatter.Format(greeting)));
    }

    [Fact]
    public void Parse_WithTemplateCycleWithoutGroupEach_SaysSo() =>
        Assert.Equal("--template-cycle needs --group each, to write each person's line from the next template.", ProblemOf("--name", "Ada", "--template-cycle", "{name}"));

    [Fact]
    public void Parse_WithTemplateCycleAndAStyle_SaysSo() =>
        Assert.Equal("--style has no effect with --template-cycle, which writes its own lines; leave one out.", ProblemOf("--name", "Ada", "--group", "each", "--style", "shout", "--template-cycle", "{name}"));

    [Fact]
    public void Parse_WithTemplateForWithoutGroupEach_SaysSo() =>
        Assert.Equal("--template-for needs --group each, to write each person's line from their own template.", ProblemOf("--name", "Ada", "--template-for", "Ada={name}"));

    [Fact]
    public void Parse_WithTemplateForNamingNobodyGreeted_SaysSo() =>
        Assert.Equal("--template-for names 'Z*', who is not being greeted.", ProblemOf("--name", "Ada", "--group", "each", "--template-for", "Z*={name}"));

    [Fact]
    public void Parse_WithTidy_CollapsesTheSpacingInsideNames() =>
        Assert.Equal("Lovelace, Ada", GreetingOf("--name", "Ada    Lovelace", "--tidy", "--surname-first")!.Recipient.ToString());

    [Fact]
    public void Parse_WithTidy_RunsBeforeUniqueAndTheFilters()
    {
        var request = RequestOf("--name", "Ada  Lovelace,Ada Lovelace,Bo", "--group", "each", "--tidy", "--unique", "--exclude", "Bo")!;
        Assert.Equal(["Ada Lovelace"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithTidyTwice_SaysSo() =>
        Assert.Equal("--tidy was given more than once.", ProblemOf("--tidy", "--tidy"));

    [Fact]
    public void Parse_WithPrioritise_GreetsThosePeopleFirst()
    {
        var request = RequestOf("--name", "Bo,Ada,Grace,Al", "--group", "each", "--prioritise", "Grace,A*")!;
        Assert.Equal(["Grace", "Ada", "Al", "Bo"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithPrioritiseAndOrder_PrioritisesTheOrderedNamesAndLimitComesAfter()
    {
        var request = RequestOf("--name", "Bo,Ada,Cy,Grace", "--group", "each", "--order", "ascending", "--prioritise", "Grace", "--limit", "2")!;
        Assert.Equal(["Grace", "Ada"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithAnEmptyPrioritiseEntry_SaysSo() =>
        Assert.Equal("--prioritise has an empty name in its list.", ProblemOf("--prioritise", "Ada,"));

    [Fact]
    public void Parse_WithSkipLast_LeavesOutTheLastNames()
    {
        var request = RequestOf("--name", "A,B,C,D", "--group", "each", "--skip", "1", "--skip-last", "2")!;
        Assert.Equal(["B"], request.Greetings.Select(greeting => greeting.Recipient.ToString()));
    }

    [Fact]
    public void Parse_WithSkipLastLeavingNoOne_SaysSo() =>
        Assert.Equal("--skip-last leaves no one to greet.", ProblemOf("--name", "A,B", "--skip-last", "2"));

    [Theory]
    [InlineData("0")]
    [InlineData("1001")]
    [InlineData("many")]
    public void Parse_WithABadSkipLast_SaysWhatIsAllowed(string value) =>
        Assert.Equal($"--skip-last needs a whole number from 1 to 1000, not '{value}'.", ProblemOf("--skip-last", value));

    [Fact]
    public void Parse_WithALanguage_JoinsNamesWithThatLanguagesWordForAnd() =>
        Assert.Equal("Ada, Grace et Linus", GreetingOf("--name", "Ada,Grace,Linus", "--language", "french")!.Recipient.ToString());

    [Fact]
    public void Parse_WithALanguageCode_JoinsNamesWithThatLanguagesWordForAnd() =>
        Assert.Equal("Ada und Grace", GreetingOf("--name", "Ada,Grace", "--language", "de")!.Recipient.ToString());

    [Fact]
    public void Parse_WithALanguageAndAConjunction_UsesTheConjunction() =>
        Assert.Equal("Ada, Grace & Linus", GreetingOf("--name", "Ada,Grace,Linus", "--language", "french", "--conjunction", "&")!.Recipient.ToString());

    [Fact]
    public void Parse_WithoutALanguage_StillJoinsWithAnd() =>
        Assert.Equal("Ada and Grace", GreetingOf("--name", "Ada,Grace")!.Recipient.ToString());

    [Theory]
    [InlineData("friday", "Happy Friday")]
    [InlineData("SUNDAY", "Happy Sunday")]
    public void Parse_WithOn_OpensForThatDay(string day, string expected) =>
        Assert.Equal(expected, GreetingOf("--name", "Ada", "--on", day)!.Salutation.ToString());

    [Fact]
    public void Parse_WithOn_BeatsTheDayPartAndLanguageButNotSalutation()
    {
        Assert.Equal("Happy Monday", GreetingOf("--on", "monday", "--at", "9", "--language", "japanese")!.Salutation.ToString());
        Assert.Equal("Yo", GreetingOf("--on", "monday", "--salutation", "Yo")!.Salutation.ToString());
    }

    [Fact]
    public void Parse_WithAnUnknownDay_SaysSo() =>
        Assert.Equal("Unknown day 'funday'. Choose one of: monday, tuesday, wednesday, thursday, friday, saturday, sunday, a date (yyyy-MM-dd), auto.", ProblemOf("--on", "funday"));

    [Fact]
    public void Parse_WithListDays_ListsTheDays() =>
        Assert.Equal(["monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday"], InformationOf("--list", "days")!.Split(Environment.NewLine));

    [Fact]
    public void Parse_WithAnUnknownNameCase_SaysSo() =>
        Assert.Equal("Unknown case 'bogus' for --name-case. Choose one of: upper, lower, title, swap, mocking, snake, kebab, camel, pascal, reverse, sentence, train, constant, dot, spaced, slash, cobol, flat, pascal-snake, pipe, upper-dot, colon.", ProblemOf("--name-case", "bogus"));

    [Fact]
    public void Parse_WithNoCase_KeepsTheWordsAsTyped() =>
        Assert.Equal("hOwDy", GreetingOf("--salutation", "hOwDy")!.Salutation.ToString());

    [Fact]
    public void Parse_WithAnUnknownCase_ListsTheKnownOnes() =>
        Assert.Equal("Unknown case 'bogus'. Choose one of: upper, lower, title, swap, mocking, snake, kebab, camel, pascal, reverse, sentence, train, constant, dot, spaced, slash, cobol, flat, pascal-snake, pipe, upper-dot, colon.", ProblemOf("--case", "bogus"));

    [Theory]
    [InlineData("english", "Hello")]
    [InlineData("spanish", "Hola")]
    [InlineData("french", "Bonjour")]
    [InlineData("chinese", "\u4f60\u597d")]
    [InlineData("SPANISH", "Hola")]
    public void Parse_WithALanguage_OpensInThatLanguage(string language, string word) =>
        Assert.Equal(word, GreetingOf("--language", language)!.Salutation.ToString());

    [Fact]
    public void Parse_WithALanguageAndASalutation_TheSalutationWins() =>
        Assert.Equal("Howdy", GreetingOf("--language", "spanish", "--salutation", "Howdy")!.Salutation.ToString());

    [Fact]
    public void Parse_WithALanguageAndACase_RewritesTheLanguagesWord() =>
        Assert.Equal("HOLA", GreetingOf("--language", "spanish", "--case", "upper")!.Salutation.ToString());

    [Fact]
    public void Parse_WithALanguage_KeepsTheRecipient() =>
        Assert.Equal(Recipient.World, GreetingOf("--language", "german")!.Recipient);

    [Fact]
    public void Parse_WithAnUnknownLanguage_ListsTheKnownOnes() =>
        Assert.StartsWith("Unknown language 'klingon'. Choose one of: english, spanish, french,", ProblemOf("--language", "klingon"));

    [Theory]
    [InlineData("Ada, Grace", "Ada and Grace")]
    [InlineData("Ada,Grace,Linus", "Ada, Grace and Linus")]
    [InlineData(" Ada ,  Grace ", "Ada and Grace")]
    [InlineData("A,B,C,D", "A, B, C and D")]
    public void Parse_WithSeveralNames_GreetsThemAsOnePhrase(string typed, string phrase) =>
        Assert.Equal(phrase, GreetingOf("--name", typed)!.Recipient.ToString());

    [Fact]
    public void Parse_WithSeveralNamesAndACase_RewritesTheWholePhrase() =>
        Assert.Equal("ADA AND GRACE", GreetingOf("--name", "ada,grace", "--case", "upper")!.Recipient.ToString());

    [Theory]
    [InlineData("Ada,,Grace")]
    [InlineData("Ada,")]
    [InlineData(",Ada")]
    [InlineData("Ada, ,Grace")]
    [InlineData(",")]
    public void Parse_WithAnEmptyNameInTheList_SaysSo(string typed) =>
        Assert.Equal("--name has an empty name in its list.", ProblemOf("--name", typed));

    [Fact]
    public void Parse_WithNoGroup_GreetsSeveralNamesTogether() =>
        Assert.Single(RequestOf("--name", "Ada,Grace")!.Greetings);

    [Fact]
    public void Parse_WithGroupTogether_IsTheDefault() =>
        Assert.Equal(RequestOf("--name", "Ada,Grace"), RequestOf("--name", "Ada,Grace", "--group", "together"));

    [Fact]
    public void Parse_WithGroupEach_GreetsEveryNameOnItsOwn()
    {
        var greetings = RequestOf("--name", "Ada, Grace,Linus", "--group", "each", "--salutation", "Hi")!.Greetings;

        Assert.Equal(["Ada", "Grace", "Linus"], greetings.Select(greeting => greeting.Recipient.ToString()));
        Assert.All(greetings, greeting => Assert.Equal("Hi", greeting.Salutation.ToString()));
    }

    [Fact]
    public void Parse_WithGroupInitial_GreetsNamesSharingALetterTogether() =>
        Assert.Equal(["Ada and Anna", "Grace"], RequestOf("--name", "Ada,Grace,Anna", "--group", "initial")!.Greetings.Select(greeting => greeting.Recipient.ToString()));

    [Fact]
    public void Parse_WithGroupInitialAndAConjunction_JoinsEachLineWithIt() =>
        Assert.Equal(["Ada & alan & Anna"], RequestOf("--name", "Ada,alan,Anna", "--group", "initial", "--conjunction", "&")!.Greetings.Select(greeting => greeting.Recipient.ToString().Replace(", ", " & ")));

    [Fact]
    public void Parse_WithGroupInitialAfterOrdering_GroupsInThatOrder() =>
        Assert.Equal(["Zed", "Anna and Ada"], RequestOf("--name", "Ada,Zed,Anna", "--order", "descending", "--group", "initial")!.Greetings.Select(greeting => greeting.Recipient.ToString()));

    [Fact]
    public void Parse_WithGroupSurname_GreetsPeopleWhoShareASurnameTogether() =>
        Assert.Equal(["Ada Lovelace and Bo Lovelace", "Grace Hopper"], RequestOf("--name", "Ada Lovelace,Grace Hopper,Bo Lovelace", "--group", "surname")!.Greetings.Select(greeting => greeting.Recipient.ToString()));

    [Fact]
    public void Parse_WithGroupInitialAndPerLine_IsRefused() =>
        Assert.Equal("--per-line already says how many names share a line; leave out --group initial.", ProblemOf("--per-line", "2", "--group", "initial"));

    [Fact]
    public void Parse_WithGroupInitialAndLanguageFor_NeedsGroupEach() =>
        Assert.Equal("--language-for needs --group each, to greet each person in their own language.", ProblemOf("--name", "Ada", "--group", "initial", "--language-for", "Ada=french"));

    [Fact]
    public void Parse_WithGroupEachAndACase_RewritesEachName() =>
        Assert.Equal(["ADA", "GRACE"], RequestOf("--name", "ada,grace", "--group", "each", "--case", "upper")!.Greetings.Select(g => g.Recipient.ToString()));

    [Fact]
    public void Parse_WithGroupEachAndOneName_IsJustThatGreeting() =>
        Assert.Single(RequestOf("--name", "Ada", "--group", "each")!.Greetings);

    [Fact]
    public void Parse_WithAnUnknownGroup_ListsTheKnownOnes() =>
        Assert.Equal("Unknown group 'pairs'. Choose one of: together, each, initial, surname.", ProblemOf("--group", "pairs"));

    [Theory]
    [InlineData("morning", "Good morning")]
    [InlineData("afternoon", "Good afternoon")]
    [InlineData("evening", "Good evening")]
    [InlineData("night", "Good night")]
    [InlineData("MORNING", "Good morning")]
    public void Parse_WithATimeOfDay_OpensWithItsWords(string part, string words) =>
        Assert.Equal(words, GreetingOf("--time-of-day", part)!.Salutation.ToString());

    [Fact]
    public void Parse_WithATimeOfDayAndALanguage_TheTimeOfDayWins() =>
        Assert.Equal("Good evening", GreetingOf("--language", "japanese", "--time-of-day", "evening")!.Salutation.ToString());

    [Fact]
    public void Parse_WithATimeOfDayAndASalutation_TheSalutationWins() =>
        Assert.Equal("Howdy", GreetingOf("--time-of-day", "evening", "--salutation", "Howdy")!.Salutation.ToString());

    [Fact]
    public void Parse_WithATimeOfDayAndACase_RewritesTheWords() =>
        Assert.Equal("GOOD MORNING", GreetingOf("--time-of-day", "morning", "--case", "upper")!.Salutation.ToString());

    [Theory]
    [InlineData("noon")]
    [InlineData("auto")]
    public void Parse_WithAnUnknownTimeOfDay_ListsTheKnownOnes(string part) =>
        Assert.Equal($"Unknown time of day '{part}'. Choose one of: morning, afternoon, evening, night, auto.", ProblemOf("--time-of-day", part));

    [Theory]
    [InlineData("times", "morning")]
    [InlineData("groups", "each")]
    public void Parse_WithListTimesOrGroups_ListsThem(string topic, string expectedLine) =>
        Assert.Contains(expectedLine, InformationOf("--list", topic)!.Split(Environment.NewLine));

    [Fact]
    public void Parse_WithASeparator_ReplacesTheStylesSeparator()
    {
        var layout = RequestOf("--separator", " - ")!.Layout;

        Assert.Equal(" - ", layout.Separator);
        Assert.Equal("!", layout.Terminator);
    }

    [Fact]
    public void Parse_WithATerminator_ReplacesTheStylesTerminator()
    {
        var layout = RequestOf("--terminator", "?")!.Layout;

        Assert.Equal(", ", layout.Separator);
        Assert.Equal("?", layout.Terminator);
    }

    [Fact]
    public void Parse_WithAStyleAndATerminator_KeepsTheStylesSeparator()
    {
        var layout = RequestOf("--style", "casual", "--terminator", "...")!.Layout;

        Assert.Equal(" ", layout.Separator);
        Assert.Equal("...", layout.Terminator);
    }

    [Theory]
    [InlineData("--separator", "")]
    [InlineData("--separator", "   ")]
    [InlineData("--terminator", "")]
    public void Parse_WithABlankSeparatorOrTerminator_IsAllowed(string option, string value) =>
        Assert.Null(ProblemOf(option, value));

    [Fact]
    public void Parse_WithAnEmptyTerminator_EndsTheLineWithoutOne() =>
        Assert.Equal("", RequestOf("--terminator", "")!.Layout.Terminator);

    [Theory]
    [InlineData("--separator")]
    [InlineData("--terminator")]
    public void Parse_WithPunctuationThatCannotBePrinted_SaysWhichOption(string option)
    {
        var problem = ProblemOf(option, "a\nb")!;

        Assert.StartsWith($"{option} cannot be used: ", problem);
    }

    [Theory]
    [InlineData("--separator")]
    [InlineData("--terminator")]
    public void Parse_WithPunctuationThatIsTooLong_SaysWhichOption(string option) =>
        Assert.StartsWith($"{option} cannot be used: ", ProblemOf(option, new string('x', 33)));

    [Fact]
    public void Parse_WithNoAlign_PlacesNothing() =>
        Assert.Equal(LineAlignment.None, RequestOf()!.Alignment);

    [Theory]
    [InlineData("left", GreetingAlignment.Left)]
    [InlineData("center", GreetingAlignment.Center)]
    [InlineData("right", GreetingAlignment.Right)]
    public void Parse_WithAnAlignment_UsesTheDefaultWidth(string name, GreetingAlignment kind) =>
        Assert.Equal(new LineAlignment(kind, 80), RequestOf("--align", name)!.Alignment);

    [Fact]
    public void Parse_WithAnAlignmentAndAWidth_UsesBoth() =>
        Assert.Equal(new LineAlignment(GreetingAlignment.Right, 40), RequestOf("--align", "right", "--width", "40")!.Alignment);

    [Fact]
    public void Parse_WithAFill_PadsWithIt() =>
        Assert.Equal(new LineAlignment(GreetingAlignment.Right, 40, '.'), RequestOf("--align", "right", "--width", "40", "--fill", ".")!.Alignment);

    [Fact]
    public void Parse_WithAFillAndNoWidth_UsesTheDefaultWidth() =>
        Assert.Equal(new LineAlignment(GreetingAlignment.Center, 80, '*'), RequestOf("--align", "center", "--fill", "*")!.Alignment);

    [Fact]
    public void Parse_WithAFillButNoAlign_SaysItNeedsAlign() =>
        Assert.Equal("--fill needs --align, to say which padding to fill.", ProblemOf("--fill", "."));

    [Theory]
    [InlineData("ab")]
    [InlineData("\u0007")]
    public void Parse_WithABadFill_SaysItNeedsOneCharacter(string value) =>
        Assert.Equal($"--fill needs a single printable character, not '{value}'.", ProblemOf("--align", "right", "--fill", value));

    [Theory]
    [InlineData("0")]
    [InlineData("201")]
    [InlineData("wide")]
    [InlineData("-5")]
    public void Parse_WithABadWidth_SaysWhatIsNeeded(string width) =>
        Assert.Equal($"--width needs a whole number from 1 to 200, not '{width}'.", ProblemOf("--align", "right", "--width", width));

    [Fact]
    public void Parse_WithAWidthButNoAlignment_SaysAlignIsNeeded() =>
        Assert.Equal("--width needs --align, to say where in that width the line goes.", ProblemOf("--width", "40"));

    [Fact]
    public void Parse_WithAnUnknownAlignment_ListsTheKnownOnes() =>
        Assert.Equal("Unknown alignment 'middle'. Choose one of: left, center, right.", ProblemOf("--align", "middle"));

    [Fact]
    public void Parse_WithListAlignments_ListsThem() =>
        Assert.Contains("center", InformationOf("--list", "alignments")!.Split(Environment.NewLine));

    [Fact]
    public void Parse_WithAnAlignment_SplitsIntoSinglesThatKeepIt() =>
        Assert.All(RequestOf("--name", "A,B", "--group", "each", "--align", "right")!.Singles(), single => Assert.Equal(GreetingAlignment.Right, single.Alignment.Kind));

    [Fact]
    public void Parse_WithNoOutput_WritesToTheStandardOutput() =>
        Assert.Null(RequestOf()!.OutputPath);

    [Fact]
    public void Parse_WithAnOutput_NamesTheFile() =>
        Assert.Equal("greetings.txt", RequestOf("--output", "greetings.txt")!.OutputPath);

    [Fact]
    public void Parse_WithOutputDash_MeansTheStandardOutput() =>
        Assert.Null(RequestOf("--output", "-")!.OutputPath);

    [Fact]
    public void Parse_WithAnOutput_SplitsIntoSinglesThatKeepIt() =>
        Assert.All(RequestOf("--name", "A,B", "--group", "each", "--output", "out.txt")!.Singles(), single => Assert.Equal("out.txt", single.OutputPath));

    [Fact]
    public void Parse_WithNoOutputMode_Replaces() =>
        Assert.False(RequestOf("--output", "out.txt")!.AppendOutput);

    [Theory]
    [InlineData("replace", false)]
    [InlineData("append", true)]
    [InlineData("APPEND", true)]
    public void Parse_WithAnOutputMode_SaysWhetherToAppend(string mode, bool append) =>
        Assert.Equal(append, RequestOf("--output", "out.txt", "--output-mode", mode)!.AppendOutput);

    [Fact]
    public void Parse_WithAnUnknownOutputMode_ListsTheKnownOnes() =>
        Assert.Equal("Unknown output mode 'extend'. Choose one of: replace, append.", ProblemOf("--output", "out.txt", "--output-mode", "extend"));

    [Theory]
    [InlineData]
    [InlineData("--output", "-")]
    public void Parse_WithAnOutputModeButNoFile_SaysOutputIsNeeded(params string[] output) =>
        Assert.Equal("--output-mode needs --output with a file, to say which file to append.", ProblemOf([.. output, "--output-mode", "append"]));

    [Fact]
    public void Parse_WithListOutputModes_ListsThem() =>
        Assert.Equal(["replace", "append"], InformationOf("--list", "output-modes")!.Split(Environment.NewLine));

    [Fact]
    public void Parse_WithAnAppendingOutput_SplitsIntoSinglesThatKeepIt() =>
        Assert.All(RequestOf("--name", "A,B", "--group", "each", "--output", "o", "--output-mode", "append")!.Singles(), single => Assert.True(single.AppendOutput));

    [Fact]
    public void Parse_WithNoPrefixOrSuffix_FramesNothing() =>
        Assert.Equal(LineFrame.None, RequestOf()!.Frame);

    [Fact]
    public void Parse_WithAPrefixAndASuffix_FramesTheLine() =>
        Assert.Equal(new LineFrame("> ", " <"), RequestOf("--prefix", "> ", "--suffix", " <")!.Frame);

    [Theory]
    [InlineData("--prefix", "")]
    [InlineData("--prefix", "   ")]
    [InlineData("--suffix", "")]
    public void Parse_WithABlankPrefixOrSuffix_IsAllowed(string option, string value) =>
        Assert.Null(ProblemOf(option, value));

    [Theory]
    [InlineData("--prefix")]
    [InlineData("--suffix")]
    public void Parse_WithFrameTextThatCannotBePrinted_SaysWhichOption(string option) =>
        Assert.StartsWith($"{option} cannot be used: ", ProblemOf(option, "a\nb"));

    [Fact]
    public void Parse_WithAFrame_SplitsIntoSinglesThatKeepIt() =>
        Assert.All(RequestOf("--name", "A,B", "--group", "each", "--prefix", "- ")!.Singles(), single => Assert.Equal("- ", single.Frame.Prefix));

    [Fact]
    public void Parse_WithNoNumber_DoesNotNumber() =>
        Assert.Equal(LineNumbering.None, RequestOf()!.Numbering);

    [Theory]
    [InlineData("none", LineNumbering.None)]
    [InlineData("dot", LineNumbering.Dot)]
    [InlineData("paren", LineNumbering.Paren)]
    [InlineData("bracket", LineNumbering.Bracket)]
    [InlineData("roman", LineNumbering.Roman)]
    [InlineData("letter", LineNumbering.Letter)]
    [InlineData("hash", LineNumbering.Hash)]
    [InlineData("colon", LineNumbering.Colon)]
    [InlineData("upper-roman", LineNumbering.UpperRoman)]
    [InlineData("upper-letter", LineNumbering.UpperLetter)]
    [InlineData("padded", LineNumbering.Padded)]
    [InlineData("dash", LineNumbering.Dash)]
    [InlineData("slash", LineNumbering.Slash)]
    [InlineData("arrow", LineNumbering.Arrow)]
    [InlineData("pipe", LineNumbering.Pipe)]
    [InlineData("star", LineNumbering.Star)]
    [InlineData("plus", LineNumbering.Plus)]
    [InlineData("equals", LineNumbering.EqualsSign)]
    [InlineData("tilde", LineNumbering.Tilde)]
    [InlineData("caret", LineNumbering.Caret)]
    [InlineData("percent", LineNumbering.Percent)]
    [InlineData("at", LineNumbering.At)]
    [InlineData("dollar", LineNumbering.Dollar)]
    [InlineData("bang", LineNumbering.Bang)]
    public void Parse_WithANumbering_NumbersTheLines(string name, LineNumbering expected) =>
        Assert.Equal(expected, RequestOf("--number", name)!.Numbering);

    [Fact]
    public void Parse_WithAnUnknownNumbering_ListsTheKnownOnes() =>
        Assert.Equal("Unknown numbering 'hex'. Choose one of: none, dot, paren, bracket, roman, letter, hash, colon, upper-roman, upper-letter, padded, dash, slash, arrow, pipe, star, plus, equals, tilde, caret, percent, at, dollar, bang.", ProblemOf("--number", "hex"));

    [Fact]
    public void Parse_WithListNumberings_ListsThem() =>
        Assert.Equal(["none", "dot", "paren", "bracket", "roman", "letter", "hash", "colon", "upper-roman", "upper-letter", "padded", "dash", "slash", "arrow", "pipe", "star", "plus", "equals", "tilde", "caret", "percent", "at", "dollar", "bang"], InformationOf("--list", "numberings")!.Split(Environment.NewLine));

    [Fact]
    public void Parse_WithNoFormat_IsText() =>
        Assert.Equal(LineFormat.Text, RequestOf()!.Presentation.Format);

    [Theory]
    [InlineData("text", LineFormat.Text)]
    [InlineData("json", LineFormat.Json)]
    [InlineData("JSON", LineFormat.Json)]
    [InlineData("csv", LineFormat.Csv)]
    [InlineData("xml", LineFormat.Xml)]
    [InlineData("html", LineFormat.Html)]
    [InlineData("yaml", LineFormat.Yaml)]
    public void Parse_WithAFormat_UsesIt(string name, LineFormat expected) =>
        Assert.Equal(expected, RequestOf("--format", name)!.Presentation.Format);

    [Fact]
    public void Parse_WithAnUnknownFormat_ListsTheKnownOnes() =>
        Assert.Equal("Unknown format 'toml'. Choose one of: text, json, csv, xml, html, yaml.", ProblemOf("--format", "toml"));

    [Theory]
    [InlineData("--style", "formal")]
    [InlineData("--separator", "-")]
    [InlineData("--terminator", "?")]
    public void Parse_WithJsonAndPunctuation_SaysThePunctuationHasNoEffect(string option, string value) =>
        Assert.Equal($"{option} has no effect on --format json, which writes its own line; leave {option} out.", ProblemOf("--format", "json", option, value));

    [Fact]
    public void Parse_WithCsvAndPunctuation_SaysThePunctuationHasNoEffect() =>
        Assert.Equal("--style has no effect on --format csv, which writes its own line; leave --style out.", ProblemOf("--format", "CSV", "--style", "formal"));

    [Fact]
    public void Parse_WithTextAndPunctuation_IsFine() =>
        Assert.Null(ProblemOf("--format", "text", "--style", "formal"));

    [Fact]
    public void Parse_WithJsonAndAFrameOrAlignment_IsFine() =>
        Assert.Null(ProblemOf("--format", "json", "--prefix", "> ", "--align", "right"));

    [Fact]
    public void Parse_WithListFormats_ListsThem() =>
        Assert.Equal(["text", "json", "csv", "xml", "html", "yaml"], InformationOf("--list", "formats")!.Split(Environment.NewLine));

    [Fact]
    public void WithProblemSuffix_AddsToARefusedCommandLinesProblem() =>
        Assert.Equal("Unknown argument '--bogus'. (more)", ProblemOfLine(CommandLine.Parse(["--bogus"]).WithProblemSuffix(" (more)")));

    [Fact]
    public void WithProblemSuffix_LeavesAnAcceptedCommandLineAlone()
    {
        var accepted = CommandLine.Parse([]);

        Assert.Same(accepted, accepted.WithProblemSuffix(" (more)"));
    }

    [Fact]
    public void WithProblemSuffix_RejectsNull() =>
        Assert.Equal("suffix", Assert.Throws<ArgumentNullException>(() => CommandLine.Parse([]).WithProblemSuffix(null!)).ParamName);

    private static string? ProblemOfLine(CommandLine line) => line.Match<string?>(_ => null, problem => problem, _ => null);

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

        Assert.Equal("accepted", Assert.Throws<ArgumentNullException>(() => accepted.Match<int>(null!, _ => 0, _ => 0)).ParamName);
        Assert.Equal("rejected", Assert.Throws<ArgumentNullException>(() => refused.Match<int>(_ => 0, null!, _ => 0)).ParamName);
    }

    private static bool AsksForHelp(params string[] args) =>
        CommandLine.Parse(args).Match(_ => false, _ => false, _ => true);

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
    public void Match_RejectsAMissingInformedPath() =>
        Assert.Equal("informed", Assert.Throws<ArgumentNullException>(() => CommandLine.Parse(["-h"]).Match<int>(_ => 0, _ => 0, null!)).ParamName);

    [Fact]
    public void HelpText_ListsEveryOptionAndStyle()
    {
        foreach (var option in new[] { "--name", "--salutation", "--style", "--repeat", "--case", "--language", "--time-of-day", "--group", "--separator", "--terminator", "--align", "--width", "--output", "--output-mode", "--prefix", "--suffix", "--number", "--format", "--config", "--list", "--help", "--version" })
        {
            Assert.Contains(option, CommandLineHelp.HelpText);
        }

        foreach (var part in DayParts.Names.Concat(GreetingGroupings.Names))
        {
            Assert.Contains(part, CommandLineHelp.HelpText);
        }

        foreach (var language in Languages.Names)
        {
            Assert.Contains(language, CommandLineHelp.HelpText);
        }

        foreach (var name in GreetingCases.Names)
        {
            Assert.Contains(name, CommandLineHelp.HelpText);
        }

        foreach (var style in GreetingStyles.Names)
        {
            Assert.Contains(style, CommandLineHelp.HelpText);
        }
    }

    private static string? InformationOf(params string[] args) =>
        CommandLine.Parse(args).Match<string?>(_ => null, _ => null, text => text);

    [Fact]
    public void Parse_WithHelp_InformsWithTheHelpText() =>
        Assert.Equal(CommandLineHelp.HelpText, InformationOf("--help"));

    [Fact]
    public void Parse_WithVersion_InformsWithTheVersion()
    {
        Assert.Equal(CommandLineHelp.VersionText, InformationOf("--version"));
        Assert.Matches(@"^halcyon \d+\.\d+\.\d+$", CommandLineHelp.VersionText);
    }

    [Fact]
    public void Parse_WithHelpAndVersion_HelpWins() =>
        Assert.Equal(CommandLineHelp.HelpText, InformationOf("--version", "--help"));

    [Fact]
    public void Parse_WithVersionAmongOtherProblems_StillInformsWithTheVersion() =>
        Assert.Equal(CommandLineHelp.VersionText, InformationOf("--bogus", "--version"));

    [Theory]
    [InlineData(1, 2, 3, "halcyon 1.2.3")]
    public void VersionOf_WordsTheNameAndVersion(int major, int minor, int build, string expected) =>
        Assert.Equal(expected, CommandLineHelp.VersionOf(new Version(major, minor, build)));

    [Fact]
    public void VersionOf_WithoutABuildNumber_UsesZero() =>
        Assert.Equal("halcyon 1.0.0", CommandLineHelp.VersionOf(new Version(1, 0)));

    [Fact]
    public void VersionOf_WithNoVersion_SaysUnknown() =>
        Assert.Equal("halcyon unknown", CommandLineHelp.VersionOf(null));

    [Theory]
    [InlineData("styles", "classic")]
    [InlineData("cases", "upper")]
    [InlineData("languages", "spanish")]
    [InlineData("LANGUAGES", "spanish")]
    public void Parse_WithList_InformsWithTheNamesOneOnEachLine(string topic, string expectedLine)
    {
        var lines = InformationOf("--list", topic)!.Split(Environment.NewLine);

        Assert.Contains(expectedLine, lines);
    }

    [Fact]
    public void Parse_WithListLanguages_ListsEveryLanguageInOrder() =>
        Assert.Equal(string.Join(Environment.NewLine, Languages.Names), InformationOf("--list", "languages"));

    [Fact]
    public void Parse_WithListCodes_PairsEveryCodeWithItsLanguage()
    {
        var lines = InformationOf("--list", "codes")!.Split(Environment.NewLine);
        Assert.Equal(Languages.Names.Count, lines.Length);
        Assert.Equal("en = english", lines[0]);
        Assert.Contains("fr = french", lines);
    }

    [Fact]
    public void Parse_WithListPerPerson_ListsTheOptionsThatTreatPeopleDifferently() =>
        Assert.Equal(["--case-for", "--case-cycle", "--language-for", "--time-for", "--on-for", "--salutation-for", "--echo-for", "--echo-cycle", "--title-for", "--title-cycle", "--template-for", "--template-cycle", "--style-cycle", "--style-for", "--mark-for", "--mark-cycle", "--tag-for", "--tag-cycle"], InformationOf("--list", "per-person")!.Split(Environment.NewLine));

    [Fact]
    public void Parse_WithAnUnknownList_ListsTheTopics() =>
        Assert.Equal("Unknown list 'colours'. Choose one of: styles, cases, languages, times, days, groups, orders, alignments, output-modes, numberings, formats, options, timestamps, variables, placeholders, modifiers, codes, round-orders, per-person.", ProblemOf("--list", "colours"));

    [Fact]
    public void Parse_WithListAndABadOption_RefusesTheBadOption() =>
        Assert.Equal("Unknown argument '--bogus'.", ProblemOf("--list", "styles", "--bogus"));

    [Fact]
    public void Parse_RejectsNull()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => CommandLine.Parse(null!));

        Assert.Equal("args", failure.ParamName);
    }
}
