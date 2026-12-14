using Halcyon.Composition.Cli.Choices;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the value of <c>--style-for</c>: <c>name=style</c> pairs punctuating particular people's lines in a style of their own.</summary>
internal static class StyleOverrides
{
    /// <summary>Reads the pairs and finds each style.</summary>
    /// <param name="text">What the user typed, such as <c>Ada=shout,G*=question</c>.</param>
    /// <param name="own">Each person (or pattern) with their layout, in the order typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when every pair is <c>name=style</c> and every style is known.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public static bool TryRead(string text, out IReadOnlyList<KeyValuePair<string, GreetingLayout>> own, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(text);

        own = [];
        if (!PairList.TryRead(text, CommandLine.StyleForOption, "name=style", out var pairs, out problem))
        {
            return false;
        }

        var read = new List<KeyValuePair<string, GreetingLayout>>();
        foreach (var (name, style) in pairs)
        {
            if (!GreetingStyles.TryFind(style, out var layout))
            {
                problem = $"{CommandLine.StyleForOption} does not know the style '{style}' for {name}. Choose from: {string.Join(", ", GreetingStyles.Names)}.";
                return false;
            }

            read.Add(KeyValuePair.Create(name, layout));
        }

        own = read;
        return true;
    }
}
