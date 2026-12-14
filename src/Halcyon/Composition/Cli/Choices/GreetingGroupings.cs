using System.Globalization;

namespace Halcyon.Composition.Cli.Choices;

/// <summary>The ways a user may group several names with <c>--group</c>, each a <see cref="NameGrouping"/> strategy.</summary>
internal static class GreetingGroupings
{
    /// <summary>The groupings, in the order they are listed in messages.</summary>
    private static readonly NamedTable<NameGrouping> Table = new(
        (NameGrouping.TogetherName, new NameGrouping(NameGrouping.TogetherName, names => [names])),
        ("each", new NameGrouping("each", names => names.Select(name => (IReadOnlyList<string>)[name]).ToArray(), EachPerson: true)),
        ("initial", new NameGrouping("initial", ByInitial)));

    /// <summary>Puts names that start with the same letter on one line.</summary>
    /// <param name="names">The names, in order.</param>
    /// <returns>One line per initial, ignoring case, in the order the initials first appear; each line keeps its names in the order given.</returns>
    private static IReadOnlyList<IReadOnlyList<string>> ByInitial(IReadOnlyList<string> names) =>
        names.GroupBy(Initial, StringComparer.OrdinalIgnoreCase).Select(group => (IReadOnlyList<string>)group.ToArray()).ToArray();

    /// <summary>Takes the first visible character of a name.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The name's first text element, so an accented letter or an emoji is not cut in half.</returns>
    private static string Initial(string name) => StringInfo.GetNextTextElement(name);

    /// <summary>The grouping names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds a grouping by name.</summary>
    /// <param name="name">The grouping name, in any case.</param>
    /// <param name="grouping">The grouping, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a grouping.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out NameGrouping grouping) => Table.TryFind(name, out grouping!);
}
