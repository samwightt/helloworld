using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Concurrency.Flags;
using Halcyon.Domain.Patterns;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;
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
    /// <summary>The message of the breach of an entry factory that creates nothing.</summary>
    private const string NothingCreated = "The table's entry factory created nothing.";

    /// <summary>The message of the breach of an entry factory that asks for the very entry it is creating, which would otherwise recurse forever.</summary>
    private const string AskedForItself = "The table's entry factory asked for the entry it was creating.";

    /// <summary>The positions this thread is creating right now; each thread has its own, so racing threads never block one another.</summary>
    private readonly KeyedFlag<int> _creating = new();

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
        Bounds.NotNegative(size, "A lazy table's size");
        return new LazyTable<T>(size, Argument.NotNull(create));
    }

    /// <summary>Gets the entry at a position, creating it if this is the first time it is asked for.</summary>
    /// <param name="index">The zero-based position.</param>
    /// <returns>The one entry for <paramref name="index"/>, the same instance every time.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is outside the table.</exception>
    /// <exception cref="InvalidOperationException">The entry factory created nothing.</exception>
    public T Get(int index)
    {
        Bounds.Within(index, _slots.Length, "A lazy table");
        var existing = Volatile.Read(ref _slots[index]);
        if (existing is not null)
        {
            return existing;
        }

        var created = Create(index);
        return Interlocked.CompareExchange(ref _slots[index], created, null) ?? created;
    }

    /// <summary>Says where a creation failed and what else this thread was creating at the time.</summary>
    /// <param name="index">The position that failed.</param>
    /// <returns>"Position 1 of 3. Being created on this thread: 0, 1."</returns>
    private string Where(int index) =>
        $"Position {index} of {_slots.Length}. Being created on this thread: {_creating.DescribeHeldHere()}.";

    /// <summary>Runs the entry factory for a position, refusing a factory that asks for its own entry.</summary>
    /// <param name="index">The position to create; already checked to be inside the table.</param>
    /// <returns>The newly created entry.</returns>
    /// <exception cref="InvalidOperationException">The factory created nothing, or asked this table for the entry it was creating.</exception>
    private T Create(int index)
    {
        using var scope = _creating.TryHold(index);
        if (scope is null)
        {
            throw Breach.Of($"{AskedForItself} {Where(index)}").ToException();
        }

        return MakeEntry(index) ?? throw Breach.Of($"{NothingCreated.TrimEnd('.')}{TypeNames.Credit(_create)}. {Where(index)}").ToException();
    }

    private T? MakeEntry(int index)
    {
        try
        {
            return _create(index);
        }
        catch (Exception failure) when (LazyTableException.Dresses(failure))
        {
            throw new LazyTableException(index, _slots.Length, failure);
        }
    }
}
