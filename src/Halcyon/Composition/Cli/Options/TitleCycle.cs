using Halcyon.Domain;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--title-cycle</c>: a comma-separated list of titles (Dr, Prof) handed out to the people greeted in turn.</summary>
internal static class TitleCycle
{
    /// <summary>Reads the list and checks each title can be printed.</summary>
    /// <param name="text">What the user typed, such as <c>Dr,Prof</c>.</param>
    /// <param name="cycle">The titles, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every title can be used in a line.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<string> cycle, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        cycle = [];
        problem = null;
        if (!NameList.TrySplit(text, out var titles))
        {
            problem = $"{CommandLine.TitleCycleOption} has an empty title in its list.";
            return false;
        }

        foreach (var title in titles)
        {
            if (!PrintableTextOptions.TryUse(title, out var reason))
            {
                problem = $"{CommandLine.TitleCycleOption} cannot use '{title}': {reason}";
                return false;
            }
        }

        cycle = titles;
        return true;
    }
}
