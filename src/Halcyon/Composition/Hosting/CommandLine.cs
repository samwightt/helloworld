using Halcyon.Domain;

namespace Halcyon.Composition.Hosting;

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

    /// <summary>The option that asks for the program's version.</summary>
    public const string VersionOption = "--version";

    /// <summary>The option that chooses the letter case of the greeting's words.</summary>
    public const string CaseOption = "--case";

    /// <summary>The option that picks the opening word by language.</summary>
    public const string LanguageOption = "--language";

    /// <summary>The option that lists the choices of another option.</summary>
    public const string ListOption = "--list";

    /// <summary>What <c>--list</c> can list, by topic, so each option's choices are one lookup away.</summary>
    private static readonly NamedTable<IReadOnlyList<string>> Listings = new(
        ("styles", GreetingStyles.Names),
        ("cases", GreetingCases.Names),
        ("languages", GreetingLanguages.Names));

    /// <summary>The option that says whether several names are greeted together or each on a line.</summary>
    public const string GroupOption = "--group";

    /// <summary>The ways to group several names, and whether each is the "one greeting per name" way.</summary>
    private static readonly NamedTable<bool> Groupings = new(("together", false), ("each", true));

    /// <summary>The long and short options that ask for the help text.</summary>
    private static readonly string[] HelpOptions = ["--help", "-h"];

    /// <summary>The program's name and version, as <c>--version</c> prints them.</summary>
    public static string VersionText { get; } = VersionOf(typeof(CommandLine).Assembly.GetName().Version);

    /// <summary>The full help text: the usage line and what each option does.</summary>
    public static string HelpText { get; } = string.Join(
        Environment.NewLine,
        Usage,
        "",
        "Prints a greeting. With no options it prints \"Hello, World!\".",
        "",
        "Options:",
        $"  {NameOption} <name>         Whom to greet; separate several with commas, or use - to read names from input (default: World).",
        $"  {SalutationOption} <word>   The opening word (default: Hello).",
        $"  {StyleOption} <style>       Punctuation: {string.Join(", ", GreetingStyles.Names)} (default: classic).",
        $"  {RepeatOption} <times>      How many times to print it, 1 to {GreetingRequest.MostTimes} (default: 1).",
        $"  {CaseOption} <case>         Letter case of the words: {string.Join(", ", GreetingCases.Names)} (default: as typed).",
        $"  {LanguageOption} <language> Opening word in a language: {string.Join(", ", GreetingLanguages.Names)} (default: english).",
        $"  {GroupOption} <how>         With several names: {string.Join(", ", Groupings.Names)} (default: together).",
        $"  {ListOption} <topic>        List the choices for styles, cases or languages, one per line.",
        "  -h, --help               Show this help and exit.",
        $"  {VersionOption}               Show the version and exit.",
        "",
        "Environment: HALCYON_NAME, HALCYON_SALUTATION, HALCYON_STYLE, HALCYON_REPEAT, HALCYON_CASE and",
        "HALCYON_LANGUAGE set the default for the matching option; an argument overrides them.");

    /// <summary>The one-line usage text shown after a problem.</summary>
    public const string Usage = "Usage: halcyon [--name <name>] [--salutation <word>] [--style <style>] [--repeat <times>] [--case <case>] [--language <language>] [--group <how>] [--list <topic>] [--help] [--version]";

    /// <summary>The options the command line understands.</summary>
    private static readonly string[] Options = [NameOption, SalutationOption, StyleOption, RepeatOption, CaseOption, LanguageOption, GroupOption, ListOption];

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

    /// <summary>The options whose default may come from an environment variable (every one that takes a value except <c>--list</c>).</summary>
    private static readonly string[] EnvironmentOptions = [NameOption, SalutationOption, StyleOption, RepeatOption, CaseOption, LanguageOption];

    /// <summary>Names the environment variable that supplies an option's default.</summary>
    /// <param name="option">The option, such as <c>--name</c>.</param>
    /// <returns>The variable, such as <c>HALCYON_NAME</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="option"/> is <see langword="null"/>.</exception>
    public static string VariableFor(string option)
    {
        if (option is null)
        {
            throw new ArgumentNullException(nameof(option), "There is no option to name an environment variable for.");
        }

        return "HALCYON_" + option.TrimStart('-').ToUpperInvariant();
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
            return new Informing(HelpText);
        }

        if (args.Contains(VersionOption))
        {
            return new Informing(VersionText);
        }

        var values = new Dictionary<string, string>();
        for (var i = 0; i < args.Count; i++)
        {
            var option = args[i];
            if (!Options.Contains(option))
            {
                return Rejected($"Unknown argument '{option}'.");
            }

            if (values.ContainsKey(option))
            {
                return Rejected($"{option} was given more than once.");
            }

            if (i + 1 >= args.Count)
            {
                return Rejected($"{option} needs a value.");
            }

            var value = args[++i];
            if (string.IsNullOrWhiteSpace(value))
            {
                return Rejected($"{option} needs a value that is not blank.");
            }

            values[option] = value;
        }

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

        Func<string, string> recase = text => text;
        if (values.TryGetValue(CaseOption, out var caseName) && !GreetingCases.TryFind(caseName, out recase!))
        {
            return Rejected($"Unknown case '{caseName}'. Choose one of: {string.Join(", ", GreetingCases.Names)}.");
        }

        IReadOnlyList<string> names = [Recipient.World.ToString()];
        if (values.TryGetValue(NameOption, out var typedNames) && !NameList.TrySplit(typedNames, out names))
        {
            return Rejected($"{NameOption} has an empty name in its list.");
        }

        var each = false;
        if (values.TryGetValue(GroupOption, out var grouping) && !Groupings.TryFind(grouping, out each))
        {
            return Rejected($"Unknown group '{grouping}'. Choose one of: {string.Join(", ", Groupings.Names)}.");
        }

        var opening = Salutation.Hello.ToString();
        if (values.TryGetValue(LanguageOption, out var language) && !GreetingLanguages.TryFind(language, out opening!))
        {
            return Rejected($"Unknown language '{language}'. Choose one of: {string.Join(", ", GreetingLanguages.Names)}.");
        }

        var times = 1;
        if (values.TryGetValue(RepeatOption, out var repeat)
            && (!int.TryParse(repeat, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out times)
                || times is < 1 or > GreetingRequest.MostTimes))
        {
            return Rejected($"{RepeatOption} needs a whole number from 1 to {GreetingRequest.MostTimes}, not '{repeat}'.");
        }

        var opener = new Salutation(recase(values.TryGetValue(SalutationOption, out var salutation) ? salutation : opening));
        var recipients = each ? names : [NameList.Phrase(names)];
        return new Accepted(new GreetingRequest(
            recipients.Select(name => Greeting.Of(opener, new Recipient(recase(name)))).ToArray(),
            layout,
            times));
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

    /// <summary>Words the program's name and version the way <c>--version</c> prints them.</summary>
    /// <param name="version">The assembly's version, or <see langword="null"/> when it has none.</param>
    /// <returns>For example <c>halcyon 1.2.3</c>; <c>halcyon unknown</c> when there is no version.</returns>
    internal static string VersionOf(Version? version) =>
        version is null ? "halcyon unknown" : $"halcyon {version.Major}.{version.Minor}.{Math.Max(version.Build, 0)}";
}
