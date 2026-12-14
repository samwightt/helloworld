namespace Halcyon.Domain.Addressing;

/// <summary>How the order of the people greeted changes from one round of a repeated run to the next.</summary>
public enum RoundOrder
{
    /// <summary>Every round greets in the same order.</summary>
    Same,

    /// <summary>Each round starts one person later than the one before, wrapping around: <c>A B C</c>, <c>B C A</c>, <c>C A B</c>.</summary>
    Rotate,

    /// <summary>Every second round is greeted back to front: <c>A B C</c>, <c>C B A</c>, <c>A B C</c>.</summary>
    Alternate,
}

/// <summary>Applies a <see cref="RoundOrder"/> to the people (or anything else listed) of one round.</summary>
internal static class RoundOrders
{
    /// <summary>Puts the items of one round in the order the round order gives it.</summary>
    /// <typeparam name="T">What is listed.</typeparam>
    /// <param name="order">How rounds differ.</param>
    /// <param name="items">The items of the first round, in order.</param>
    /// <param name="round">Which round, counting from 0.</param>
    /// <returns>The items in the order of that round; the same list when the order does not change it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="round"/> is negative, or <paramref name="order"/> is not a known round order.</exception>
    public static IReadOnlyList<T> Apply<T>(RoundOrder order, IReadOnlyList<T> items, int round)
    {
        Argument.NotNull(items, typeof(RoundOrders));
        if (round < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(round), round, "Rounds are counted from 0.");
        }

        return order switch
        {
            RoundOrder.Same => items,
            RoundOrder.Rotate when items.Count == 0 => items,
            RoundOrder.Rotate => items.Skip(round % items.Count).Concat(items.Take(round % items.Count)).ToArray(),
            RoundOrder.Alternate => round % 2 == 0 ? items : items.Reverse().ToArray(),
            _ => throw new ArgumentOutOfRangeException(nameof(order), order, "That is not a known round order."),
        };
    }
}
