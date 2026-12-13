using System.Runtime.CompilerServices;

namespace HelloWorld.Composition;

/// <summary>
/// Argument guards for the composition root. Each guard validates and returns its argument, so a
/// constructor can validate and assign in one step (<c>_field = Require.NotNull(value)</c>) and the
/// exception always names the parameter, without every class repeating the two-line pattern.
/// </summary>
internal static class Require
{
    /// <summary>Returns the value, or throws if it is <see langword="null"/>.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="parameterName">Filled in by the compiler with the argument's expression; names the parameter in the exception.</param>
    /// <returns><paramref name="value"/>, guaranteed not to be <see langword="null"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static T NotNull<T>(T? value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : class =>
        value ?? throw new ArgumentNullException(parameterName);

    /// <summary>Returns the text, or throws if it is <see langword="null"/>, empty or only white space.</summary>
    /// <param name="value">The text to check.</param>
    /// <param name="parameterName">Filled in by the compiler with the argument's expression; names the parameter in the exception.</param>
    /// <returns><paramref name="value"/>, guaranteed to contain a non-white-space character.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or only white space.</exception>
    public static string NotBlank(string? value, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        return value;
    }

    /// <summary>Copies a sequence to an array, throwing if the sequence or any element is <see langword="null"/>.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="items">The sequence to copy.</param>
    /// <param name="parameterName">Filled in by the compiler with the argument's expression; names the parameter in the exception.</param>
    /// <returns>A new array holding the elements of <paramref name="items"/>, none of them <see langword="null"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or one of its elements is <see langword="null"/>.</exception>
    public static T[] NoNulls<T>(IEnumerable<T?> items, [CallerArgumentExpression(nameof(items))] string? parameterName = null)
        where T : class
    {
        var copy = NotNull(items, parameterName).ToArray();
        if (Array.Exists(copy, item => item is null))
        {
            throw new ArgumentNullException(parameterName, "A sequence must not contain null elements.");
        }

        return copy!;
    }
}
