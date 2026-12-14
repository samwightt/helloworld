using Halcyon.Composition.Cli;
using System.Globalization;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets <c>--timestamp time</c> put the current time in front of every line (<c>[14:05] Hello, World!</c>).
/// Like <see cref="AutomaticDayPart"/> it needs the clock, so it is resolved before parsing: the option is
/// replaced by the <c>--prefix</c> it stands for, and the parser stays a pure function of its arguments.
/// </summary>
internal static class TimestampOption
{
    /// <summary>What expanding the arguments gave.</summary>
    /// <param name="Args">The arguments with <c>--timestamp</c> turned into a prefix; <see langword="null"/> when there is a problem.</param>
    /// <param name="Problem">A sentence saying what was wrong with the option, or <see langword="null"/>.</param>
    public sealed record Result(IReadOnlyList<string>? Args, string? Problem);

    /// <summary>Turns a <c>--timestamp</c> in the arguments into the <c>--prefix</c> it means.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <param name="now">Gives the current local time; not called unless <c>--timestamp</c> is present.</param>
    /// <returns>
    /// The arguments with <c>--timestamp NAME</c> replaced by <c>--prefix "[time] "</c>; the same arguments when there is none;
    /// or the problem: a missing or unknown name, the option given twice, or <c>--prefix</c> given as well.
    /// </returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static Result Expand(IReadOnlyList<string> args, Func<DateTime> now)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(now);

        var at = args.ToList().IndexOf(Option);
        if (at < 0)
        {
            return new Result(args, null);
        }

        if (args.Skip(at + 1).Contains(Option))
        {
            return new Result(null, $"{Option} was given more than once.");
        }

        if (at + 1 >= args.Count)
        {
            return new Result(null, $"{Option} needs a value.");
        }

        var name = args[at + 1];
        if (!GreetingTimestamps.TryFind(name, out var format))
        {
            return new Result(null, $"Unknown timestamp '{name}'. Choose one of: {string.Join(", ", GreetingTimestamps.Names)}.");
        }

        if (args.Contains(CommandLine.PrefixOption))
        {
            return new Result(null, $"{Option} sets the prefix, so {CommandLine.PrefixOption} cannot be given as well.");
        }

        var expanded = args.Take(at).Concat([CommandLine.PrefixOption, $"[{now().ToString(format, CultureInfo.InvariantCulture)}] "]).Concat(args.Skip(at + 2)).ToArray();
        return new Result(expanded, null);
    }

    /// <summary>The option that stamps the time on every line.</summary>
    public const string Option = CommandLine.TimestampOption;
}
