namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets the word <c>auto</c> stand for "now" inside the list-valued options that name a day or a time
/// (<c>--on-for Ada=auto</c>, <c>--on-cycle monday,auto</c>, <c>--time-for Ada=auto,Grace=night</c>, <c>--time-cycle auto,night</c>), not only as the
/// whole value of <c>--on</c> or <c>--time-of-day</c>. It is the shared part of <see cref="AutomaticWeekday"/> and
/// <see cref="AutomaticDayPart"/>: it finds the entries (or the part after <c>name=</c>) that read exactly the marker and swaps them
/// for what the clock says, leaving everything else alone.
/// </summary>
internal static class AutoInLists
{
    /// <summary>Replaces the marker in the entries of some list-valued options.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <param name="options">The options whose value is a comma-separated list of entries or <c>name=entry</c> pairs.</param>
    /// <param name="marker">The word to replace, matched ignoring case.</param>
    /// <param name="replacement">Gives what the marker stands for; not called unless an entry holds the marker.</param>
    /// <returns>The arguments with the markers replaced; the same arguments when there is none.</returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> Replace(IReadOnlyList<string> args, IReadOnlyCollection<string> options, string marker, Func<string> replacement)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(marker);
        ArgumentNullException.ThrowIfNull(replacement);

        List<string>? expanded = null;
        for (var index = 0; index < args.Count - 1; index++)
        {
            if (!options.Contains(args[index]))
            {
                continue;
            }

            var filled = string.Join(',', args[index + 1].Split(',').Select(entry => Fill(entry, marker, replacement)));
            if (filled != args[index + 1])
            {
                expanded ??= [.. args];
                expanded[index + 1] = filled;
            }
        }

        return expanded ?? args;
    }

    /// <summary>Replaces the marker when an entry is the marker, or a pair whose value is the marker.</summary>
    private static string Fill(string entry, string marker, Func<string> replacement)
    {
        var equals = entry.IndexOf('=');
        var value = equals < 0 ? entry : entry[(equals + 1)..];
        return string.Equals(value.Trim(), marker, StringComparison.OrdinalIgnoreCase)
            ? entry[..(equals + 1)] + value[..(value.Length - value.TrimStart().Length)] + replacement()
            : entry;
    }
}
