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

        return EntryList.TryRead(text, CommandLine.TitleCycleOption, "title", (string title, out string value, out string? failure) =>
        {
            value = title;
            if (PrintableTextOptions.TryUse(title, out var reason))
            {
                failure = null;
                return true;
            }

            failure = $"{CommandLine.TitleCycleOption} cannot use '{title}': {reason}";
            return false;
        }, out cycle, out problem);
    }
}
