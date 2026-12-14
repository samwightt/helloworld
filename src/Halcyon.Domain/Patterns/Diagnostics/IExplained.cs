using Halcyon.Domain.Patterns.Guarding;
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
    /// <returns>The phrase, never empty; a collaborator whose explanation is blank or throws is named by its type instead.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="subject"/> is <see langword="null"/>.</exception>
    public static string Of(object subject)
    {
        if (subject is null)
        {
            throw Absence.Needed("Explaining a subject", "the subject", nameof(subject));
        }
        if (subject is not IExplained explained)
        {
            return TypeNames.Of(subject);
        }

        var phrase = Ask(explained);
        return string.IsNullOrWhiteSpace(phrase) ? TypeNames.Of(subject) : phrase.Trim();
    }

    /// <summary>
    /// Asks a collaborator to explain itself. Explanations are read while a failure message is being
    /// built, so one that itself fails must not replace the failure being reported.
    /// </summary>
    /// <param name="explained">The collaborator to ask.</param>
    /// <returns>Its explanation, or <see langword="null"/> when it threw.</returns>
    private static string? Ask(IExplained explained)
    {
        try
        {
            return explained.Explain();
        }
        catch (Exception failure) when (!FatalFailures.Includes(failure))
        {
            return null;
        }
    }
}
