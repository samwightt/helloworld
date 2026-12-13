using Halcyon.Domain.Patterns;
namespace Halcyon.Domain.Patterns.Lazy;

/// <summary>
/// A fixed-size table whose entries are created the first time they are asked for, and only once
/// (a lazily filled Flyweight store). A pool that builds every entry up front pays for all of them
/// at startup though a run uses a few; this builds each on demand and guarantees every caller, even
/// racing ones, ends up holding the same instance, so identity can still be relied on.
/// </summary>
/// <typeparam name="T">The type of entry.</typeparam>
internal sealed class LazyTable<T>
    where T : class
{
    /// <summary>The breach of an entry factory that creates nothing.</summary>
    private static readonly Breach NothingCreated = Breach.Of("The table's entry factory created nothing.");

    /// <summary>The entries; a slot stays empty until its entry is first asked for.</summary>
    private readonly T?[] _slots;

    /// <summary>Creates the entry for a position.</summary>
    private readonly Func<int, T?> _create;

    /// <summary>Creates an empty table.</summary>
    /// <param name="size">How many entries the table holds.</param>
    /// <param name="create">Creates the entry for a position.</param>
    private LazyTable(int size, Func<int, T?> create)
    {
        _slots = new T?[size];
        _create = create;
    }

    /// <summary>Makes a table whose entries are created on first use.</summary>
    /// <param name="size">How many entries the table holds.</param>
    /// <param name="create">Creates the entry for a position, called at most once per position that is asked for (more than once only if callers race, and then only one result is kept).</param>
    /// <returns>A table of <paramref name="size"/> entries, none created yet.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="create"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="size"/> is negative.</exception>
    public static LazyTable<T> Of(int size, Func<int, T?> create)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(size);
        return new LazyTable<T>(size, Argument.NotNull(create));
    }

    /// <summary>Gets the entry at a position, creating it if this is the first time it is asked for.</summary>
    /// <param name="index">The zero-based position.</param>
    /// <returns>The one entry for <paramref name="index"/>, the same instance every time.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside the table.</exception>
    /// <exception cref="InvalidOperationException">The entry factory created nothing.</exception>
    public T Get(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _slots.Length);
        var existing = Volatile.Read(ref _slots[index]);
        if (existing is not null)
        {
            return existing;
        }

        var created = NothingCreated.Unless(_create(index));
        return Interlocked.CompareExchange(ref _slots[index], created, null) ?? created;
    }
}
