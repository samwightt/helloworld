using Halcyon.Composition.Hosting.Expansion;
using Halcyon.Domain.Addressing;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli;

/// <summary>
/// What the program says about itself: its usage line, its help text and its version. Kept apart
/// from <see cref="CommandLine"/> so the parser only parses; this text is built from the parser's
/// option names and the choice tables, so it cannot drift from what the parser accepts.
/// </summary>
internal static class CommandLineHelp
{
    /// <summary>The one-line usage text shown after a problem.</summary>
    public const string Usage = "Usage: halcyon [--name <name>] [--salutation <word>] [--style <style>] [--template <text>] [--repeat <times>] [--round-gap <n>] [--header <text>] [--round-header <text>] [--round-footer <text>] [--round-divider <text>] [--round-order <how>] [--footer <text>] [--case <case>] [--language <language>] [--language-for <pairs>] [--time-of-day <part>] [--at <hour>] [--group <how>] [--per-line <n>] [--order <order>] [--shuffle <seed>] [--limit <n>] [--tail <n>] [--exclude <names>] [--only <names>] [--rename <pairs>] [--min-length <n>] [--max-length <n>] [--contains <text>] [--starts-with <text>] [--ends-with <text>] [--skip <n>] [--every <n>] [--truncate <n>] [--title <text>] [--conjunction <word>] [--separator <text>] [--terminator <text>] [--align <where>] [--width <n>] [--fill <char>] [--indent <n>] [--output <file>] [--output-mode <mode>] [--stream <stream>] [--prefix <text>] [--suffix <text>] [--number <style>] [--number-from <n>] [--number-step <n>] [--number-width <n>] [--number-restart <n>] [--number-down] [--format <kind>] [--config <file>] [--timestamp <kind>] [--dry-run] [--unique] [--summary] [--oxford-comma] [--check] [--initials] [--first-names] [--last-names] [--list <topic>] [--help] [--examples] [--version]";

    /// <summary>Worked examples, each a description and the arguments that do it; tests parse every one, so they cannot go stale.</summary>
    public static IReadOnlyList<(string Description, string[] Args)> Examples { get; } =
    [
        ("Greet two people, each on a numbered line", ["--name", "Ada,Grace", "--group", "each", "--number", "dot"]),
        ("Greet in another language, in capitals", ["--language", "spanish", "--case", "upper", "--name", "Ada"]),
        ("Greet whoever is on a guest list, sorted, once each", ["--name", "@guests.txt", "--unique", "--order", "ascending"]),
        ("Greet the first three names, joined with an ampersand", ["--name", "Ada,Grace,Linus,Alan", "--limit", "3", "--conjunction", "&", "--oxford-comma"]),
        ("Centre a greeting in a 40-wide box of dots", ["--align", "center", "--width", "40", "--fill", "."]),
        ("Write JSON lines to a file, appending to it", ["--format", "json", "--name", "Ada,Grace", "--group", "each", "--output", "greetings.jsonl", "--output-mode", "append"]),
        ("See what would be written without writing it", ["--dry-run", "--output", "out.txt", "--summary"]),
        ("Check a command line before relying on it", ["--check", "--style", "formal", "--name", "Ada"]),
    ];

    /// <summary>The examples as <c>--examples</c> prints them: a comment for each, then the command.</summary>
    public static string ExamplesText { get; } = string.Join(
        Environment.NewLine,
        Examples.Select(example => $"# {example.Description}{Environment.NewLine}halcyon {string.Join(' ', example.Args.Select(Quote))}"));

    /// <summary>Quotes an argument for display when it has characters a shell would treat specially.</summary>
    /// <param name="arg">The argument.</param>
    /// <returns>The argument, in double quotes when it holds anything but letters, digits and <c>-_.,@/:</c>.</returns>
    private static string Quote(string arg) =>
        arg.All(character => char.IsLetterOrDigit(character) || "-_.,@/:".Contains(character)) ? arg : $"\"{arg}\"";

