using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Choices;

/// <summary>The ways the order of the names may change between rounds, which a user may pick with <c>--round-order</c>.</summary>
internal static class GreetingRoundOrders
{
    /// <summary>The round orders, in the order they are listed in messages.</summary>
    private static readonly NamedTable<RoundOrder> Table = new(
        ("same", RoundOrder.Same),
        ("rotate", RoundOrder.Rotate),
        ("alternate", RoundOrder.Alternate));

    /// <summary>The round-order names, in the order they are listed in messages.</summary>
    public static IReadOnlyList<string> Names => Table.Names;

    /// <summary>Finds the round order a name stands for.</summary>
    /// <param name="name">The name, in any case.</param>
    /// <param name="order">The round order, when the name is known.</param>
    /// <returns><see langword="true"/> when <paramref name="name"/> names a round order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="name"/> is <see langword="null"/>.</exception>
    public static bool TryFind(string name, out RoundOrder order) => Table.TryFind(name, out order);
}
