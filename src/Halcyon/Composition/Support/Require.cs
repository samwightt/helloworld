using System.Runtime.CompilerServices;

namespace Halcyon.Composition.Support;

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
        value ?? throw Missing<T>(parameterName);

    /// <summary>Makes the failure of a required argument that was not given, saying what kind of object it should have been.</summary>
    /// <typeparam name="T">The type of the missing argument.</typeparam>
    /// <param name="parameterName">The name of the parameter.</param>
    /// <returns>An <see cref="ArgumentNullException"/> for <paramref name="parameterName"/> that says "A Recipient is required."</returns>
    private static ArgumentNullException Missing<T>(string? parameterName) =>
        new(parameterName, $"A {Halcyon.Domain.Text.TypeNames.Of(typeof(T))} is required.");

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
}
