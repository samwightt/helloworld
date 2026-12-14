using Halcyon.Domain.Patterns.Concurrency.Gates;
using Halcyon.Domain.Patterns.Concurrency.Holders;
using Halcyon.Domain.Patterns.Concurrency;
using Halcyon.Domain.Text;
using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Domain.Patterns.Lazy;

/// <summary>
/// A thread-safe memo that keeps at most a fixed number of entries and forgets the least recently
/// used one when it is full (a least-recently-used cache). Written once here for everything that
/// shares an immutable result by key (rendered greeting text, framed line templates), so each of
/// them gets the same guarantees without keeping its own dictionary, order list and gate: equal keys
/// get the same value while it is remembered, racing callers never create a value twice, and the memo
/// cannot grow without bound.
/// </summary>
/// <typeparam name="TKey">What values are looked up by; equal keys must be equal as dictionary keys.</typeparam>
/// <typeparam name="TValue">What is remembered.</typeparam>
internal sealed class BoundedMemo<TKey, TValue>
    where TKey : notnull
    where TValue : class
{
    /// <summary>The breach of a creation that makes nothing, so nothing is remembered for the key.</summary>
    private static readonly Breach NothingMade = Breach.Of($"The memo's creation produced nothing for a {TypeNames.Of(typeof(TKey))} key.");

    /// <summary>What is remembered, with each entry's place in the order of use.</summary>
    private readonly Dictionary<TKey, (TValue Value, LinkedListNode<TKey> Place)> _entries = [];

    /// <summary>The remembered keys, least recently used first.</summary>
    private readonly LinkedList<TKey> _order = new();

    /// <summary>The breach of a creation that asks the memo it is creating for, which would otherwise recurse forever.</summary>
    private static readonly Breach CreatedWithinCreation = Breach.Of($"A {TypeNames.Of(typeof(TValue))} was requested from the memo while the memo was creating one.");

    /// <summary>Refuses a creation started from inside a creation, and always releases afterwards.</summary>
    private readonly ReentryGuard _creating = ReentryGuard.Reporting(CreatedWithinCreation);

    /// <summary>Makes looking a key up, creating its value on a miss, and keeping it one step.</summary>
    private readonly ExclusiveGate _gate = ExclusiveGate.For(typeof(BoundedMemo<TKey, TValue>));

    /// <summary>The most entries kept.</summary>
    private readonly int _capacity;

    /// <summary>Creates an empty memo.</summary>
    /// <param name="capacity">The most entries to keep.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is not positive.</exception>
    private BoundedMemo(int capacity)
    {
        Bounds.Positive(capacity, "A bounded memo's capacity");
        _capacity = capacity;
    }

    /// <summary>Makes an empty memo.</summary>
    /// <param name="capacity">The most entries to keep; when full, the least recently used is forgotten.</param>
    /// <returns>A new, empty memo.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is not positive.</exception>
    public static BoundedMemo<TKey, TValue> Holding(int capacity) => new(capacity);

    /// <summary>Gives the remembered value for a key, or creates, remembers and gives it.</summary>
    /// <param name="key">What the value is for.</param>
    /// <param name="create">Makes the value for a key that is not remembered.</param>
    /// <returns>The remembered value for an equal key if there is one, else what <paramref name="create"/> made.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="key"/> or <paramref name="create"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException"><paramref name="create"/> made nothing.</exception>
    /// <exception cref="Exception">Whatever <paramref name="create"/> throws propagates and nothing is remembered.</exception>
    public TValue GetOrCreate(TKey key, Func<TKey, TValue?> create)
    {
        if (key is null)
        {
            throw new ArgumentNullException(nameof(key), $"The memo was asked for the value of a missing {TypeNames.Of(typeof(TKey))} key.");
        }

        if (create is null)
        {
            throw new ArgumentNullException(nameof(create), $"The memo cannot make a {TypeNames.Of(typeof(TValue))} without a function to make it with.");
        }

        return _gate.Compute((key, create), Find);
    }

    /// <summary>Finds the value for a key, or creates and remembers it; always called under the gate.</summary>
    /// <param name="request">The key and the way to create its value.</param>
    /// <returns>The value for the key.</returns>
    private TValue Find((TKey Key, Func<TKey, TValue?> Create) request)
    {
        if (_entries.TryGetValue(request.Key, out var known))
        {
            Touch(known.Place);
            return known.Value;
        }

        var made = (_creating.Compute(request, static pending => pending.Create(pending.Key)) ?? throw Breach.Of($"{NothingMade.Message.TrimEnd('.')}{TypeNames.Credit(request.Create)}.").ToException());
        Remember(request.Key, made);
        return made;
    }

    /// <summary>Marks an entry as the most recently used.</summary>
    /// <param name="place">The entry's place in the order of use.</param>
    private void Touch(LinkedListNode<TKey> place)
    {
        _order.Remove(place);
        _order.AddLast(place);
    }

    /// <summary>Forgets the least recently used entry.</summary>
    private void Forget()
    {
        _entries.Remove(_order.First!.Value);
        _order.RemoveFirst();
    }

    /// <summary>Keeps a new entry as the most recently used, first forgetting the least recently used one if the memo is full.</summary>
    /// <param name="key">What the value is for.</param>
    /// <param name="value">The value to keep.</param>
    private void Remember(TKey key, TValue value)
    {
        if (_order.Count == _capacity)
        {
            Forget();
        }

        _entries[key] = (value, _order.AddLast(key));
    }
}
