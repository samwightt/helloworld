using Halcyon.Composition.Cli;

namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets <c>--on auto</c> mean "today's day of the week". Like <see cref="AutomaticDayPart"/> the clock is read here,
/// before parsing, and the word <c>auto</c> is swapped for the day's name, so the parser stays a pure function of
/// its arguments and tests can supply any date they like.
/// </summary>
internal static class AutomaticWeekday
{
    /// <summary>The value of <c>--on</c> that asks for today's day of the week.</summary>
    public const string Marker = "auto";

    /// <summary>Replaces an <c>--on auto</c> in the arguments with today's day name.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <param name="now">Gives the current local time; not called unless <c>--on auto</c> is present.</param>
    /// <returns>The arguments with <c>auto</c> replaced by a day name; the same arguments when there is no <c>--on auto</c>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> Expand(IReadOnlyList<string> args, Func<DateTime> now)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(now);

        var at = Enumerable.Range(0, Math.Max(args.Count - 1, 0))
            .Cast<int?>()
            .FirstOrDefault(i => args[i!.Value] == CommandLine.OnOption
                && string.Equals(args[i.Value + 1], Marker, StringComparison.OrdinalIgnoreCase));
        if (at is null)
        {
            return args;
        }

        var expanded = args.ToList();
        expanded[at.Value + 1] = now().DayOfWeek.ToString().ToLowerInvariant();
        return expanded;
    }
}
