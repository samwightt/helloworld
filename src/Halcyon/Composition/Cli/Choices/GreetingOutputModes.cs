namespace Halcyon.Composition.Cli.Choices;

/// <summary>The ways a user may write to the file named by <c>--output</c>, with <c>--output-mode</c>.</summary>
internal static class GreetingOutputModes
{
    /// <summary>The modes, and whether each adds to the file instead of replacing it, in the order they are listed in messages.</summary>
    private static readonly NamedTable<bool> Table = new(("replace", false), ("append", true));

    /// <summary>The mode names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds whether a mode appends.</summary>
    /// <param name="name">The mode's name, in any case.</param>
    /// <param name="append">Whether the mode adds to the file, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a mode.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out bool append) => Table.TryFind(name, out append);
}
