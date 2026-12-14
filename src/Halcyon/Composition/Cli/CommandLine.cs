using Halcyon.Composition.Cli.Options;
using Halcyon.Domain.Addressing;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli;

/// <summary>
/// What the user asked for on the command line: the greeting to print: what it says and how it is laid out. Parsing is separate from running so
/// that every spelling of the arguments, good or bad, can be tested without starting an application.
/// A bad command line is a value (a refused command line) rather than an exception, because
/// a typo is an expected outcome the entry point reports as usage help. The two outcomes are two
/// subclasses, so there is no half-filled object with a request that may or may not be there.
/// </summary>
internal abstract class CommandLine
{
    /// <summary>The option that names the recipient.</summary>
    public const string NameOption = "--name";

    /// <summary>The option that chooses the opening word.</summary>
    public const string SalutationOption = "--salutation";

    /// <summary>The option that chooses the layout by name.</summary>
    public const string StyleOption = "--style";

    /// <summary>The option that says how many times to print the greeting.</summary>
    public const string RepeatOption = "--repeat";

    /// <summary>The option that puts blank lines between repeated rounds.</summary>
    public const string RoundGapOption = "--round-gap";

    /// <summary>The option that writes a line before the greetings.</summary>
    public const string HeaderOption = "--header";

    /// <summary>The option that writes a line after the greetings.</summary>
    public const string FooterOption = "--footer";

    /// <summary>The option that picks the opening words by part of the day.</summary>
    public const string TimeOfDayOption = "--time-of-day";

    /// <summary>The option that replaces the text between the salutation and the recipient.</summary>
    public const string SeparatorOption = "--separator";

    /// <summary>The option that replaces the text at the end of the line.</summary>
    public const string TerminatorOption = "--terminator";

    /// <summary>The options whose value may be blank, because an empty or all-space separator or terminator is meaningful.</summary>
    private static readonly string[] BlankAllowedOptions = [SeparatorOption, TerminatorOption, PrefixOption, SuffixOption, HeaderOption, FooterOption];

    /// <summary>The option that places each line at the left, centre or right of a width.</summary>
    public const string AlignOption = "--align";

    /// <summary>The option that sets the width <c>--align</c> places lines in.</summary>
    public const string WidthOption = "--width";

    /// <summary>The option that picks the character used to pad an aligned line.</summary>
    public const string FillOption = "--fill";

    /// <summary>The option that puts spaces before every line.</summary>
    public const string IndentOption = "--indent";

    /// <summary>The most spaces <c>--indent</c> may ask for.</summary>
    public const int MostIndent = 40;

    /// <summary>The name of the option that cuts each line to a number of visible characters.</summary>
    public const string ClipOption = "--clip";

    /// <summary>The smallest and largest number of characters <see cref="ClipOption"/> may keep.</summary>
    public static readonly (int Least, int Most) MostClip = (ClippedGreetingFormatter.Ellipsis.Length, 200);

    /// <summary>The option that writes the greetings to a file instead of the standard output.</summary>
    public const string OutputOption = "--output";

    /// <summary>The option that says whether <c>--output</c> replaces the file or adds to it.</summary>
    public const string OutputModeOption = "--output-mode";

    /// <summary>The option that picks the standard stream the greetings go to when they are not written to a file.</summary>
    public const string StreamOption = "--stream";

    /// <summary>The value of <c>--output</c> that means the standard output, the default.</summary>
    public const string StandardOutputMarker = "-";

    /// <summary>The option that puts text before every line.</summary>
    public const string PrefixOption = "--prefix";

    /// <summary>The option that puts text after every line.</summary>
    public const string SuffixOption = "--suffix";

    /// <summary>The option that numbers the lines of a round.</summary>
    public const string NumberOption = "--number";

    /// <summary>The option that picks the number the first numbered line gets.</summary>
    public const string NumberFromOption = "--number-from";

    /// <summary>The option that chooses what kind of line is written.</summary>
    public const string FormatOption = "--format";

    /// <summary>The option that reads more options from a file; it is read and removed before parsing (see <c>ConfigFile</c> in the Hosting.Expansion namespace).</summary>
    public const string ConfigOption = "--config";

