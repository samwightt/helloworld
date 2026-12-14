namespace Halcyon.Composition.Cli.Choices;

/// <summary>The ways a user may group several names with <c>--group</c>, each saying whether every name gets a greeting of its own.</summary>
internal static class GreetingGroupings
{
    /// <summary>The groupings, in the order they are listed in messages.</summary>
    private static readonly NamedTable<bool> Table = new(("together", false), ("each", true));

    /// <summary>The grouping names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds whether a grouping greets each name separately.</summary>
    /// <param name="name">The grouping name, in any case.</param>
    /// <param name="each">Whether every name gets its own greeting, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a grouping.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out bool each) => Table.TryFind(name, out each);
}
