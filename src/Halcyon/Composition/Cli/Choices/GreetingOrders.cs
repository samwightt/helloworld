namespace Halcyon.Composition.Cli.Choices;

/// <summary>The orders a user may put several names in with <c>--order</c>, each a function from the names as typed to the names as greeted.</summary>
internal static class GreetingOrders
{
    /// <summary>The orders, in the order they are listed in messages.</summary>
    private static readonly NamedTable<Func<IReadOnlyList<string>, IReadOnlyList<string>>> Table = new(
        ("given", names => names),
        ("ascending", names => names.OrderBy(name => name, StringComparer.OrdinalIgnoreCase).ToArray()),
        ("descending", names => names.OrderByDescending(name => name, StringComparer.OrdinalIgnoreCase).ToArray()),
        ("reversed", names => names.Reverse().ToArray()));

    /// <summary>The order names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds the function that puts names in an order.</summary>
    /// <param name="name">The order name, in any case.</param>
    /// <param name="arrange">Puts names in the order, keeping the typed order of names that compare equal, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names an order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out Func<IReadOnlyList<string>, IReadOnlyList<string>> arrange) => Table.TryFind(name, out arrange!);
}