    /// <summary>The option that puts the current time before every line; it is replaced by a <c>--prefix</c> before parsing, so the parser never sees it.</summary>
    public const string TimestampOption = "--timestamp";

    /// <summary>The flag that shows what would be printed without writing anywhere but the screen.</summary>
    public const string DryRunOption = "--dry-run";

    /// <summary>The flag that drops repeated names.</summary>
    public const string UniqueOption = "--unique";

    /// <summary>The flag that puts a comma before the conjunction of three or more names.</summary>
    public const string OxfordCommaOption = "--oxford-comma";

    /// <summary>The flag that reports how many lines were printed.</summary>
    public const string SummaryOption = "--summary";

    /// <summary>The flag that greets people by their initials.</summary>
    public const string InitialsOption = "--initials";

    /// <summary>The flag that greets people by their first names only.</summary>
    public const string FirstNamesOption = "--first-names";

    /// <summary>The flag that greets people by their last names only.</summary>
    public const string LastNamesOption = "--last-names";

    /// <summary>The flag that only checks the command line.</summary>
    public const string CheckOption = "--check";

    /// <summary>The options that stand alone, taking no value.</summary>
    private static readonly string[] FlagOptions = [DryRunOption, UniqueOption, SummaryOption, OxfordCommaOption, CheckOption, InitialsOption, FirstNamesOption, LastNamesOption];

    /// <summary>The option that asks for the program's version.</summary>
    public const string VersionOption = "--version";

    /// <summary>The flag that shows worked examples and exits.</summary>
    public const string ExamplesOption = "--examples";

    /// <summary>The option that chooses the letter case of the greeting's words.</summary>
    public const string CaseOption = "--case";

    /// <summary>The name of the option that sets the letter case of the names alone.</summary>
    public const string NameCaseOption = "--name-case";

    /// <summary>The name of the option that gives individual people their own letter case.</summary>
    public const string CaseForOption = "--case-for";

    /// <summary>The name of the option that sets the letter case of the opening words alone.</summary>
    public const string SalutationCaseOption = "--salutation-case";

    /// <summary>The option that picks the opening word by language.</summary>
    public const string LanguageOption = "--language";

    /// <summary>The option that greets particular people in a language of their own.</summary>
    public const string LanguageForOption = "--language-for";

    /// <summary>The option that gives particular people opening words of their own.</summary>
    public const string SalutationForOption = "--salutation-for";

    /// <summary>The option that writes each line from a template with placeholders.</summary>
    public const string TemplateOption = "--template";

    /// <summary>The option that picks the part of the day from an hour.</summary>
    public const string AtOption = "--at";

    /// <summary>The option that greets a few names per line.</summary>
    public const string PerLineOption = "--per-line";

    /// <summary>The option that lists the choices of another option.</summary>
    public const string ListOption = "--list";

    /// <summary>The option that says whether several names are greeted together or each on a line.</summary>
    public const string GroupOption = "--group";

    /// <summary>The option that puts several names in an order.</summary>
    public const string OrderOption = "--order";

    /// <summary>The option that keeps only the first few names.</summary>
    public const string LimitOption = "--limit";

    /// <summary>The option that leaves some names out.</summary>
    public const string ExcludeOption = "--exclude";

    /// <summary>The option that keeps only some names.</summary>
    public const string OnlyOption = "--only";

    /// <summary>The option that drops names shorter than a given length.</summary>
    public const string MinLengthOption = "--min-length";

    /// <summary>The option that drops names longer than a given length.</summary>
    public const string MaxLengthOption = "--max-length";

    /// <summary>The option that puts a title in front of every name.</summary>
    public const string TitleOption = "--title";

    /// <summary>The option that swaps some names for others.</summary>
    public const string RenameOption = "--rename";

    /// <summary>The option that keeps only names containing some text.</summary>
    public const string ContainsOption = "--contains";

    /// <summary>The option that keeps only names starting with some text.</summary>
    public const string StartsWithOption = "--starts-with";

    /// <summary>The option that keeps only names ending with some text.</summary>
    public const string EndsWithOption = "--ends-with";

    /// <summary>The option that shuffles the names the same way every time for a given seed.</summary>
    public const string ShuffleOption = "--shuffle";

    /// <summary>The option that keeps only the last few names.</summary>
    public const string TailOption = "--tail";

