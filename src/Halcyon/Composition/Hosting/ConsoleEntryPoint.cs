using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
using Halcyon.Composition.Hosting.Expansion;
using Halcyon.Composition.Support;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Composition.Hosting;

/// <summary>
/// The process entry logic as a class rather than top-level statements: starts the console host
/// and returns the outcome. Top-level code cannot be called from a test, so moving it here
/// makes "what the executable does when run" directly testable, end to end, against redirected
/// console streams.
/// </summary>
internal static class ConsoleEntryPoint
{
    /// <summary>Builds the console application on the real standard streams and runs it.</summary>
    /// <returns>The application's outcome, which becomes the process exit code.</returns>
    public static ExitCode Run() => Run(ApplicationHost.Console());

    /// <summary>
    /// Runs the console application as the command line asks. A bad command line prints what was
    /// wrong and the usage on the standard error and ends with <see cref="UsageError"/>, without
    /// building an application; <c>--help</c> and <c>--version</c> print their text and succeed.
    /// </summary>
    /// <param name="args">The process's command-line arguments.</param>
    /// <returns>The application's outcome, or <see cref="UsageError"/> when the arguments were not understood.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="args"/> is <see langword="null"/>.</exception>
    public static ExitCode Run(string[] args) => Run(args, ProcessContext.Real);

    /// <summary>Runs the console application as the command line and the given environment ask (see <see cref="CommandLine"/>).</summary>
    /// <param name="args">The process's command-line arguments.</param>
    /// <param name="environment">Looks up an environment variable by name, giving <see langword="null"/> when it is not set.</param>
    /// <returns>The application's outcome, or <see cref="UsageError"/> when the arguments or the environment were not understood.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ExitCode Run(string[] args, Func<string, string?> environment) =>
        Run(args, ProcessContext.Real.WithEnvironment(environment));

    /// <summary>Runs the console application as the command line, the given environment and the given input ask.</summary>
    /// <param name="args">The process's command-line arguments.</param>
    /// <param name="environment">Looks up an environment variable by name, giving <see langword="null"/> when it is not set.</param>
    /// <param name="input">Where names are read from when <c>--name -</c> is given; not read otherwise.</param>
    /// <returns>The application's outcome, or <see cref="UsageError"/> when the arguments, the environment or the input were not understood.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ExitCode Run(string[] args, Func<string, string?> environment, TextReader input) =>
        Run(args, ProcessContext.Real.WithEnvironment(environment).WithInput(input));

    /// <summary>Runs the console application as the command line, the given environment, input and clock ask.</summary>
    /// <param name="args">The process's command-line arguments.</param>
    /// <param name="environment">Looks up an environment variable by name, giving <see langword="null"/> when it is not set.</param>
    /// <param name="input">Where names are read from when <c>--name -</c> is given; not read otherwise.</param>
    /// <param name="now">Gives the current local time; not called unless <c>--time-of-day auto</c> is given.</param>
    /// <returns>The application's outcome, or <see cref="UsageError"/> when the arguments, the environment or the input were not understood.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ExitCode Run(string[] args, Func<string, string?> environment, TextReader input, Func<DateTime> now) =>
        Run(args, ProcessContext.Real.WithEnvironment(environment).WithInput(input).WithClock(now));

    /// <summary>
    /// Runs the console application as the command line asks, against the given view of the process's
    /// surroundings. <c>--name -</c> reads names from its input, <c>--time-of-day auto</c> asks its clock
    /// and <c>--output</c> opens a file through it.
    /// </summary>
    /// <param name="args">The process's command-line arguments.</param>
    /// <param name="context">The environment, input, clock and file access the run may use.</param>
    /// <returns>
    /// The application's outcome; <see cref="UsageError"/> when the arguments, the environment or the input were
    /// not understood; <see cref="ExitCode.Failure"/> when the output file could not be written.
    /// </returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ExitCode Run(string[] args, ProcessContext context)
    {
        if (context is null)
        {
            throw new ArgumentNullException(nameof(context), "The console entry point has no process context to run in.");
        }

        var configured = ConfigFile.Expand(args, context.OpenInputFile);
        if (configured.Problem is not null)
        {
            return ReportUsage(configured.Problem);
        }

        var expansion = ExpansionPipeline.Standard.Run(configured.Args!, context);
        if (expansion.Problem is not null)
        {
            return ReportUsage(expansion.Problem);
        }

        var expanded = expansion.Args!;
        return Blamed(CommandLine.Parse(expanded, context.Environment), args, configured, context).Match(
            request => Print(request, context),
            ReportUsage,
            Show);
    }

    /// <summary>
    /// Points a refusal at the config file when the file is what caused it: when the command line is fine
    /// without the file's settings, a problem that appears with them is the file's.
    /// </summary>
    /// <param name="parsed">What the command line, with the file's settings, parsed to.</param>
    /// <param name="args">The arguments as typed, with <c>--config</c> still in them.</param>
    /// <param name="configured">What reading the config file gave.</param>
    /// <param name="context">The process's surroundings.</param>
    /// <returns><paramref name="parsed"/>, with the file named in its problem when the file is to blame.</returns>
    private static CommandLine Blamed(CommandLine parsed, string[] args, ConfigFile.Result configured, ProcessContext context)
    {
        if (configured.Path is null || parsed.Match(_ => true, _ => false, _ => true))
        {
            return parsed;
        }

        var withoutFile = args.Where((arg, index) => arg != CommandLine.ConfigOption && (index == 0 || args[index - 1] != CommandLine.ConfigOption)).ToArray();
        var alone = CommandLine.Parse(withoutFile, context.Environment);
        return alone.Match(_ => true, _ => false, _ => true)
            ? parsed.WithProblemSuffix($" (Check the config file: {configured.Path}.)")
            : parsed;
    }

