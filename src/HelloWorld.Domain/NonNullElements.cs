namespace HelloWorld.Domain;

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
}