    /// <summary>The option that skips the first few names.</summary>
    public const string SkipOption = "--skip";

    /// <summary>The option that keeps only every nth name.</summary>
    public const string EveryOption = "--every";

    /// <summary>The option that picks the word joining the last of several names.</summary>
    public const string ConjunctionOption = "--conjunction";

    /// <summary>The option that shortens long names.</summary>
    public const string TruncateOption = "--truncate";

    /// <summary>The most names <c>--limit</c> may ask for.</summary>
    public const int MostNames = 1000;

    /// <summary>The long and short options that ask for the help text.</summary>
    private static readonly string[] HelpOptions = ["--help", "-h"];

    /// <summary>The options the command line understands.</summary>
    private static readonly string[] Options = [NameOption, SalutationOption, StyleOption, TemplateOption, RepeatOption, RoundGapOption, HeaderOption, FooterOption, CaseOption, NameCaseOption, CaseForOption, SalutationCaseOption, LanguageOption, LanguageForOption, SalutationForOption, TimeOfDayOption, AtOption, GroupOption, PerLineOption, OrderOption, ShuffleOption, LimitOption, TailOption, ExcludeOption, OnlyOption, RenameOption, MinLengthOption, MaxLengthOption, ContainsOption, StartsWithOption, EndsWithOption, SkipOption, EveryOption, TruncateOption, TitleOption, ConjunctionOption, SeparatorOption, TerminatorOption, AlignOption, WidthOption, FillOption, IndentOption, ClipOption, OutputOption, OutputModeOption, StreamOption, PrefixOption, SuffixOption, NumberOption, NumberFromOption, FormatOption, DryRunOption, UniqueOption, SummaryOption, OxfordCommaOption, CheckOption, InitialsOption, FirstNamesOption, LastNamesOption, ListOption];

    /// <summary>Splits the raw arguments into option values; knows nothing about what any option means.</summary>
    private static readonly OptionScanner Scanner = new(Options, FlagOptions, BlankAllowedOptions);

    /// <summary>Creates a command line; private so the only kinds are the nested ones.</summary>
    private CommandLine()
    {
    }

    /// <summary>
    /// Takes one of three paths depending on what the arguments turned out to be, so a caller handles
    /// every outcome in one expression and can never read a request from a command line that has none.
    /// </summary>
    /// <typeparam name="TResult">What each path produces.</typeparam>
    /// <param name="accepted">Called with what to print, and how, when the arguments were understood.</param>
    /// <param name="rejected">Called with a sentence saying what was wrong when they were not.</param>
    /// <param name="informed">Called with the text to show when the user asked for information (help, the version) instead of a greeting.</param>
    /// <returns>Whatever the chosen path returned.</returns>
    /// <exception cref="ArgumentNullException">Any path is <see langword="null"/>.</exception>
    public abstract TResult Match<TResult>(Func<GreetingRequest, TResult> accepted, Func<string, TResult> rejected, Func<string, TResult> informed);

    /// <summary>The options a config file may set: every option that takes a value except <c>--list</c> (flags such as <c>--dry-run</c> are for one run, not for a profile).</summary>
    public static IReadOnlyList<string> ConfigurableOptions { get; } = Options.Where(option => option != ListOption && !FlagOptions.Contains(option)).ToArray();

    /// <summary>The options whose default may come from an environment variable (every one that takes a value except <c>--list</c>).</summary>
    private static readonly string[] EnvironmentOptions = [NameOption, SalutationOption, StyleOption, RepeatOption, CaseOption, LanguageOption, GroupOption, OrderOption, NumberOption, FormatOption, TimeOfDayOption, AlignOption, WidthOption, PrefixOption, SuffixOption, SeparatorOption, TerminatorOption];

    /// <summary>The environment variables that supply defaults, in the order the options are listed.</summary>
    public static IReadOnlyList<string> EnvironmentVariables { get; } = EnvironmentOptions.Select(VariableFor).ToArray();

