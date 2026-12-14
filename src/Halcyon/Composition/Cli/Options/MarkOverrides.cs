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
    public static bool TryRead(string text, out IReadOnlyList<KeyValuePair<string, string>> own, out string? problem) =>
        TryRead(text, CommandLine.MarkForOption, "mark", out own, out problem);

    /// <summary>Reads <c>name=text</c> pairs for any option that puts a short piece of text beside particular people's lines, such as <c>--tag-for</c>.</summary>
    /// <param name="text">What the user typed.</param>
    /// <param name="option">The option the text belongs to, named in problems.</param>
    /// <param name="noun">What the right-hand side is called, as in <c>name=mark</c>.</param>
    /// <param name="own">Each person (or pattern) with their text, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=</c>text and every text can be used in a line.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead(string text, string option, string noun, out IReadOnlyList<KeyValuePair<string, string>> own, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(option);
        ArgumentNullException.ThrowIfNull(noun);

        own = [];
        if (!PairList.TryRead(text, option, "name=" + noun, out var pairs, out problem))
        {
            return false;
        }

        foreach (var (name, mark) in pairs)
        {
            if (!PrintableTextOptions.TryUse(mark, out var reason))
            {
                problem = $"{option} cannot use '{mark}' for {name}: {reason}";
                return false;
            }
        }

        own = pairs.Select(pair => KeyValuePair.Create(pair.Left, pair.Right)).ToArray();
        return true;
    }
}
