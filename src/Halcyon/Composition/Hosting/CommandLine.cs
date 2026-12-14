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

    /// <summary>The one-line usage text shown after a problem.</summary>
    public const string Usage = "Usage: halcyon [--name <name>] [--salutation <word>] [--style <style>]";

    /// <summary>The options the command line understands.</summary>
    private static readonly string[] Options = [NameOption, SalutationOption, StyleOption];

    /// <summary>Creates a command line; private so the only kinds are the nested ones.</summary>
    private CommandLine()
    {
    }

    /// <summary>
    /// Takes one of two paths depending on what the arguments turned out to be, so a caller handles
    /// both outcomes in one expression and can never read a request from a command line that has none.
    /// </summary>
    /// <typeparam name="TResult">What each path produces.</typeparam>
    /// <param name="accepted">Called with what to print, and how, when the arguments were understood.</param>
    /// <param name="rejected">Called with a sentence saying what was wrong when they were not.</param>
    /// <returns>Whatever the chosen path returned.</returns>
    /// <exception cref="ArgumentNullException">Either path is <see langword="null"/>.</exception>
    public abstract TResult Match<TResult>(Func<GreetingRequest, TResult> accepted, Func<string, TResult> rejected);

    /// <summary>Reads the arguments the process was started with.</summary>
    /// <param name="args">The arguments, as the runtime hands them over.</param>
    /// <returns>An accepted command line holding the request, or a rejected one saying what was wrong: an unknown argument, a missing or blank value, or an option given twice.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="args"/> is <see langword="null"/>.</exception>
    public static CommandLine Parse(IReadOnlyList<string> args)
    {
        if (args is null)
        {
            throw new ArgumentNullException(nameof(args), "There are no command-line arguments to read.");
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

        return new Accepted(new GreetingRequest(
            Greeting.Of(
                values.TryGetValue(SalutationOption, out var salutation) ? new Salutation(salutation) : Salutation.Hello,
                values.TryGetValue(NameOption, out var name) ? new Recipient(name) : Recipient.World),
            layout));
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
        public override TResult Match<TResult>(Func<GreetingRequest, TResult> accepted, Func<string, TResult> rejected) =>
            Required(accepted)(request);
    }

    /// <summary>A command line that was not understood.</summary>
    /// <param name="problem">What was wrong.</param>
    private sealed class Refused(string problem) : CommandLine
    {
        /// <inheritdoc />
        public override TResult Match<TResult>(Func<GreetingRequest, TResult> accepted, Func<string, TResult> rejected) =>
            Required(rejected)(problem);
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