    /// <summary>What <c>--list</c> can list, by topic, so each option's choices are one lookup away.</summary>
    private static readonly NamedTable<IReadOnlyList<string>> Listings = new(
        ("styles", GreetingStyles.Names),
        ("cases", GreetingCases.Names),
        ("languages", Languages.Names),
        ("times", DayParts.Names),
        ("groups", GreetingGroupings.Names),
        ("orders", GreetingOrders.Names),
        ("alignments", GreetingAlignments.Names),
        ("output-modes", GreetingOutputModes.Names),
        ("numberings", GreetingNumberings.Names),
        ("formats", GreetingFormats.Names),
        ("options", Options),
        ("timestamps", GreetingTimestamps.Names),
        ("variables", EnvironmentVariables),
        ("placeholders", [TemplateGreetingFormatter.SalutationPlaceholder, TemplateGreetingFormatter.NamePlaceholder]),
        ("modifiers", GreetingCases.Names));

    /// <summary>Names the environment variable that supplies an option's default.</summary>
    /// <param name="option">The option, such as <c>--name</c>.</param>
    /// <returns>The variable, such as <c>HALCYON_NAME</c>; dashes become underscores (<c>HALCYON_TIME_OF_DAY</c>).</returns>
    /// <exception cref="ArgumentNullException"><paramref name="option"/> is <see langword="null"/>.</exception>
    public static string VariableFor(string option)
    {
        if (option is null)
        {
            throw new ArgumentNullException(nameof(option), "There is no option to name an environment variable for.");
        }

        return "HALCYON_" + option.TrimStart('-').Replace('-', '_').ToUpperInvariant();
    }

    /// <summary>
    /// Reads the arguments, filling in any value-taking option they leave out from its environment
    /// variable (<c>HALCYON_NAME</c>, <c>HALCYON_STYLE</c> and so on). An argument always beats the
    /// environment, and a blank variable counts as unset. The arguments are checked on their own first, so
    /// a mistake in them is reported as it always was; only a problem that appears once the environment
    /// is added is blamed on the environment, naming the variables that were used.
    /// </summary>
    /// <param name="args">The arguments, as the runtime hands them over.</param>
    /// <param name="environment">Looks up an environment variable by name, giving <see langword="null"/> when it is not set.</param>
    /// <returns>The parsed command line, as <see cref="Parse(IReadOnlyList{string})"/> gives it.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static CommandLine Parse(IReadOnlyList<string> args, Func<string, string?> environment)
    {
        if (environment is null)
        {
            throw new ArgumentNullException(nameof(environment), "There is no environment to read defaults from.");
        }

        var parsed = Parse(args);
        if (!parsed.Match(_ => true, _ => false, _ => false))
        {
            return parsed;
        }

        var added = new List<string>();
        var used = new List<string>();
        foreach (var option in EnvironmentOptions.Where(option => !args.Contains(option)))
        {
            var variable = VariableFor(option);
            var value = environment(variable);
            if (!string.IsNullOrWhiteSpace(value))
            {
                added.Add(option);
                added.Add(value);
                used.Add(variable);
            }
        }

        if (used.Count == 0)
        {
            return parsed;
        }

        var combined = Parse([.. args, .. added]);
        return combined.Match(
            _ => combined,
            problem => Rejected($"{problem} (Check the environment: {string.Join(", ", used)}.)"),
            _ => combined);
    }