    /// <summary>Prints a request (unless it only checks), then reports how many lines were printed when the request asks for a summary.</summary>
    /// <param name="request">What to print, and how.</param>
    /// <param name="context">Opens the file when the request names one.</param>
    /// <returns>The outcome of printing; nothing is reported for a failed run.</returns>
    private static ExitCode Print(GreetingRequest request, ProcessContext context)
    {
        if (request.Check)
        {
            return ExitCode.Success;
        }

        var outcome = PrintLines(request, context);
        if (request.DryRun && request.Target.Path is { } skipped && outcome == ExitCode.Success)
        {
            Console.Error.WriteLine($"halcyon: dry run, nothing was written to '{skipped}'.");
        }

        if (request.Summary && outcome == ExitCode.Success)
        {
            Console.Error.WriteLine($"halcyon: {RunSummary.Describe(request)}");
        }

        return outcome;
    }

    /// <summary>Prints a request to the standard output, or to the file it names.</summary>
    /// <param name="request">What to print, and how.</param>
    /// <param name="context">Opens the file when the request names one.</param>
    /// <returns>The application's outcome, or <see cref="ExitCode.Failure"/> when the file could not be written.</returns>
    private static ExitCode PrintLines(GreetingRequest request, ProcessContext context)
    {
        if (request.Destination.Path is null && request.ToStandardError)
        {
            var terminal = Halcyon.Output.Terminals.Terminal.Over(Console.Error, Console.Error);
            return RunRepeatedly(single => ApplicationHost.On(terminal, single), request, Console.Error);
        }

        if (request.Destination.Path is null)
        {
            return RunRepeatedly(ApplicationHost.Console, request, Console.Out);
        }

        try
        {
            using var file = context.OpenOutput(request.Destination.Path, request.Destination.Append);
            var terminal = Halcyon.Output.Terminals.Terminal.Over(file, Console.Error);
            return RunRepeatedly(single => ApplicationHost.On(terminal, single), request, file);
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            Console.Error.WriteLine($"halcyon: cannot write '{request.Destination.Path}': {failure.Message}");
            return ExitCode.Failure;
        }
    }

    /// <summary>
    /// Runs each host's application in order, the whole round repeated, stopping at the first that does not succeed: the
    /// header first, the footer last (only after a success), each round's own header line, and the gap's blank lines between the rounds.
    /// </summary>
    /// <param name="hostFor">Makes the host that prints one greeting; called once for each distinct list of greetings, so rounds that greet in the same order share their hosts.</param>
    /// <param name="request">Says how many rounds to make, what separates them, and any header and footer.</param>
    /// <param name="destination">Where the header, footer and blank lines go: the same place as the greetings.</param>
    /// <returns>The first non-success outcome, or <see cref="ExitCode.Success"/> when every run succeeded.</returns>
    private static ExitCode RunRepeatedly(Func<GreetingRequest, ApplicationHost> hostFor, GreetingRequest request, TextWriter destination)
    {
        var built = new Dictionary<object, ApplicationHost[]>(ReferenceEqualityComparer.Instance);
        var rounds = request.SinglesByRound()
            .Select(singles => built.TryGetValue(singles, out var hosts) ? hosts : built[singles] = singles.Select(hostFor).ToArray())
            .ToArray();

        if (request.Header is not null)
        {
            destination.WriteLine(request.Header);
        }

        for (var round = 0; round < request.Times; round++)
        {
            if (round > 0)
            {
                for (var blank = 0; blank < request.RoundGap; blank++)
                {
                    destination.WriteLine();
                }

                if (request.RoundDividers.Count > 0)
                {
                    destination.WriteLine(request.RoundDividers[round]);
                }
            }

            if (request.RoundHeaders.Count > 0)
            {
                destination.WriteLine(request.RoundHeaders[round]);
            }

            foreach (var host in rounds[round])
            {
                var code = Run(host);
                if (code != ExitCode.Success)
                {
                    return code;
                }
            }

            if (request.RoundFooters.Count > 0)
            {
                destination.WriteLine(request.RoundFooters[round]);
            }
        }

        if (request.Footer is not null)
        {
            destination.WriteLine(request.Footer);
        }

        return ExitCode.Success;
    }

    /// <summary>Prints the information the user asked for (help, the version) on the standard output, where they expect it.</summary>
    /// <param name="text">What to print.</param>
    /// <returns><see cref="ExitCode.Success"/>.</returns>
    private static ExitCode Show(string text)
    {
        Console.Out.WriteLine(text);
        return ExitCode.Success;
    }

    /// <summary>Tells the user what was wrong with the command line and how to write it.</summary>
    /// <param name="problem">What was wrong, in a sentence.</param>
    /// <returns><see cref="UsageError"/>.</returns>
    private static ExitCode ReportUsage(string problem)
    {
        Console.Error.WriteLine($"halcyon: {problem}");
        Console.Error.WriteLine(CommandLineHelp.Usage);
        return UsageError;
    }

    /// <summary>The exit code for a command line that was not understood, following the usual convention of 2.</summary>
    public static ExitCode UsageError { get; } = ExitCode.Of(2);

    /// <summary>
    /// Runs the application of a given host. The seam the parameterless <see cref="Run()"/> goes
    /// through, so the entry logic can be exercised with any host (a fake, a differently wired
    /// one) without touching the real console.
    /// </summary>
    /// <param name="host">The host whose application is run.</param>
    /// <returns>The application's outcome, which becomes the process exit code.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="host"/> is <see langword="null"/>.</exception>
    public static ExitCode Run(ApplicationHost host)
    {
        if (host is null)
        {
            throw new ArgumentNullException(nameof(host), "The console entry point has no application host to run.");
        }

        return host.Run();
    }
}
