using Halcyon.Domain.Construction;
using Halcyon.Domain.Text;

namespace Halcyon.Domain.Patterns.Diagnostics;

/// <summary>
/// Words the failure for a required collaborator that was not given. Every layer of the program keeps
/// its own <c>Argument</c> guard (no layer reaches into another's internals), and each used to word
/// this failure itself, so the same mistake read three different ways depending on the assembly it
/// happened in; the guards now share this one wording and differ only in what they are guarding.
/// </summary>
internal static class Absence
{
    /// <summary>Makes the failure of a required argument that was not given, saying what kind of object it should have been.</summary>
    /// <typeparam name="T">The type of the missing argument.</typeparam>
    /// <param name="parameterName">The name of the parameter.</param>
    /// <returns>An <see cref="ArgumentNullException"/> for <paramref name="parameterName"/> that says "A Recipient is required."</returns>
    public static ArgumentNullException Of<T>(string? parameterName) =>
        new(parameterName, $"{Needs.WithArticle(TypeNames.Of(typeof(T))).Capitalized()} is required.");

    /// <summary>Makes the failure of a required argument that was not given, saying which object needed it.</summary>
    /// <typeparam name="T">The type of the missing argument.</typeparam>
    /// <param name="parameterName">The name of the parameter.</param>
    /// <param name="owner">The type that was being built or called when the argument was found missing.</param>
    /// <returns>An <see cref="ArgumentNullException"/> that says "A Terminal needs a TextWriter, and 'writer' was null."; when the argument has no name (it was not a simple expression), it stops at "A Terminal needs a TextWriter."</returns>
    /// <exception cref="ArgumentNullException"><paramref name="owner"/> is <see langword="null"/>.</exception>
    public static ArgumentNullException Of<T>(string? parameterName, Type owner)
    {
        if (owner is null)
        {
            throw new ArgumentNullException(nameof(owner), "A missing argument cannot be blamed on an owner that was not given, and 'owner' was null.");
        }

        var subject = Needs.WithArticle(TypeNames.Of(owner)).Capitalized();
        var needed = Needs.WithArticle(TypeNames.Of(typeof(T)));
        var which = string.IsNullOrWhiteSpace(parameterName) ? string.Empty : $", and '{parameterName}' was null";
        return new ArgumentNullException(parameterName, $"{subject} needs {needed}{which}.");
    }
}
