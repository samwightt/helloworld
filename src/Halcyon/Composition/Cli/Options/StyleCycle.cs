using Halcyon.Composition.Cli.Choices;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--style-cycle</c>: a comma-separated list of style names whose punctuation is handed out to the people greeted in turn.</summary>
internal static class StyleCycle
{
    /// <summary>Reads the list and finds each style.</summary>
    /// <param name="text">What the user typed, such as <c>classic,shout,question</c>.</param>
    /// <param name="cycle">The layouts of the styles, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the list has no empty entry and every entry names a style.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<GreetingLayout> cycle, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        return EntryList.TryRead(text, CommandLine.StyleCycleOption, "style", (string entry, out GreetingLayout layout, out string? failure) =>
        {
            failure = null;
            if (GreetingStyles.TryFind(entry, out layout!))
            {
                return true;
            }

            failure = $"{CommandLine.StyleCycleOption} does not know the style '{entry}'. Choose from: {string.Join(", ", GreetingStyles.Names)}.";
            return false;
        }, out cycle, out problem);
    }
}
