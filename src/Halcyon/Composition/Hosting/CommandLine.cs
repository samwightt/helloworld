using Halcyon.Domain;

namespace Halcyon.Composition.Hosting;

/// <summary>
/// What the user asked for on the command line: whom to greet. Parsing is separate from running so
/// that every spelling of the arguments, good or bad, can be tested without starting an application.
/// A bad command line is a value carrying a <see cref="Problem"/> rather than an exception, because
/// a typo is an expected outcome the entry point reports as usage help.
/// </summary>
internal sealed class CommandLine
{
    /// <summary>The option that names the recipient.</summary>
    public const string NameOption = "--name";

    /// <summary>The one-line usage text shown after a problem.</summary>
    public const string Usage = "Usage: halcyon [--name <name>]";

    /// <summary>Whom to greet, or <see langword="null"/> when the command line had a problem.</summary>
    private readonly Recipient? _recipient;

    /// <summary>Creates a command line that parsed.</summary>
    /// <param name="recipient">Whom to greet.</param>
    private CommandLine(Recipient recipient) => _recipient = recipient;

    /// <summary>Creates a command line that did not parse.</summary>
    /// <param name="problem">What was wrong, in a sentence.</param>
    private CommandLine(string problem) => Problem = problem;

    /// <summary>What was wrong with the arguments, or <see langword="null"/> when they were fine.</summary>
    public string? Problem { get; }

    /// <summary>Whom to greet: the named recipient, or <see cref="Domain.Recipient.World"/> when no name was given.</summary>
    /// <exception cref="InvalidOperationException">The command line had a <see cref="Problem"/>.</exception>
    public Recipient Recipient =>
        _recipient ?? throw new InvalidOperationException($"The command line has no recipient: {Problem}");

    /// <summary>Reads the arguments the process was started with.</summary>
    /// <param name="args">The arguments, as the runtime hands them over.</param>
    /// <returns>The parsed command line, or one whose <see cref="Problem"/> says what was wrong: an unknown argument, a missing or blank name, or a name given twice.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="args"/> is <see langword="null"/>.</exception>
    public static CommandLine Parse(IReadOnlyList<string> args)
    {
        if (args is null)
        {
            throw new ArgumentNullException(nameof(args), "There are no command-line arguments to read.");
        }

        Recipient? named = null;
        for (var i = 0; i < args.Count; i++)
        {
            if (args[i] != NameOption)
            {
                return new CommandLine($"Unknown argument '{args[i]}'.");
            }

            if (named is not null)
            {
                return new CommandLine($"{NameOption} was given more than once.");
            }

            if (i + 1 >= args.Count)
            {
                return new CommandLine($"{NameOption} needs a name.");
            }

            var value = args[++i];
            if (string.IsNullOrWhiteSpace(value))
            {
                return new CommandLine($"{NameOption} needs a name that is not blank.");
            }

            named = new Recipient(value);
        }

        return new CommandLine(named ?? Recipient.World);
    }
}