    /// <summary>Reads the arguments the process was started with.</summary>
    /// <param name="args">The arguments, as the runtime hands them over.</param>
    /// <returns>An accepted command line holding the request, an informing one when <c>--help</c>, <c>-h</c> or <c>--version</c> appears anywhere, or one that lists the choices for <c>--list</c> (help wins over version, and both win over any other problem), or a rejected one saying what was wrong: an unknown argument, a missing or blank value, or an option given twice.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="args"/> is <see langword="null"/>.</exception>
    public static CommandLine Parse(IReadOnlyList<string> args)
    {
        if (args is null)
        {
            throw new ArgumentNullException(nameof(args), "There are no command-line arguments to read.");
        }

        if (args.Any(arg => HelpOptions.Contains(arg)))
        {
            return new Informing(CommandLineHelp.HelpText);
        }

        if (args.Contains(ExamplesOption))
        {
            return new Informing(CommandLineHelp.ExamplesText);
        }

        if (args.Contains(VersionOption))
        {
            return new Informing(CommandLineHelp.VersionText);
        }

        var scanned = Scanner.Scan(args);
        if (scanned.Problem is not null)
        {
            return Rejected(scanned.Problem);
        }

        var values = scanned.Values;
        if (values.TryGetValue(ListOption, out var topic))
        {
            return Listings.TryFind(topic, out var listed)
                ? new Informing(string.Join(Environment.NewLine, listed))
                : Rejected($"Unknown list '{topic}'. Choose one of: {string.Join(", ", Listings.Names)}.");
        }

        var layout = GreetingRequest.Default.Layout;
        if (values.TryGetValue(StyleOption, out var style) && !GreetingStyles.TryFind(style, out layout))
        {
            return Rejected($"Unknown style '{style}'. Choose one of: {string.Join(", ", GreetingStyles.Names)}.");
        }

        var customised = Customise(layout, values.GetValueOrDefault(SeparatorOption), values.GetValueOrDefault(TerminatorOption));
        if (customised.Problem is not null)
        {
            return Rejected(customised.Problem);
        }

        layout = customised.Layout!;

        if (!CaseOptions.TryRead(values, out var cases, out var caseProblem))
        {
            return Rejected(caseProblem!);
        }

        IReadOnlyList<string> names = [Recipient.World.ToString()];
        if (values.TryGetValue(NameOption, out var typedNames) && !NameList.TrySplit(typedNames, out names))
        {
            return Rejected($"{NameOption} has an empty name in its list.");
        }

        var selected = NameSelection.Apply(values, names);
        if (selected.Problem is not null)
        {
            return Rejected(selected.Problem);
        }

        names = selected.Names;

        GreetingGroupings.TryFind(NameGrouping.TogetherName, out var nameGrouping);
        if (values.TryGetValue(GroupOption, out var grouping) && !GreetingGroupings.TryFind(grouping, out nameGrouping!))
        {
            return Rejected($"Unknown group '{grouping}'. Choose one of: {string.Join(", ", GreetingGroupings.Names)}.");
        }

        if (!PrintableTextOptions.TryRead(values, [PrefixOption, SuffixOption], out var framingProblem))
        {
            return Rejected(framingProblem!);
        }

        var prefix = values.GetValueOrDefault(PrefixOption);
        var suffix = values.GetValueOrDefault(SuffixOption);

        if (!AlignmentOptions.TryRead(values, out var alignment, out var alignmentProblem))
        {
            return Rejected(alignmentProblem!);
        }

        if (!WholeNumberOption.TryRead(values, IndentOption, 0, MostIndent, out var indentRead, out var indentProblem)
            || !WholeNumberOption.TryRead(values, ClipOption, MostClip.Least, MostClip.Most, out var clip, out indentProblem))
        {
            return Rejected(indentProblem!);
        }

        var indent = indentRead ?? 0;

        if (!OutputOptions.TryRead(values, out var destination, out var outputProblem))
        {
            return Rejected(outputProblem!);
        }

        var opening = Salutation.Hello.ToString();
        if (values.TryGetValue(LanguageOption, out var language) && !Languages.TryFind(language, out opening!))
        {
            return Rejected($"Unknown language '{language}'. Choose one of: {string.Join(", ", Languages.Names)}.");
        }

        if (!DayPartOptions.TryRead(values, out var dayWords, out var dayProblem))
        {
            return Rejected(dayProblem!);
        }

        opening = dayWords ?? opening;

        if (!LineFormatOptions.TryRead(values, out var format, out var template, out var formatProblem))
        {
            return Rejected(formatProblem!);
        }

        if (!NumberingOptions.TryRead(values, out var numbering, out var numberFrom, out var numberingProblem))
        {
            return Rejected(numberingProblem!);
        }

        if (!WholeNumberOption.TryRead(values, RepeatOption, 1, GreetingRequest.MostTimes, out var repeat, out var repeatProblem))
        {
            return Rejected(repeatProblem!);
        }

        var times = repeat ?? 1;

        if (!PrintableTextOptions.TryRead(values, [HeaderOption, FooterOption], out var bannerProblem))
        {
            return Rejected(bannerProblem!);
        }

        if (!WholeNumberOption.TryRead(values, RoundGapOption, 0, GreetingRequest.MostRoundGap, out var gapRead, out var gapProblem))
        {
            return Rejected(gapProblem!);
        }

        var gap = gapRead ?? 0;

        var opener = new Salutation(cases.Opening(values.TryGetValue(SalutationOption, out var salutation) ? salutation : opening));
        if (!PrintableTextOptions.TryRead(values, [ConjunctionOption], out var conjunctionProblem))
        {
            return Rejected(conjunctionProblem!);
        }

        var conjunction = values.GetValueOrDefault(ConjunctionOption);
        if (values.ContainsKey(PerLineOption) && !nameGrouping.IsTogether)
        {
            return Rejected($"{PerLineOption} already says how many names share a line; leave out {GroupOption} {nameGrouping.Name}.");
        }

        if (!WholeNumberOption.TryRead(values, PerLineOption, 1, MostNames, out var perLineRead, out var perLineProblem))
        {
            return Rejected(perLineProblem!);
        }

        var perLine = perLineRead ?? names.Count;

        var phrases = NamePhrasing.Lines(
            names,
            values.ContainsKey(PerLineOption) ? NameGrouping.PerLine(perLine) : nameGrouping,
            conjunction ?? NamePhrasing.DefaultConjunction,
            values.ContainsKey(OxfordCommaOption));
        IReadOnlyList<KeyValuePair<string, Func<string, string>>> casesFor = [];
        if (values.TryGetValue(CaseForOption, out var caseFor))
        {
            if (!nameGrouping.EachPerson)
            {
                return Rejected($"{CaseForOption} needs {GroupOption} each, to write each person's name in their own case.");
            }

            if (!CaseOverrides.TryRead(caseFor, out casesFor, out var caseForProblem))
            {
                return Rejected(caseForProblem!);
            }
        }

        var casing = new NameCasing(cases.Name, casesFor);
        var unknown = casing.Unmatched(phrases);
        if (unknown.Count > 0)
        {
            return Rejected($"{CaseForOption} names '{unknown[0]}', who is not being greeted.");
        }

        var recipients = phrases.Select(name => new Recipient(cases.Whole(casing.Apply(name)))).ToArray();
        IReadOnlyList<KeyValuePair<string, Salutation>> own = [];
        if (values.TryGetValue(LanguageForOption, out var languageFor))
        {
            if (!nameGrouping.EachPerson)
            {
                return Rejected($"{LanguageForOption} needs {GroupOption} each, to greet each person in their own language.");
            }

            if (!LanguageOverrides.TryRead(languageFor, cases.Opening, out own, out var languageProblem))
            {
                return Rejected(languageProblem!);
            }

            if (Absent(opener, own, recipients) is { } absentLanguage)
            {
                return Rejected($"{LanguageForOption} names '{absentLanguage}', who is not being greeted.");
            }
        }

        if (values.TryGetValue(SalutationForOption, out var salutationFor))
        {
            if (!nameGrouping.EachPerson)
            {
                return Rejected($"{SalutationForOption} needs {GroupOption} each, to greet each person with their own words.");
            }

            if (!SalutationOverrides.TryRead(salutationFor, cases.Opening, out var worded, out var wordedProblem))
            {
                return Rejected(wordedProblem!);
            }

            if (Absent(opener, worded, recipients) is { } absentWords)
            {
                return Rejected($"{SalutationForOption} names '{absentWords}', who is not being greeted.");
            }

            own = [.. own, .. worded];
        }

        var plan = new SalutationPlan(opener, own);

        return new Accepted(new GreetingRequest(
            plan.Greet(recipients),
            new LinePresentation(layout, new LineFrame(prefix ?? "", suffix ?? ""), alignment, format, indent) { Template = template, Clip = clip },
            times,
            destination.Target,
            numbering,
            values.ContainsKey(DryRunOption))
        {
            Summary = values.ContainsKey(SummaryOption),
            Check = values.ContainsKey(CheckOption),
            RoundGap = gap,
            NumberFrom = numberFrom,
            ToStandardError = destination.ToStandardError,
            Header = values.GetValueOrDefault(HeaderOption),
            Footer = values.GetValueOrDefault(FooterOption),
        });
    }

