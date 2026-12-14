using Halcyon.Domain.Addressing;
using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets <c>--time-of-day auto</c> mean "the part of the day it is now" (and <c>auto</c> inside <c>--time-for</c> and <c>--time-cycle</c> lists, see <see cref="AutoInLists"/>). The clock is read here, before
/// parsing, and the word <c>auto</c> is swapped for the matching part's name, so the parser stays a pure
/// function of its arguments and tests can supply any time they like.
/// </summary>
internal static class AutomaticDayPart
{
    /// <summary>The value of <c>--time-of-day</c> that asks for the current part of the day.</summary>
    public const string Marker = "auto";

    /// <summary>Replaces a <c>--time-of-day auto</c> in the arguments with the part of the day it is now.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <param name="now">Gives the current local time; not called unless <c>--time-of-day auto</c> is present.</param>
    /// <returns>The arguments with <c>auto</c> replaced by a part-of-day name; the same arguments when there is no <c>--time-of-day auto</c>.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> Expand(IReadOnlyList<string> args, Func<DateTime> now)
    {
        if (args is null)
        {
            throw new ArgumentNullException(nameof(args), "There are no arguments to look for an automatic time of day in.");
        }

        if (now is null)
        {
            throw new ArgumentNullException(nameof(now), "There is no clock to tell the time of day.");
        }

        var part = new Lazy<string>(() => DayParts.At(now().Hour));
        var listed = AutoInLists.Replace(args, [CommandLine.TimeForOption, CommandLine.TimeCycleOption], Marker, () => part.Value);
        var at = Enumerable.Range(0, Math.Max(listed.Count - 1, 0))
            .Cast<int?>()
            .FirstOrDefault(i => listed[i!.Value] == CommandLine.TimeOfDayOption
                && string.Equals(listed[i.Value + 1], Marker, StringComparison.OrdinalIgnoreCase));
        if (at is null)
        {
            return listed;
        }

        var expanded = listed.ToList();
        expanded[at.Value + 1] = part.Value;
        return expanded;
    }
}
