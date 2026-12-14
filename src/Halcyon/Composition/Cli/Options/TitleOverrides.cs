namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--title-for</c>: <c>name=title</c> pairs putting a title (Dr, Prof) before particular people's names.</summary>
internal static class TitleOverrides
{
    /// <summary>Reads the pairs and checks each title can be printed.</summary>
    /// <param name="text">What the user typed, such as <c>Ada=Dr,G*=Prof</c>.</param>
    /// <param name="own">Each person (or pattern) with their title, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=title</c> and every title can be used in a line.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<KeyValuePair<string, string>> own, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        own = [];
        if (!PairList.TryRead(text, CommandLine.TitleForOption, "name=title", out var pairs, out problem))
        {
            return false;
        }

        foreach (var (name, title) in pairs)
        {
            if (!PrintableTextOptions.TryUse(title, out var reason))
            {
                problem = $"{CommandLine.TitleForOption} cannot use '{title}' for {name}: {reason}";
                return false;
            }
        }

        own = pairs.Select(pair => KeyValuePair.Create(pair.Left, pair.Right)).ToArray();
        return true;
    }
}
