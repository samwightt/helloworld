using System.Numerics;
using System.Runtime.CompilerServices;

namespace Halcyon.Domain.Patterns.Diagnostics;

/// <summary>
/// Checks that a number is in range and, when it is not, says what the number was for and what it
/// was, instead of the framework's "must be a non-negative value" which names neither. Every limit,
/// capacity, sequence number and index in the program is guarded here, so a bad one reads the same way
/// wherever it comes from, and the success path costs one comparison and builds nothing.
/// </summary>
internal static class Bounds
{
    /// <summary>Requires a value above zero.</summary>
    /// <typeparam name="T">The kind of number.</typeparam>
    /// <param name="value">The number to check.</param>
    /// <param name="what">What the number is for, as the start of a sentence ("A memo's capacity").</param>
    /// <param name="parameterName">The caller's argument expression; set by the compiler.</param>
    /// <returns><paramref name="value"/>, known to be positive.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is zero or negative.</exception>
    public static T Positive<T>(T value, string what, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : INumberBase<T>, IComparisonOperators<T, T, bool>
    {
        if (value <= T.Zero)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, $"{what} must be positive, but was {value}.");
        }

        return value;
    }

    /// <summary>Requires a span of time longer than none.</summary>
    /// <param name="value">The span to check.</param>
    /// <param name="what">What the span is for, as the start of a sentence ("A gate's patience").</param>
    /// <param name="parameterName">The caller's argument expression; set by the compiler.</param>
    /// <returns><paramref name="value"/>, known to be longer than <see cref="TimeSpan.Zero"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is zero or negative.</exception>
    public static TimeSpan Positive(TimeSpan value, string what, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, $"{what} must be longer than no time, but was {value}.");
        }

        return value;
    }

    /// <summary>Requires a value of zero or more.</summary>
    /// <typeparam name="T">The kind of number.</typeparam>
    /// <param name="value">The number to check.</param>
    /// <param name="what">What the number is for, as the start of a sentence ("A table's size").</param>
    /// <param name="parameterName">The caller's argument expression; set by the compiler.</param>
    /// <returns><paramref name="value"/>, known not to be negative.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is negative.</exception>
    public static T NotNegative<T>(T value, string what, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : INumberBase<T>, IComparisonOperators<T, T, bool>
    {
        if (value < T.Zero)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, $"{what} must not be negative, but was {value}.");
        }

        return value;
    }

    /// <summary>Requires a value no smaller than a minimum.</summary>
    /// <typeparam name="T">The kind of number.</typeparam>
    /// <param name="value">The number to check.</param>
    /// <param name="minimum">The smallest value allowed.</param>
    /// <param name="what">What the number is for, as the start of a sentence ("A request's sequence number").</param>
    /// <param name="parameterName">The caller's argument expression; set by the compiler.</param>
    /// <returns><paramref name="value"/>, known to be at least <paramref name="minimum"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="value"/> is below <paramref name="minimum"/>.</exception>
    public static T AtLeast<T>(T value, T minimum, string what, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : INumberBase<T>, IComparisonOperators<T, T, bool>
    {
        if (value < minimum)
        {
            throw new ArgumentOutOfRangeException(parameterName, value, $"{what} must be at least {minimum}, but was {value}.");
        }

        return value;
    }

    /// <summary>Requires a position inside a collection.</summary>
    /// <param name="index">The zero-based position to check.</param>
    /// <param name="count">How many entries the collection holds.</param>
    /// <param name="what">What the collection is, as the start of a sentence ("A lazy table").</param>
    /// <param name="parameterName">The caller's argument expression; set by the compiler.</param>
    /// <returns><paramref name="index"/>, known to be inside the collection.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is negative or not below <paramref name="count"/>.</exception>
    public static int Within(int index, int count, string what, [CallerArgumentExpression(nameof(index))] string? parameterName = null)
    {
        if (index < 0 || index >= count)
        {
            var range = count == 0 ? "it is empty" : $"positions run from 0 to {count - 1}";
            throw new ArgumentOutOfRangeException(parameterName, index, $"{what} has no position {index}: {range}.");
        }

        return index;
    }
}
