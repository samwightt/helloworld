namespace Halcyon.Output.Formatting;

/// <summary>
/// A list of things handed out one at a time in turn, starting again at the first after the last. The counter
/// is advanced atomically, so greetings formatted on several threads still take consecutive turns. Every
/// "in turn" decorator (<see cref="CyclingGreetingFormatter"/>, <see cref="MarkedGreetingFormatter"/>,
/// <see cref="TaggedGreetingFormatter"/>) shares this one implementation of the wrap-around arithmetic instead of
/// each keeping its own counter.
/// </summary>
/// <typeparam name="T">What is handed out.</typeparam>
internal sealed class Rotation<T>
{
    /// <summary>The items, in the order they are handed out.</summary>
    private readonly IReadOnlyList<T> items;

    /// <summary>How many turns have been taken so far.</summary>
    private int taken;

    /// <summary>Creates the rotation.</summary>
    /// <param name="items">The items to hand out in turn; may be empty, in which case <see cref="IsEmpty"/> is <see langword="true"/> and no turn can be taken.</param>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> is <see langword="null"/>.</exception>
    public Rotation(IReadOnlyList<T> items)
    {
        this.items = items ?? throw new ArgumentNullException(nameof(items), "A rotation needs a list to hand out.");
    }

    /// <summary>Whether there is nothing to hand out.</summary>
    public bool IsEmpty => items.Count == 0;

    /// <summary>Takes the next turn.</summary>
    /// <returns>The item whose turn it is; the first again after the last.</returns>
    /// <exception cref="InvalidOperationException">The rotation is empty.</exception>
    public T Next()
    {
        if (items.Count == 0)
        {
            throw new InvalidOperationException("An empty rotation has nothing to hand out.");
        }

        var turn = (uint)(Interlocked.Increment(ref taken) - 1);
        return items[(int)(turn % (uint)items.Count)];
    }
}
