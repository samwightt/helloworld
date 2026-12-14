using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Patterns.Concurrency.Flags;

/// <summary>
/// A flag per key, raised per thread: each thread may hold each key once, and different threads or
/// different keys never refuse one another. It is the shape of "am I already making this entry on
/// this very thread?", which a lazy table asked with a hand-managed set and a try/finally.
/// </summary>
/// <typeparam name="TKey">What the flags are kept for.</typeparam>
internal sealed class KeyedFlag<TKey>
    where TKey : notnull
{
    /// <summary>The keys the current thread holds; every thread has its own set.</summary>
    private readonly ThreadLocal<HashSet<TKey>> _held = new(static () => []);

    /// <summary>Gets how many keys the current thread holds.</summary>
    public int HeldHere => _held.Value!.Count;

    /// <summary>The most keys <see cref="DescribeHeldHere"/> names before it counts the rest.</summary>
    private const int MostNamed = 5;

    /// <summary>Whether keys have a natural order of their own, so 3 comes before 20 rather than after it as text.</summary>
    private static readonly bool Comparable = typeof(IComparable).IsAssignableFrom(typeof(TKey)) || typeof(IComparable<TKey>).IsAssignableFrom(typeof(TKey));

    /// <summary>Says which keys the current thread holds, so a refusal can show what it was in the middle of.</summary>
    /// <returns>The keys, sorted (naturally when the keys have an order) and comma-separated, with "and N more" past five; "none" when the thread holds none.</returns>
    public string DescribeHeldHere()
    {
        if (HeldHere == 0)
        {
            return "none";
        }

        var ordered = Comparable ? _held.Value!.OrderBy(static key => key, Comparer<TKey>.Default) : _held.Value!.OrderBy(static key => key.ToString(), StringComparer.Ordinal);
        var keys = ordered.Select(static key => key.ToString() ?? string.Empty).ToList();
        var named = string.Join(", ", keys.Take(MostNamed));
        return keys.Count > MostNamed ? $"{named} and {keys.Count - MostNamed} more" : named;
    }

    /// <summary>Tells whether the current thread holds a key.</summary>
    /// <param name="key">The key to ask about.</param>
    /// <returns><see langword="true"/> when the current thread holds the key.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
    public bool IsHeldHere(TKey key) => _held.Value!.Contains(Present(key));

    /// <summary>Holds a key for the current thread, if the thread does not already hold it.</summary>
    /// <param name="key">The key to hold.</param>
    /// <returns>A scope that releases the key when disposed, or <see langword="null"/> when this thread already holds it.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
    public FlagScope? TryHold(TKey key)
    {
        var mine = _held.Value!;
        if (!mine.Add(Present(key)))
        {
            return null;
        }

        return FlagScope.Adopting(() => mine.Remove(key));
    }

    /// <summary>Refuses a missing key, since a null cannot be told apart from another null.</summary>
    /// <param name="key">The key to check.</param>
    /// <returns>The key, unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> is <see langword="null"/>.</exception>
    private static TKey Present(TKey key) =>
        key is null ? throw Absence.Of<TKey>(nameof(key), typeof(KeyedFlag<TKey>)) : key;
}
