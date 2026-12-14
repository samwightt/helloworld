using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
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
    public static ExitCode Run(string[] args) => Run(args, Environment.GetEnvironmentVariable);

    /// <summary>
    /// Runs the console application as the command line and the given environment ask. Options left
    /// off the command line take their default from <c>HALCYON_*</c> variables (see <see cref="CommandLine"/>).
    /// </summary>
    /// <param name="args">The process's command-line arguments.</param>
    /// <param name="environment">Looks up an environment variable by name, giving <see langword="null"/> when it is not set.</param>
    /// <returns>The application's outcome, or <see cref="UsageError"/> when the arguments or the environment were not understood.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ExitCode Run(string[] args, Func<string, string?> environment) => Run(args, environment, Console.In);

    /// <summary>
    /// Runs the console application as the command line, the given environment and the given input ask.
    /// <c>--name -</c> reads the names to greet from the input, one per line.
    /// </summary>
    /// <param name="args">The process's command-line arguments.</param>
    /// <param name="environment">Looks up an environment variable by name, giving <see langword="null"/> when it is not set.</param>
    /// <param name="input">Where names are read from when <c>--name -</c> is given; not read otherwise.</param>
    /// <returns>The application's outcome, or <see cref="UsageError"/> when the arguments, the environment or the input were not understood.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ExitCode Run(string[] args, Func<string, string?> environment, TextReader input) =>
        Run(args, environment, input, () => DateTime.Now);

    /// <summary>
    /// Runs the console application as the command line, the given environment, input and clock ask.
    /// <c>--time-of-day auto</c> asks the clock which part of the day it is.
    /// </summary>
    /// <param name="args">The process's command-line arguments.</param>
    /// <param name="environment">Looks up an environment variable by name, giving <see langword="null"/> when it is not set.</param>
    /// <param name="input">Where names are read from when <c>--name -</c> is given; not read otherwise.</param>
    /// <param name="now">Gives the current local time; not called unless <c>--time-of-day auto</c> is given.</param>
    /// <returns>The application's outcome, or <see cref="UsageError"/> when the arguments, the environment or the input were not understood.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static ExitCode Run(string[] args, Func<string, string?> environment, TextReader input, Func<DateTime> now)
    {
        var expanded = AutomaticDayPart.Expand(StandardInputNames.Expand(args, input), now);
        return CommandLine.Parse(expanded, environment).Match(
            request => RunRepeatedly(request.Singles().Select(ApplicationHost.Console).ToArray(), request.Times),
            ReportUsage,
            Show);
    }

    /// <summary>Runs each host's application in order, the whole round repeated, stopping at the first that does not succeed.</summary>
    /// <param name="hosts">The hosts whose applications are run, one per greeting.</param>
    /// <param name="times">How many rounds to make.</param>
    /// <returns>The first non-success outcome, or <see cref="ExitCode.Success"/> when every run succeeded.</returns>
    private static ExitCode RunRepeatedly(IReadOnlyList<ApplicationHost> hosts, int times)
    {
        for (var round = 0; round < times; round++)
        {
            foreach (var host in hosts)
            {
                var code = Run(host);
                if (code != ExitCode.Success)
                {
                    return code;
                }
            }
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
