namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--mark-for</c>: <c>name=mark</c> pairs putting a mark (such as <c>*</c> or <c>&gt;&gt;</c>) before particular people's lines.</summary>
internal static class MarkOverrides
{
    /// <summary>Reads the pairs and checks each mark can be printed.</summary>
    /// <param name="text">What the user typed, such as <c>Ada=*,G*=&gt;&gt;</c>.</param>
    /// <param name="own">Each person (or pattern) with their mark, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=mark</c> and every mark can be used in a line.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<KeyValuePair<string, string>> own, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        own = [];
        if (!PairList.TryRead(text, CommandLine.MarkForOption, "name=mark", out var pairs, out problem))
        {
            return false;
        }

        foreach (var (name, mark) in pairs)
        {
            if (!PrintableTextOptions.TryUse(mark, out var reason))
            {
                problem = $"{CommandLine.MarkForOption} cannot use '{mark}' for {name}: {reason}";
                return false;
            }
        }

        own = pairs.Select(pair => KeyValuePair.Create(pair.Left, pair.Right)).ToArray();
        return true;
    }
}
