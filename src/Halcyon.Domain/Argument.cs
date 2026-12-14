using System.Runtime.CompilerServices;

namespace Halcyon.Domain;

/// <summary>
/// Argument guards for the domain. A guard validates and returns its argument, so a constructor
/// can check and assign in one step (<c>_field = Argument.NotNull(value)</c>) and the exception
/// always names the parameter, instead of every class repeating a check line plus an assignment
/// line. Internal to the domain, as the application and composition layers keep their own guards
/// for the same reason: no layer reaches into another's internals.
/// </summary>
internal static class Argument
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
}
