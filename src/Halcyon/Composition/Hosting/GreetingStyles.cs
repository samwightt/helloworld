using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Hosting;

/// <summary>The named layouts a user may pick with <c>--style</c>, so the wording of each lives in one table.</summary>
internal static class GreetingStyles
{
    /// <summary>The styles by name, compared without regard to case.</summary>
    private static readonly Dictionary<string, GreetingLayout> Layouts = new(StringComparer.OrdinalIgnoreCase)
    {
        ["classic"] = GreetingLayout.Classic,
        ["formal"] = new GreetingLayout(", ", "."),
        ["excited"] = new GreetingLayout(", ", "!!!"),
        ["casual"] = new GreetingLayout(" ", ""),
    };

    /// <summary>The style names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names { get; } = ["classic", "formal", "excited", "casual"];

    /// <summary>Finds the layout a style name stands for.</summary>
    /// <param name="name">The style name, in any case.</param>
    /// <param name="layout">The layout, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a style.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out GreetingLayout layout)
    {
        if (name is null)
        {
            throw new ArgumentNullException(nameof(name), "There is no style name to look up.");
        }

        return Layouts.TryGetValue(name, out layout!);
    }
}
