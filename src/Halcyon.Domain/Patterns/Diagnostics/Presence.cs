using System.Runtime.CompilerServices;

namespace Halcyon.Domain.Patterns.Diagnostics;

/// <summary>
/// Checks that a piece of text is actually there and, when it is not, says what the text was for and
/// whether it was missing, empty or only white space, which the framework's "The value cannot be an
/// empty string or composed entirely of whitespace" does not. Names, aspects, subjects and nouns all
/// pass through here, so a blank one reads the same way wherever it comes from, and the success path
/// is one string scan that builds nothing.
/// </summary>
internal static class Presence
{
    /// <summary>Requires text with at least one character that is not white space.</summary>
    /// <param name="value">The text to check.</param>
    /// <param name="what">What the text is for, as the start of a sentence ("A layer's name").</param>
    /// <param name="parameterName">The caller's argument expression; set by the compiler.</param>
    /// <returns><paramref name="value"/>, known to contain a visible character.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is empty or only white space; the message says which, and how long.</exception>
    public static string NotBlank(string? value, string what, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        if (value is null)
        {
            throw new ArgumentNullException(parameterName, $"{what} cannot be blank, and was null.");
        }

        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new ArgumentException($"{what} cannot be blank, but was {Describe(value)}.", parameterName);
    }

    /// <summary>Says how a blank text is blank.</summary>
    /// <param name="blank">Text known to be empty or only white space.</param>
    /// <returns>"empty", or "only white space" with its length.</returns>
    private static string Describe(string blank)
    {
        if (blank.Length == 0)
        {
            return "empty";
        }

        var plural = blank.Length == 1 ? string.Empty : "s";
        return $"only white space ({blank.Length} character{plural})";
    }
}