    /// <summary>Finds the first person given their own salutation who is not being greeted.</summary>
    /// <param name="opener">The salutation everyone else gets.</param>
    /// <param name="own">The people with their own salutation.</param>
    /// <param name="recipients">Who is greeted.</param>
    /// <returns>The first name that matches no recipient, or <see langword="null"/> when every one is greeted.</returns>
    private static string? Absent(Salutation opener, IReadOnlyList<KeyValuePair<string, Salutation>> own, IReadOnlyList<Recipient> recipients) =>
        new SalutationPlan(opener, own).Unmatched(recipients).FirstOrDefault();

    /// <summary>Puts a user's own separator and terminator over a style's.</summary>
    /// <param name="layout">The style's layout.</param>
    /// <param name="separator">The user's separator, or <see langword="null"/> to keep the style's.</param>
    /// <param name="terminator">The user's terminator, or <see langword="null"/> to keep the style's.</param>
    /// <returns>The layout to use, or a sentence saying which option's text cannot be printed.</returns>
    private static (GreetingLayout? Layout, string? Problem) Customise(GreetingLayout layout, string? separator, string? terminator)
    {
        if (separator is null && terminator is null)
        {
            return (layout, null);
        }

        var texts = new Dictionary<string, string>();
        if (separator is not null)
        {
            texts[SeparatorOption] = separator;
        }

        if (terminator is not null)
        {
            texts[TerminatorOption] = terminator;
        }

        if (!PrintableTextOptions.TryRead(texts, [SeparatorOption, TerminatorOption], out var problem))
        {
            return (null, problem);
        }

        return (new GreetingLayout(separator ?? layout.Separator, terminator ?? layout.Terminator), null);
    }

