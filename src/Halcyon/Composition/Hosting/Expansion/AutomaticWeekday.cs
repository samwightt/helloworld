using Halcyon.Composition.Cli;

namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets <c>--on auto</c> mean "today's day of the week" (and <c>auto</c> inside <c>--on-for</c> and <c>--on-cycle</c> lists, see <see cref="AutoInLists"/>). Like <see cref="AutomaticDayPart"/> the clock is read here,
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

        var today = new Lazy<string>(() => now().DayOfWeek.ToString().ToLowerInvariant());
        var listed = AutoInLists.Replace(args, [CommandLine.OnForOption, CommandLine.OnCycleOption], Marker, () => today.Value);
        var at = Enumerable.Range(0, Math.Max(listed.Count - 1, 0))
            .Cast<int?>()
            .FirstOrDefault(i => listed[i!.Value] == CommandLine.OnOption
                && string.Equals(listed[i.Value + 1], Marker, StringComparison.OrdinalIgnoreCase));
        if (at is null)
        {
            return listed;
        }

        var expanded = listed.ToList();
        expanded[at.Value + 1] = today.Value;
        return expanded;
    }
}
