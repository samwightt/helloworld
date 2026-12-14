using Halcyon.Domain.Patterns.Guarding;
using Halcyon.Domain.Patterns.Diagnostics;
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
        if (items is null)
        {
            throw Absence.Of<T[]>(parameterName, typeof(NonNullElements));
        }
        Reject(NullPositions(items), parameterName);
        return (T[])items.Clone();
    }

    /// <summary>Fails with the positions of every missing element, or returns quietly when none is missing.</summary>
    /// <param name="missing">The one-based positions of the elements that are <see langword="null"/>.</param>
    /// <param name="parameterName">The name reported with the failure.</param>
    /// <exception cref="ArgumentNullException"><paramref name="missing"/> is not empty.</exception>
    private static void Reject(Offenders missing, string? parameterName)
    {
        if (missing.Count > 0)
        {
            throw new ArgumentNullException(parameterName, $"A sequence must not contain null elements. {Describe(missing)}");
        }
    }

    /// <summary>Words the positions of the missing elements, in the singular for one and the plural for several.</summary>
    /// <param name="missing">The one-based positions of the missing elements; not empty.</param>
    /// <returns>A sentence such as "Null at position: 3." or "Null at positions: 2, 4. (2 missing)".</returns>
    private static string Describe(Offenders missing)
    {
        var positions = string.Join(", ", missing.Names);
        return missing.Count == 1
            ? $"Null at position: {positions}."
            : $"Null at positions: {positions}. ({missing.Count} missing)";
    }

    /// <summary>Finds every element that is missing, so the failure can say where, not only that one is.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="items">The sequence to inspect.</param>
    /// <returns>The one-based positions of the <see langword="null"/> elements, as offenders; none when every element is present.</returns>
    private static Offenders NullPositions<T>(T[] items)
        where T : class?
    {
        var missing = new Offenders();
        for (var index = 0; index < items.Length; index++)
        {
            missing.Add(items[index] is null, (index + 1).ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        return missing;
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
        if (items is null)
        {
            throw Absence.Of<IEnumerable<T?>>(parameterName, typeof(NonNullElements));
        }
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
        if (checkedItems is null)
        {
            throw new ArgumentNullException(nameof(checkedItems), "Appending to a checked array needs the array already checked, and 'checkedItems' was null.");
        }
        var missing = new Offenders();
        missing.Add(item is null, (checkedItems.Length + 1).ToString(System.Globalization.CultureInfo.InvariantCulture));
        Reject(missing, nameof(item));
        var grown = new T[checkedItems.Length + 1];
        checkedItems.CopyTo(grown, 0);
        grown[^1] = item;
        return grown;
    }
}
