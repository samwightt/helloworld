using System.Runtime.CompilerServices;

using Halcyon.Domain.Patterns.Diagnostics;
using Halcyon.Domain.Patterns.Guarding;

namespace Halcyon.Output;

/// <summary>
/// Argument guards for the output layer. A guard validates and returns its argument, so a
/// constructor can check and assign in one step (<c>_field = Argument.NotNull(value)</c>) and the
/// exception always names the parameter, instead of every class repeating a check line plus an
/// assignment line. Internal to the output layer, like the guards the domain, application and
/// composition layers each keep for themselves: no layer reaches into another's internals.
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
        value ?? throw Absence.Of<T>(parameterName);

    /// <summary>Returns the argument, or throws saying which type needed it and what kind of object it should have been.</summary>
    /// <typeparam name="T">The type of the argument.</typeparam>
    /// <param name="value">The argument to check.</param>
    /// <param name="owner">The type that was being built or called.</param>
    /// <param name="parameterName">Filled in by the compiler with the argument's expression.</param>
    /// <returns><paramref name="value"/>, known not to be <see langword="null"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>; the message names <paramref name="owner"/>.</exception>
    public static T NotNull<T>(T? value, Type owner, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
        where T : class =>
        value ?? throw Absence.Of<T>(parameterName, owner);
}
