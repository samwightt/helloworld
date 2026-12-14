using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Choices;

/// <summary>The ways a user may group several names with <c>--group</c>, each a domain <see cref="NameGrouping"/>.</summary>
internal static class GreetingGroupings
{
    /// <summary>The groupings, in the order they are listed in messages.</summary>
    private static readonly NamedTable<NameGrouping> Table = new(
        (NameGrouping.TogetherName, NameGrouping.Together),
        ("each", NameGrouping.Each),
        ("initial", NameGrouping.ByInitial),
        ("surname", NameGrouping.BySurname));

    /// <summary>The grouping names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds a grouping by name.</summary>
    /// <param name="name">The grouping name, in any case.</param>
    /// <param name="grouping">The grouping, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a grouping.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out NameGrouping grouping) => Table.TryFind(name, out grouping!);
}
