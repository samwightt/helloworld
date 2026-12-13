namespace Halcyon.Domain.Patterns.Sequencing;

/// <summary>
/// The rule for sequences handed to composites: the sequence must be present, no element may be
/// missing, and the composite keeps its own copy so later changes to the caller's array cannot
/// reach it. Written once here instead of in every composite that takes a list of collaborators.
/// </summary>
internal static class NonNullElements
{
    /// <summary>Checks a sequence and copies it.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="items">The sequence to check and copy.</param>
    /// <param name="parameterName">The name reported if the check fails; defaults to the argument's expression.</param>
    /// <returns>A new array holding the elements of <paramref name="items"/>, none of them <see langword="null"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or one of its elements is <see langword="null"/>.</exception>
    public static T[] Copy<T>(T[] items, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(items))] string? parameterName = null)
        where T : class?
    {
        ArgumentNullException.ThrowIfNull(items, parameterName);
        if (Array.Exists(items, item => item is null))
        {
            throw new ArgumentNullException(parameterName, "A sequence must not contain null elements.");
        }

        return (T[])items.Clone();
    }

    /// <summary>
    /// Checks any sequence, not just an array, and copies it: the same rule as the array overload,
    /// for callers (such as the composition root) that hold lists or queries, so there is one
    /// definition of "no missing elements" instead of a second one beside it.
    /// </summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="items">The sequence to check and copy.</param>
    /// <param name="parameterName">The name reported if the check fails; defaults to the argument's expression.</param>
    /// <returns>A new array holding the elements of <paramref name="items"/>, none of them <see langword="null"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or one of its elements is <see langword="null"/>.</exception>
    public static T[] CopyOf<T>(IEnumerable<T?> items, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(items))] string? parameterName = null)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(items, parameterName);
        return Copy(items.ToArray(), parameterName)!;
    }

    /// <summary>
    /// Adds one element to the end of a sequence that has already passed <see cref="Copy{T}"/>,
    /// checking only what is new, so growing a checked sequence one element at a time does not
    /// re-scan and re-copy everything already known to be fine.
    /// </summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="checkedItems">A sequence already known to be present and free of null elements.</param>
    /// <param name="item">The element to add.</param>
    /// <returns>A new array of <paramref name="checkedItems"/> followed by <paramref name="item"/>; <paramref name="checkedItems"/> is unchanged.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="checkedItems"/> or <paramref name="item"/> is <see langword="null"/>.</exception>
    public static T[] Append<T>(T[] checkedItems, T item)
        where T : class?
    {
        ArgumentNullException.ThrowIfNull(checkedItems);
        ArgumentNullException.ThrowIfNull(item);
        var grown = new T[checkedItems.Length + 1];
        checkedItems.CopyTo(grown, 0);
        grown[^1] = item;
        return grown;
    }
}
