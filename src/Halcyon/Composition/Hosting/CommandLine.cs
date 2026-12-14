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

    /// <summary>The long and short options that ask for the help text.</summary>
    private static readonly string[] HelpOptions = ["--help", "-h"];

    /// <summary>The full help text: the usage line and what each option does.</summary>
    public static string HelpText { get; } = string.Join(
        Environment.NewLine,
        Usage,
        "",
        "Prints a greeting. With no options it prints \"Hello, World!\".",
        "",
        "Options:",
        $"  {NameOption} <name>         Whom to greet (default: World).",
        $"  {SalutationOption} <word>   The opening word (default: Hello).",
        $"  {StyleOption} <style>       Punctuation: {string.Join(", ", GreetingStyles.Names)} (default: classic).",
        $"  {RepeatOption} <times>      How many times to print it, 1 to {GreetingRequest.MostTimes} (default: 1).",
        "  -h, --help               Show this help and exit.");

    /// <summary>The one-line usage text shown after a problem.</summary>
    public const string Usage = "Usage: halcyon [--name <name>] [--salutation <word>] [--style <style>] [--repeat <times>] [--help]";

    /// <summary>The options the command line understands.</summary>
    private static readonly string[] Options = [NameOption, SalutationOption, StyleOption, RepeatOption];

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
    /// <param name="helpRequested">Called when the user asked for the help text instead of a greeting.</param>
    /// <returns>Whatever the chosen path returned.</returns>
    /// <exception cref="ArgumentNullException">Any path is <see langword="null"/>.</exception>
    public abstract TResult Match<TResult>(Func<GreetingRequest, TResult> accepted, Func<string, TResult> rejected, Func<TResult> helpRequested);

    /// <summary>Reads the arguments the process was started with.</summary>
    /// <param name="args">The arguments, as the runtime hands them over.</param>
    /// <returns>An accepted command line holding the request, a help-asked one when <c>--help</c> or <c>-h</c> appears anywhere (help wins over any other problem), or a rejected one saying what was wrong: an unknown argument, a missing or blank value, or an option given twice.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="args"/> is <see langword="null"/>.</exception>
    public static CommandLine Parse(IReadOnlyList<string> args)
    {
        if (args is null)
        {
            throw new ArgumentNullException(nameof(args), "There are no command-line arguments to read.");
        }

        if (args.Any(arg => HelpOptions.Contains(arg)))
        {
            return new HelpAsked();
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

        var layout = GreetingRequest.Default.Layout;
        if (values.TryGetValue(StyleOption, out var style) && !GreetingStyles.TryFind(style, out layout))
        {
            return Rejected($"Unknown style '{style}'. Choose one of: {string.Join(", ", GreetingStyles.Names)}.");
        }

        var times = 1;
        if (values.TryGetValue(RepeatOption, out var repeat)
            && (!int.TryParse(repeat, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out times)
                || times is < 1 or > GreetingRequest.MostTimes))
        {
            return Rejected($"{RepeatOption} needs a whole number from 1 to {GreetingRequest.MostTimes}, not '{repeat}'.");
        }

        return new Accepted(new GreetingRequest(
            Greeting.Of(
                values.TryGetValue(SalutationOption, out var salutation) ? new Salutation(salutation) : Salutation.Hello,
                values.TryGetValue(NameOption, out var name) ? new Recipient(name) : Recipient.World),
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
        public override TResult Match<TResult>(Func<GreetingRequest, TResult> accepted, Func<string, TResult> rejected, Func<TResult> helpRequested) =>
            Required(accepted)(request);
    }

    /// <summary>A command line that was not understood.</summary>
    /// <param name="problem">What was wrong.</param>
    private sealed class Refused(string problem) : CommandLine
    {
        /// <inheritdoc />
        public override TResult Match<TResult>(Func<GreetingRequest, TResult> accepted, Func<string, TResult> rejected, Func<TResult> helpRequested) =>
            Required(rejected)(problem);
    }

    /// <summary>A command line that asked for the help text.</summary>
    private sealed class HelpAsked : CommandLine
    {
        /// <inheritdoc />
        public override TResult Match<TResult>(Func<GreetingRequest, TResult> accepted, Func<string, TResult> rejected, Func<TResult> helpRequested) =>
            Required(helpRequested)();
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
