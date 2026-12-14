namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--tag-cycle</c>: a comma-separated list of tags handed out to the people greeted in turn.</summary>
internal static class TagCycle
{
    /// <summary>Reads the list and checks each tag can be printed.</summary>
    /// <param name="text">What the user typed, such as <c>(a),(b)</c>.</param>
    /// <param name="cycle">The tags, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every tag can be used in a line.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<string> cycle, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        return EntryList.TryRead(text, CommandLine.TagCycleOption, "tag", (string tag, out string value, out string? failure) =>
        {
            value = tag;
            if (PrintableTextOptions.TryUse(tag, out var reason))
            {
                failure = null;
                return true;
            }

            failure = $"{CommandLine.TagCycleOption} cannot use '{tag}': {reason}";
            return false;
        }, out cycle, out problem);
    }
}