    /// <summary>Tells whether text can be printed as part of a line.</summary>
    /// <param name="text">The text to check.</param>
    /// <returns><see langword="true"/> when the text can be used as punctuation.</returns>
    internal static bool CanPrint(string text) => PrintableTextOptions.TryUse(text, out _);

    /// <summary>Adds words to the problem of a refused command line.</summary>
    /// <param name="suffix">What to add after the problem.</param>
    /// <returns>A refused command line with the longer problem; an accepted or informing one is returned as it is.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="suffix"/> is <see langword="null"/>.</exception>
    public CommandLine WithProblemSuffix(string suffix)
    {
        if (suffix is null)
        {
            throw new ArgumentNullException(nameof(suffix), "There is nothing to add to the problem.");
        }

        return Match(_ => this, problem => Rejected(problem + suffix), _ => this);
    }

    /// <summary>Creates the command line that says what was wrong.</summary>
    /// <param name="problem">What was wrong, in a sentence.</param>
    /// <returns>A rejected command line.</returns>
    private static CommandLine Rejected(string problem) => new Refused(problem);

    /// <summary>A command line that was understood.</summary>
    /// <param name="request">What to print, and how.</param>
    private sealed class Accepted(GreetingRequest request) : CommandLine
    {
        /// <inheritdoc />
        public override TResult Match<TResult>(Func<GreetingRequest, TResult> accepted, Func<string, TResult> rejected, Func<string, TResult> informed) =>
            Required(accepted)(request);
    }

    /// <summary>A command line that was not understood.</summary>
    /// <param name="problem">What was wrong.</param>
    private sealed class Refused(string problem) : CommandLine
    {
        /// <inheritdoc />
        public override TResult Match<TResult>(Func<GreetingRequest, TResult> accepted, Func<string, TResult> rejected, Func<string, TResult> informed) =>
            Required(rejected)(problem);
    }

    /// <summary>A command line that asked to be told something rather than to greet.</summary>
    /// <param name="text">What to tell the user.</param>
    private sealed class Informing(string text) : CommandLine
    {
        /// <inheritdoc />
        public override TResult Match<TResult>(Func<GreetingRequest, TResult> accepted, Func<string, TResult> rejected, Func<string, TResult> informed) =>
            Required(informed)(text);
    }

    /// <summary>Insists a path was given.</summary>
    /// <typeparam name="TDelegate">The path's type.</typeparam>
    /// <param name="path">The path to check.</param>
    /// <param name="name">Filled in by the compiler with the argument's expression.</param>
    /// <returns><paramref name="path"/>, known not to be <see langword="null"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="path"/> is <see langword="null"/>.</exception>
    private static TDelegate Required<TDelegate>(TDelegate? path, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(path))] string? name = null)
        where TDelegate : class =>
        path ?? throw new ArgumentNullException(name, "A command line needs a path for each outcome.");
}
