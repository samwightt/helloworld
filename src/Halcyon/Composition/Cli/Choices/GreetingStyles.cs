using Halcyon.Composition.Cli;
using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Choices;

/// <summary>The named layouts a user may pick with <c>--style</c>, so the wording of each lives in one table.</summary>
internal static class GreetingStyles
{
    /// <summary>The styles, in the order they are listed in messages.</summary>
    private static readonly NamedTable<GreetingLayout> Table = new(
        ("classic", GreetingLayout.Classic),
        ("formal", new GreetingLayout(", ", ".")),
        ("excited", new GreetingLayout(", ", "!!!")),
        ("casual", new GreetingLayout(" ", "")),
        ("question", new GreetingLayout(", ", "?")),
        ("dramatic", new GreetingLayout(", ", "...")),
        ("dash", new GreetingLayout(" - ", "")),
        ("colon", new GreetingLayout(": ", "")),
        ("shout", new GreetingLayout(", ", "!!")),
        ("surprised", new GreetingLayout(", ", "?!")),
        ("cheerful", new GreetingLayout(", ", "! :)")),
        ("wavy", new GreetingLayout(", ", "~")),
        ("sparkle", new GreetingLayout(", ", "! *")),
        ("hearty", new GreetingLayout(", ", "! <3")),
        ("grin", new GreetingLayout(", ", "! :D")),
        ("wink", new GreetingLayout(", ", "! ;)")),
        ("kiss", new GreetingLayout(", ", "! xo")));

    /// <summary>The style names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds the layout a style name stands for.</summary>
    /// <param name="name">The style name, in any case.</param>
    /// <param name="layout">The layout, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a style.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out GreetingLayout layout) => Table.TryFind(name, out layout);
}
