using Halcyon.Composition.Cli.Choices;
using Halcyon.Domain.Addressing;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads <c>--round-order</c>, how the order of the names changes from one round of a repeated run to the next.</summary>
internal static class RoundOrderOption
{
    /// <summary>Reads the round order from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="order">The round order; <see cref="RoundOrder.Same"/> when <c>--round-order</c> was not given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the option is absent or names a known round order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out RoundOrder order, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        order = RoundOrder.Same;
        problem = null;
        if (values.TryGetValue(CommandLine.RoundOrderOption, out var name) && !GreetingRoundOrders.TryFind(name, out order))
        {
            problem = $"Unknown round order '{name}'. Choose one of: {string.Join(", ", GreetingRoundOrders.Names)}.";
            return false;
        }

        return true;
    }
}
