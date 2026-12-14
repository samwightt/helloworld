using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Text;

namespace Halcyon.Domain.Patterns.Sequencing;

/// <summary>
/// An immutable, ordered sequence of elements that is known to hold no nulls, and that owns the
/// one loop over them. <see cref="Fanout{T}"/> (apply an action to every member) and
/// <see cref="Chain{TLink}"/> (thread a value through every link) each used to keep their own
/// checked array and iterate it themselves; both now hold one of these, so the copy, the check, the
/// append and the in-order walk are written, and tested, once.
/// </summary>
/// <typeparam name="T">The type of element.</typeparam>
internal sealed class CheckedSequence<T>
    where T : class
{
    /// <summary>The elements, in order; never null, never shared with a caller.</summary>
    private readonly T[] _items;

    /// <summary>Creates a sequence over elements that have already been checked and are owned by no one else.</summary>
    /// <param name="checkedItems">The checked elements, owned by the sequence from now on.</param>
    /// <exception cref="ArgumentException">There are more than <see cref="MostItems"/> elements.</exception>
    private CheckedSequence(T[] checkedItems)
    {
        if (checkedItems.Length > MostItems)
        {
            throw new ArgumentException(
                $"A sequence of {TypeNames.Of(typeof(T))} may hold at most {MostItems} items, but {checkedItems.Length} were given.",
                nameof(checkedItems));
        }

        _items = checkedItems;
    }

    /// <summary>The most items a sequence may hold; a fan-out that wide is a design problem, not a use case.</summary>
    public const int MostItems = 64;

    /// <summary>Makes a sequence from an array, copying it.</summary>
    /// <param name="items">The elements, in order; may be empty.</param>
    /// <returns>A sequence over a copy of <paramref name="items"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or one of its elements is <see langword="null"/>.</exception>
    public static CheckedSequence<T> Of(params T[] items) => new(NonNullElements.Copy(items));

    /// <summary>Makes a sequence from any enumerable, copying it.</summary>
    /// <param name="items">The elements, in order; may be empty.</param>
    /// <returns>A sequence over a copy of <paramref name="items"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or one of its elements is <see langword="null"/>.</exception>
    public static CheckedSequence<T> Of(IEnumerable<T> items) => new(NonNullElements.CopyOf(items));

    /// <summary>The elements, in order.</summary>
    public IReadOnlyList<T> Items => _items;

    /// <summary>Copies the sequence with one more element at the end.</summary>
    /// <param name="item">The element to add.</param>
    /// <returns>A new sequence; this instance is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="item"/> is <see langword="null"/>.</exception>
    public CheckedSequence<T> Then(T item) => new(NonNullElements.Append(_items, item));

    /// <summary>
    /// Runs an action on every element in order, handing each call a value to work with. The
    /// in-order walk for actions that return nothing, beside <see cref="Fold{TResult}"/> for those
    /// that thread a value, so no class that holds a sequence has to write its own loop.
    /// </summary>
    /// <typeparam name="TState">The type of the value handed to each call.</typeparam>
    /// <param name="state">The value handed to <paramref name="action"/> with each element.</param>
    /// <param name="action">The work to run on each element, given the element and <paramref name="state"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">
    /// Every element is visited even when one fails. A single failure is rethrown as it was, keeping its
    /// type and stack; a fatal failure (see <see cref="FatalFailures"/>) is never collected: it propagates at once and the rest are not visited; several are gathered into one <see cref="AggregateException"/> that says how many
    /// of the elements failed, in the order they were visited.
    /// </exception>
    public void Each<TState>(TState state, Action<T, TState> action)
    {
        if (action is null)
        {
            throw new ArgumentNullException(nameof(action), $"A sequence of {TypeNames.Of(typeof(T))} was asked to run a missing action on each element.");
        }

        List<(int Position, Exception Failure)>? failures = null;
        for (var position = 0; position < _items.Length; position++)
        {
            try
            {
                action(_items[position], state);
            }
            catch (Exception failure) when (!FatalFailures.Includes(failure))
            {
                (failures ??= []).Add((position, failure));
            }
        }

        if (failures is not null)
        {
            Escalate(failures);
        }
    }

    /// <summary>Rethrows what went wrong while visiting: the lone failure itself, or all of them together.</summary>
    /// <param name="failures">The failures collected, at least one, in visiting order, each with its element's position.</param>
    /// <exception cref="Exception">The only failure, rethrown with its original stack trace.</exception>
    /// <exception cref="BroadcastFailure">There were several failures.</exception>
    private void Escalate(List<(int Position, Exception Failure)> failures)
    {
        if (failures.Count == 1)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(failures[0].Failure).Throw();
        }

        throw BroadcastFailure.Of(
            _items.Length,
            failures.Select(failed => (failed.Position + 1, TypeNames.Of(_items[failed.Position]), failed.Failure)).ToList());
    }

    /// <summary>Threads a value through every element in order.</summary>
    /// <typeparam name="TResult">The type of value being threaded.</typeparam>
    /// <param name="seed">The value the first element receives.</param>
    /// <param name="step">Applies one element to the value so far and returns the new value.</param>
    /// <returns>The value after the last element, or <paramref name="seed"/> for an empty sequence.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="step"/> is <see langword="null"/>.</exception>
    /// <exception cref="Exception">Whatever <paramref name="step"/> throws propagates; later elements are not reached.</exception>
    public TResult Fold<TResult>(TResult seed, Func<TResult, T, TResult> step)
    {
        if (step is null)
        {
            throw new ArgumentNullException(nameof(step), $"A sequence of {TypeNames.Of(typeof(T))} was asked to fold with a missing step.");
        }

        var value = seed;
        foreach (var item in _items)
        {
            value = step(value, item);
        }

        return value;
    }
}
