using Halcyon.Domain.Text;

namespace Halcyon.Domain.Patterns.Diagnostics;

/// <summary>
/// Implemented by a collaborator that can say in a phrase what it does, so a failure listing the
/// collaborators that were consulted can show "When names its greeting: 0" instead of an
/// implementation's class name, which says nothing about its configuration.
/// </summary>
internal interface IExplained
{
    /// <summary>Says what this collaborator does, in a short phrase.</summary>
    /// <returns>The phrase, for use in a failure message.</returns>
    string Explain();
}

/// <summary>Describes collaborators in failure messages, in their own words when they have them.</summary>
internal static class Explanations
{
    /// <summary>Says what a collaborator is: its own phrase if it is <see cref="IExplained"/>, otherwise its readable type name.</summary>
    /// <param name="subject">The collaborator to describe.</param>
    /// <returns>The phrase, never empty.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="subject"/> is <see langword="null"/>.</exception>
    public static string Of(object subject)
    {
        ArgumentNullException.ThrowIfNull(subject);
        return subject is IExplained explained ? explained.Explain() : TypeNames.Of(subject);
    }
}
