namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--mark-cycle</c>: a comma-separated list of marks handed out to the people greeted in turn.</summary>
internal static class MarkCycle
{
    /// <summary>Reads the list and checks each mark can be printed.</summary>
    /// <param name="text">What the user typed, such as <c>*,+,-</c>.</param>
    /// <param name="cycle">The marks, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every mark can be used in a line.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<string> cycle, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        return EntryList.TryRead(text, CommandLine.MarkCycleOption, "mark", (string mark, out string value, out string? failure) =>
        {
            value = mark;
            if (PrintableTextOptions.TryUse(mark, out var reason))
            {
                failure = null;
                return true;
            }

            failure = $"{CommandLine.MarkCycleOption} cannot use '{mark}': {reason}";
            return false;
        }, out cycle, out problem);
    }
}
