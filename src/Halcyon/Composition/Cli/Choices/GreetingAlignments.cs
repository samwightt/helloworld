using Halcyon.Output.Formatting;

namespace Halcyon.Composition.Cli.Choices;

/// <summary>The alignments a user may pick with <c>--align</c>.</summary>
internal static class GreetingAlignments
{
    /// <summary>The alignments, in the order they are listed in messages.</summary>
    private static readonly NamedTable<GreetingAlignment> Table = new(
        ("left", GreetingAlignment.Left),
        ("center", GreetingAlignment.Center),
        ("right", GreetingAlignment.Right));

    /// <summary>The alignment names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds an alignment by name.</summary>
    /// <param name="name">The alignment's name, in any case.</param>
    /// <param name="alignment">The alignment, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names an alignment.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out GreetingAlignment alignment) => Table.TryFind(name, out alignment);
}
