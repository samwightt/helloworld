using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;

namespace Halcyon.Domain.Patterns.Lazy;

/// <summary>
/// The factory behind a <see cref="LazyTable{T}"/> failed while making one entry. Names the position that was
/// being filled and the size of the table, so a failure met long after the table was built says which entry
/// could not be made and not only what the factory complained of.
/// </summary>
internal sealed class LazyTableException : InvalidOperationException
{
    /// <summary>Creates the failure.</summary>
    /// <param name="position">The position of the entry that was being made.</param>
    /// <param name="size">How many entries the table holds.</param>
    /// <param name="cause">What the factory threw.</param>
    /// <exception cref="ArgumentNullException"><paramref name="cause"/> is <see langword="null"/>.</exception>
    public LazyTableException(int position, int size, Exception cause)
        : base($"The table's entry factory failed at position {position} of {size}", Argument.NotNull(cause, typeof(LazyTableException)))
    {
        Position = position;
        Size = size;
    }

    /// <summary>The position of the entry that could not be made.</summary>
    public int Position { get; }

    /// <summary>How many entries the table holds.</summary>
    public int Size { get; }

    /// <summary>Decides whether a failure from an entry factory is worth naming the position for.</summary>
    /// <param name="failure">What the factory threw.</param>
    /// <returns>
    /// <see langword="false"/> for a failure of a table's own making (a nested table already said where),
    /// a fatal failure or a cancellation; otherwise <see langword="true"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="failure"/> is <see langword="null"/>.</exception>
    public static bool Dresses(Exception failure) =>
        Argument.NotNull(failure) is not LazyTableException
        && failure is not OperationCanceledException
        && !FatalFailures.Includes(failure);
}