    /// <summary>The program's name and version, as <c>--version</c> prints them.</summary>
    public static string VersionText { get; } = VersionOf(typeof(CommandLineHelp).Assembly.GetName().Version);

    /// <summary>The full help text: the usage line, what each option does and the environment variables.</summary>
    public static string HelpText { get; } = string.Join(
        Environment.NewLine,
        Usage,
        "",
        "Prints a greeting. With no options it prints \"Hello, World!\".",
        "",
        "Options:",
        $"  {CommandLine.NameOption} <name>         Whom to greet; separate several with commas, use - to read names from input, @file to read them from a file, one per line, or :user / :host for you / this computer (default: World).",
        $"  {CommandLine.SalutationOption} <word>   The opening word (default: Hello).",
        $"  {CommandLine.StyleOption} <style>       Punctuation: {string.Join(", ", GreetingStyles.Names)} (default: classic).",
        $"  {CommandLine.TemplateOption} <text>     Write each line from a template: {{salutation}} and {{name}} are filled in (add :upper, :title... from --case, as in {{name:upper}}), {{{{ and }}}} write braces ('{{salutation}}, dear {{name}}!'); not with --style, --separator, --terminator or --format.",
        $"  {CommandLine.TemplateForOption} <pairs>  Write chosen people's lines from templates of their own, e.g. 'Ada={{name}}, welcome back!;G*=Dear {{name}}' (pairs end at semicolons); needs --group each; the same placeholders as --template.",
        $"  {CommandLine.RepeatOption} <times>      How many times to print it, 1 to {GreetingRequest.MostTimes} (default: 1).",
        $"  {CommandLine.RoundGapOption} <n>        Blank lines between the rounds of --repeat, 0 to {GreetingRequest.MostRoundGap} (default: 0).",
        $"  {CommandLine.EchoOption} <n>            Say each greeting n times in a row, 1 to {CommandLine.MostEcho} (default: 1); unlike --repeat, which repeats the whole set.",
        $"  {CommandLine.EchoForOption} <pairs>     Say chosen people's greetings a number of times of their own, e.g. Ada=3,B*=2; needs --group each; beats --echo.",
        $"  {CommandLine.EchoCycleOption} <list>    Say greetings a number of times in turn, e.g. 1,2,3; needs --group each; --echo-for beats it, and it beats --echo.",
        $"  {CommandLine.TitleForOption} <pairs>    Put a title before chosen people's names, e.g. Ada=Dr,G*=Prof; needs --group each.",
        $"  {CommandLine.StyleForOption} <pairs>   Punctuate chosen people's lines in styles of their own, e.g. Ada=shout,G*=question; needs --group each; not with --format; --template-for beats it.",
        $"  {CommandLine.MarkForOption} <pairs>    Put a mark and a space before chosen people's lines, e.g. Ada=*,G*=>>; needs --group each; the mark goes inside any --prefix, --number or alignment.",
        $"  {CommandLine.TagForOption} <pairs>     Put a space and a tag after chosen people's lines, e.g. Ada=(vip),G*=<-; needs --group each; the tag goes inside any --suffix or alignment.",
        $"  {CommandLine.TagCycleOption} <list>    Put a space and these tags after lines in turn, e.g. (a),(b); needs --group each; --tag-for beats it and uses up no turn.",
        $"  {CommandLine.MarkCycleOption} <list>   Put these marks and a space before lines in turn, e.g. *,+,-; needs --group each; --mark-for beats it and uses up no turn.",
        $"  {CommandLine.StyleCycleOption} <list>    Punctuate lines in these styles in turn, e.g. classic,shout,question; needs --group each; not with --style, --separator, --terminator, --format or a template.",
        $"  {CommandLine.TemplateCycleOption} <list> Write lines from these templates in turn, e.g. 'Hi {{name}};Dear {{name}}' (entries end at semicolons); needs --group each; --template-for beats it, and it beats --template.",
        $"  {CommandLine.TitleCycleOption} <list>   Put these titles before names in turn, e.g. Dr,Prof; needs --group each; --title-for beats it.",
        $"  {CommandLine.HeaderOption} <text>       A line written once before the first greeting; may be empty for a blank line; {{count}}, {{rounds}} and {{total}} count the greetings; {{first}}, {{last}}, {{names}}, {{upper}}, {{sorted}}, {{initials}}, {{letters}}, {{words}}, {{longest}}, {{shortest}}, {{earliest}}, {{latest}}, {{distinct}}, {{palindromes}}, {{middle}}, {{reversed}}, {{vowels}}, {{consonants}} and {{average}} name the people greeted; {{date}}, {{time}}, {{year}}, {{weekday}}, {{month}} and {{day}} give the moment of the run.",
        $"  {CommandLine.RoundHeaderOption} <text> A line written before each round of a --repeat; {{round}} is the number of the round and the other banner placeholders work as in --header.",
        $"  {CommandLine.RoundOrderOption} <how>     How the order of the names changes between the rounds of a --repeat: same, rotate or alternate (default: same).",
        $"  {CommandLine.RoundDividerOption} <text> A line written between the rounds of a --repeat, after any --round-gap blank lines; {{round}} is the number of the round that follows.",
        $"  {CommandLine.RoundFooterOption} <text> A line written after each round of a --repeat; {{round}} and the other banner placeholders work as in --round-header.",
        $"  {CommandLine.FooterOption} <text>       A line written once after the last greeting of a successful run; may be empty; takes the same counting placeholders.",
        $"  {CommandLine.CaseOption} <case>         Letter case of the words: {string.Join(", ", GreetingCases.Names)} (default: as typed).",
        $"  {CommandLine.NameCaseOption} <case>    Letter case of the names alone, applied before --case (default: as typed).",
        $"  {CommandLine.CaseForOption} <pairs>      Write chosen names in their own case, e.g. Ada=upper,Grace=title; needs --group each.",
        $"  {CommandLine.CaseCycleOption} <list>    Write names in these cases in turn, e.g. upper,lower; needs --group each; --case-for beats it.",
        $"  {CommandLine.SalutationCaseOption} <case> Letter case of the opening words alone, applied before --case (default: as typed).",
        $"  {CommandLine.LanguageOption} <language> Opening word in a language: {string.Join(", ", Languages.Names)} or auto for your locale (default: english).",
        $"  {CommandLine.LanguageForOption} <pairs> Greet some people in their own language: comma-separated name=language pairs (Ada=french); needs --group each; beats --language and --salutation.",
        $"  {CommandLine.SalutationForOption} <pairs> Open with chosen words for chosen people, e.g. Ada=Howdy,Grace=Ahoy; needs --group each; beats --language-for.",
        $"  {CommandLine.LanguageCycleOption} <list> Greet people in turn in these languages, e.g. french,german,spanish; needs --group each; --language-for and --salutation-for beat it.",
        $"  {CommandLine.SalutationCycleOption} <list> Hand out opening words in turn, e.g. Hi,Yo,Hey; needs --group each; not with --language-cycle.",
        $"  {CommandLine.OnCycleOption} <list>     Hand out days of the week or dates in turn, e.g. monday,friday; needs --group each; not with the other cycles.",
        $"  {CommandLine.TimeCycleOption} <list>   Hand out parts of the day or hours in turn, e.g. morning,2pm,night (in the --language's day-part words when it has them); needs --group each; not with the other cycles.",
        $"  {CommandLine.TimeForOption} <pairs>      Open for chosen people with a part of the day or hour, e.g. Ada=night,Grace=2pm, in the --language's day-part words when it has them; needs --group each; beats --language-for.",
        $"  {CommandLine.OnForOption} <pairs>        Open for chosen people with a day or date, e.g. Ada=friday,Grace=2026-12-25; needs --group each; beats --time-for.",
        $"  {CommandLine.TimeOfDayOption} <part>    Opening words for the time of day: {string.Join(", ", DayParts.Names)}, or {AutomaticDayPart.Marker} for now, which also works inside --time-for and --time-cycle (beats --language, but combines with thirteen languages such as spanish, french and german: --language french --at 19 says Bonsoir).",
        $"  {CommandLine.AtOption} <hour>           Open as if it were this hour, 0 to 23 or e.g. 2pm (morning 5-11, afternoon 12-16, evening 17-20, night otherwise); beats --time-of-day.",
        $"  {CommandLine.OnOption} <day>            Open for a day of the week: {string.Join(", ", Weekdays.Names)} ('Happy Friday'), a date such as 2026-12-25 for its day (in spanish, french, german, italian or portuguese words with --language), or auto for today (auto also works inside --on-for and --on-cycle); beats --time-of-day, --at and --language; --salutation beats it.",
        $"  {CommandLine.GroupOption} <how>         With several names: {string.Join(", ", GreetingGroupings.Names)} (default: together).",
        $"  {CommandLine.PerLineOption} <n>         Greet n names on each line, 1 to {CommandLine.MostNames} (Ada and Grace, then Linus); not with --group each.",
        $"  {CommandLine.OrderOption} <order>       Order of several names: {string.Join(", ", GreetingOrders.Names)} (default: given).",
        $"  {CommandLine.PrioritiseOption} <names>  Greet these people first, in this order; entries may be patterns (Grace,A*); after --order and --shuffle, before --skip and --limit.",
        $"  {CommandLine.LimitOption} <n>           Greet only the first n names, 1 to {CommandLine.MostNames}, after --unique and --order (default: all).",
        $"  {CommandLine.ExcludeOption} <names>     Leave out these comma-separated names (or @file, one per line), ignoring case, before --order and --limit.",
        $"  {CommandLine.OnlyOption} <names>        Keep only these comma-separated names (or @file), ignoring case, before --exclude, --order and --limit.",
        $"  {CommandLine.TitleOption} <text>        Put a title in front of every name (Dr makes Dr Ada), after --truncate.",
        $"  {CommandLine.RenameOption} <pairs>      Swap names for others: comma-separated old=new pairs, ignoring case (Bob=Robert), after --only and --exclude.",
        $"  {CommandLine.MinLengthOption} <n>      Leave out names shorter than n characters, 1 to {CommandLine.MostNames}, after --exclude; leaving out everyone is an error.",
        $"  {CommandLine.MaxLengthOption} <n>      Leave out names longer than n characters, 1 to {CommandLine.MostNames}, after --min-length; leaving out everyone is an error.",
        $"  {CommandLine.MinWordsOption} <n>       Leave out names with fewer than n words, 1 to {CommandLine.MostNames}.",
        $"  {CommandLine.MaxWordsOption} <n>       Leave out names with more than n words, 1 to {CommandLine.MostNames} (1 keeps single-word names).",
        $"  {CommandLine.ContainsOption} <text>   Keep only names containing the text, ignoring case, after --max-length; leaving out everyone is an error.",
        $"  {CommandLine.NotContainsOption} <text> Leave out names containing the text, ignoring case, after --contains; leaving out everyone is an error.",
        $"  {CommandLine.StartsWithOption} <text> Keep only names starting with the text, ignoring case, after --contains; leaving out everyone is an error.",
        $"  {CommandLine.NotStartsWithOption} <text> Leave out names starting with the text, ignoring case, after --starts-with; leaving out everyone is an error.",
        $"  {CommandLine.InitialInOption} <letters> Keep only names whose first letter is one of these, ignoring case (e.g. AEIOU), after --starts-with; leaving out everyone is an error.",
        $"  {CommandLine.EndsWithOption} <text>   Keep only names ending with the text, ignoring case, after --starts-with; leaving out everyone is an error.",
        $"  {CommandLine.NotEndsWithOption} <text> Leave out names ending with the text, ignoring case, after --ends-with; leaving out everyone is an error.",
        $"  {CommandLine.EveryOption} <n>           Keep every nth name, 1 to {CommandLine.MostNames}, starting with the first; after --skip, before --limit.",
        $"  {CommandLine.ShuffleOption} <seed>      Shuffle the names; the same seed (0 to {int.MaxValue}) always gives the same order; after --order.",
        $"  {CommandLine.TailOption} <n>            Keep only the last n names, 1 to {CommandLine.MostNames}, after --limit.",
        $"  {CommandLine.SkipOption} <n>            Skip the first n names, 1 to {CommandLine.MostNames}, after --order and before --limit.",
        $"  {CommandLine.SkipLastOption} <n>       Leave out the last n names, 1 to {CommandLine.MostNames}, after --skip and before --every; leaving out everyone is an error.",
        $"  {CommandLine.TruncateOption} <n>        Cut each name longer than n characters (1 to {CommandLine.MostNames}) and add \"...\".",
        $"  {CommandLine.ConjunctionOption} <word>  The word before the last of several names, together (default: {NamePhrasing.DefaultConjunction}).",
        $"  {CommandLine.SeparatorOption} <text>    Text between the salutation and the name; may be empty; overrides --style.",
        $"  {CommandLine.TerminatorOption} <text>   Text at the end of the line; may be empty; overrides --style.",
        $"  {CommandLine.AlignOption} <where>       Place each line: {string.Join(", ", GreetingAlignments.Names)} (default: left).",
        $"  {CommandLine.WidthOption} <n>           Width for --align, 1 to {LineAlignment.MostWidth}, or auto for your terminal's COLUMNS (default: {LineAlignment.DefaultWidth}).",
        $"  {CommandLine.FillOption} <char>         The one character that pads an aligned line, for --align (default: a space).",
        $"  {CommandLine.IndentOption} <n>          Spaces before every line, 0 to {CommandLine.MostIndent}, outside --number, --prefix and --align (default: 0).",
        $"  {CommandLine.ClipOption} <n>            Cut each finished line to n visible characters, ending it with ... ({CommandLine.MostClip.Least} to {CommandLine.MostClip.Most}; default: no cut).",
        $"  {CommandLine.OutputOption} <file>       Write the greetings to a file (replacing it) instead of the screen; - is the screen.",
        $"  {CommandLine.OutputModeOption} <mode>   With --output: {string.Join(", ", GreetingOutputModes.Names)} the file (default: replace).",
        $"  {CommandLine.StreamOption} <stream>     Where greetings shown on the screen go: {string.Join(", ", GreetingStreams.Names)} (default: stdout); not with --output.",
        $"  {CommandLine.PrefixOption} <text>       Text before every line, such as a bullet; may be empty.",
        $"  {CommandLine.SuffixOption} <text>       Text after every line; may be empty.",
        $"  {CommandLine.NumberOption} <style>      Number the lines of each round: {string.Join(", ", GreetingNumberings.Names)} (default: none).",
        $"  {CommandLine.NumberDownOption}        Numbers the lines from the last to the first, for --number; a flag with no value.",
        $"  {CommandLine.NumberRestartOption} <n>   Starts the line numbers over after every n lines, 1 to {NumberSequence.MostRestart}, for --number (default: never).",
        $"  {CommandLine.NumberWidthOption} <n>     Pads the line numbers with zeros to n digits, 1 to {NumberSequence.MostWidth}, for --number (default: 1).",
        $"  {CommandLine.NumberStepOption} <n>      The gap between the numbers of neighbouring lines, 1 to {NumberSequence.MostStep}, for --number (default: 1).",
        $"  {CommandLine.NumberFromOption} <n>      The number the first line gets, 1 to {NumberSequence.MostFrom}, for --number (default: 1).",
        $"  {CommandLine.FormatOption} <kind>       Kind of line: {string.Join(", ", GreetingFormats.Names)}; json, csv, xml, html and yaml write one JSON object, CSV record, XML element, HTML list item or YAML list item per greeting (default: text).",
        $"  {CommandLine.ConfigOption} <file>       Read options from a file of name=value lines (# starts a comment); arguments override it.",
        $"  {CommandLine.TimestampOption} <kind>      Put the current time before every line: {string.Join(", ", GreetingTimestamps.Names)}; replaces --prefix.",
        $"  {CommandLine.DryRunOption}               Show what would be printed on the screen, without writing to --output; a flag with no value.",
        $"  {CommandLine.UniqueOption}                Greet each name once, ignoring case and keeping the first spelling; a flag with no value.",
        $"  {CommandLine.SummaryOption}              Say on standard error how many lines were printed, for how many people and rounds; a flag with no value.",
        $"  {CommandLine.OxfordCommaOption}        Put a comma before the conjunction of three or more names (Ada, Grace, and Linus); a flag with no value.",
        $"  {CommandLine.CheckOption}               Only check the arguments, config file and environment: print and write nothing, exit 0 when they are valid; a flag with no value.",
        $"  {CommandLine.FirstNamesOption}        Greet each name by its first word only (Ada Lovelace becomes Ada), before --initials; a flag with no value.",
        $"  {CommandLine.LastNamesOption}         Greet each name by its last word only (Ada Lovelace becomes Lovelace), before --initials; not with --first-names; a flag with no value.",
        $"  {CommandLine.TidyOption}                Collapse runs of white space inside names to one space (Ada   Lovelace becomes Ada Lovelace), before the other name options; a flag with no value.",
        $"  {CommandLine.UnaccentOption}            Write names without accents (Jos\u00e9 becomes Jose), after --rename and before the length filters; a flag with no value.",
        $"  {CommandLine.AsciiOnlyOption}         Leave out names with any character outside plain ASCII, after --unaccent; leaving out everyone is an error; a flag with no value.",
        $"  {CommandLine.SurnameFirstOption}       Write each name surname first (Ada Lovelace becomes Lovelace, Ada), before --first-names, --last-names and --initials; a flag with no value.",
        $"  {CommandLine.ReverseWordsOption}       Write the words of each name in the opposite order (Ada Lovelace becomes Lovelace Ada); not with --surname-first; a flag with no value.",
        $"  {CommandLine.InitialsOption}            Greet each name by its initials (Ada Lovelace becomes A.L.), before --truncate; a flag with no value.",
        $"  {CommandLine.ListOption} <topic>        List the choices for styles, cases, languages, times, days, groups, orders, alignments, output-modes, numberings, formats, options (every option), timestamps, variables (every environment variable), placeholders or modifiers (what a --template can use), codes (the two-letter language codes) or per-person (the options that take name=value pairs), one per line.",
        "  -h, --help               Show this help and exit.",
        $"  {CommandLine.ExamplesOption}              Show worked examples and exit.",
        $"  {CommandLine.VersionOption}               Show the version and exit.",
        "",
        "A config file sets any option above except --list and --config, by name without the dashes (style=formal); flags such as --dry-run, --unique, --summary, --oxford-comma, --check, --initials, --first-names and --last-names are not settings.",
        "Precedence, highest first: arguments, the config file, environment variables, the defaults.",
        "",
        $"Environment: {string.Join(", ", EnvironmentDefaults.Variables)}",
        "set the default for the matching option; an argument overrides them.",
        string.Join(Environment.NewLine, Halcyon.Composition.Subcommands.SubcommandCatalog.HelpLines));

    /// <summary>Words the program's name and version the way <c>--version</c> prints them.</summary>
    /// <param name="version">The assembly's version, or <see langword="null"/> when it has none.</param>
    /// <returns>For example <c>halcyon 1.2.3</c>; <c>halcyon unknown</c> when there is no version.</returns>
    public static string VersionOf(Version? version) =>
        version is null ? "halcyon unknown" : $"halcyon {version.Major}.{version.Minor}.{Math.Max(version.Build, 0)}";
}
