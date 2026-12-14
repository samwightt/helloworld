using Halcyon.Domain.Construction;
using Halcyon.Domain.Text;

namespace Halcyon.Domain.Patterns.Guarding;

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

    /// <summary>Makes the failure of a component that was asked to work on something that was not there, worded the same way wherever it happens.</summary>
    /// <param name="who">Who was asked, as it reads at the start of the sentence ("The line sink", "A fanout of String").</param>
    /// <param name="asked">What it was asked to do, with its "to" ("to write").</param>
    /// <param name="what">What was missing ("line").</param>
    /// <param name="parameterName">The name of the parameter that was <see langword="null"/>.</param>
    /// <param name="detail">Anything that follows the missing thing ("on each member"); empty if nothing does.</param>
    /// <returns>An <see cref="ArgumentNullException"/> that says "The line sink was asked to write a missing line."</returns>
    /// <exception cref="ArgumentException">Any of <paramref name="who"/>, <paramref name="asked"/>, <paramref name="what"/> or <paramref name="parameterName"/> is null, empty or only white space.</exception>
    public static ArgumentNullException Asked(string who, string asked, string what, string parameterName, string detail = "")
    {
        Presence.NotBlank(who, "The component that was asked");
        Presence.NotBlank(asked, "What the component was asked to do");
        Presence.NotBlank(what, "What was missing");
        Presence.NotBlank(parameterName, "The name of the missing argument");
        if (what.TrimStart().StartsWith("missing ", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"What was missing is named without the word \"missing\", since the sentence adds it, but was \"{what.Trim()}\".", nameof(what));
        }

        var rest = string.IsNullOrWhiteSpace(detail) ? string.Empty : $" {detail.Trim()}";
        return new ArgumentNullException(parameterName, $"{who.Trim()} was asked {asked.Trim()} a missing {what.Trim()}{rest}.");
    }

    /// <summary>Makes the failure of a component that was asked to work on something that was not there, naming the component by its type.</summary>
    /// <param name="caller">The component that was asked; named by its readable type name.</param>
    /// <param name="asked">What it was asked to do, with its "to" ("to write").</param>
    /// <param name="what">What was missing ("line").</param>
    /// <param name="parameterName">The name of the parameter that was <see langword="null"/>.</param>
    /// <returns>An <see cref="ArgumentNullException"/> that says "LineSinkDecorator was asked to write a missing line."</returns>
    /// <exception cref="ArgumentNullException"><paramref name="caller"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Any of the text arguments is blank, or <paramref name="what"/> starts with "missing".</exception>
    public static ArgumentNullException Asked(object caller, string asked, string what, string parameterName)
    {
        if (caller is null)
        {
            throw new ArgumentNullException(nameof(caller), "A failure about a missing argument cannot name a component that was not given, and 'caller' was null.");
        }

        return Asked(TypeNames.Of(caller), asked, what, parameterName);
    }

    /// <summary>Makes the failure of a helper that cannot do its job without something it was not given, worded the same way wherever it happens.</summary>
    /// <param name="doing">What was being done, as the start of the sentence ("Squeezing a line").</param>
    /// <param name="needs">What it needs, without the word "needs" ("the text").</param>
    /// <param name="parameterName">The name of the parameter that was <see langword="null"/>.</param>
    /// <returns>An <see cref="ArgumentNullException"/> that says "Squeezing a line needs the text, and 'text' was null."</returns>
    /// <exception cref="ArgumentException">Any argument is null, empty or only white space.</exception>
    public static ArgumentNullException Needed(string doing, string needs, string parameterName)
    {
        var what = Presence.NotBlank(doing, "What was being done").Trim().TrimEnd('.');
        var lacking = Presence.NotBlank(needs, "What was needed").Trim().TrimEnd('.');
        var name = Presence.NotBlank(parameterName, "The name of the missing argument").Trim();
        if (lacking.StartsWith("needs ", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"What was needed is written without the word \"needs\", since the sentence adds it, but was \"{lacking}\".", nameof(needs));
        }

        return new ArgumentNullException(name, $"{what} needs {lacking}, and '{name}' was null.");
    }

    /// <summary>Makes the failure of a helper that was refused something it cannot do without, worded the same way wherever it happens.</summary>
    /// <param name="cannot">What cannot be done, with its "cannot" ("A breach cannot be raised").</param>
    /// <param name="without">What it cannot be done without ("the offenders to list").</param>
    /// <param name="parameterName">The name of the parameter that was <see langword="null"/>.</param>
    /// <returns>An <see cref="ArgumentNullException"/> that says "A breach cannot be raised without the offenders to list, and 'offenders' was null."</returns>
    /// <exception cref="ArgumentException">Any argument is blank, or <paramref name="cannot"/> does not contain "cannot".</exception>
    public static ArgumentNullException Without(string cannot, string without, string parameterName)
    {
        var what = Presence.NotBlank(cannot, "What cannot be done").Trim().TrimEnd('.');
        var lacking = Presence.NotBlank(without, "What it cannot be done without").Trim().TrimEnd('.');
        var name = Presence.NotBlank(parameterName, "The name of the missing argument").Trim();
        if (!what.Contains(" cannot ", StringComparison.Ordinal))
        {
            throw new ArgumentException($"What cannot be done must say so with the word \"cannot\", but was \"{what}\".", nameof(cannot));
        }

        return new ArgumentNullException(name, $"{what} without {lacking}, and '{name}' was null.");
    }

    /// <summary>Makes the failure of a component that cannot act on something that was not given: "A gate cannot admit a missing value."</summary>
    /// <param name="subject">The component, with its article ("A gate").</param>
    /// <param name="verb">What it cannot do, as the bare verb ("admit").</param>
    /// <param name="what">What was missing, without the word "missing" ("value").</param>
    /// <param name="parameterName">The name of the parameter that was <see langword="null"/>.</param>
    /// <returns>An <see cref="ArgumentNullException"/> naming the parameter, with the sentence as its message.</returns>
    /// <exception cref="ArgumentException">Any argument is blank, the subject is not capitalized, the verb starts with "cannot", or <paramref name="what"/> starts with "missing".</exception>
    public static ArgumentNullException Cannot(string subject, string verb, string what, string parameterName)
    {
        var who = Presence.NotBlank(subject, "The component that cannot act").Trim();
        var action = Presence.NotBlank(verb, "What the component cannot do").Trim();
        var lacking = Presence.NotBlank(what, "What was missing").Trim().TrimEnd('.');
        var name = Presence.NotBlank(parameterName, "The name of the missing argument").Trim();
        if (!char.IsUpper(who[0]))
        {
            throw new ArgumentException($"The component that cannot act starts the sentence, so it is capitalized, but was \"{who}\".", nameof(subject));
        }

        if (action.StartsWith("cannot ", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"What the component cannot do is a bare verb, since the sentence adds \"cannot\", but was \"{action}\".", nameof(verb));
        }

        if (lacking.StartsWith("missing ", StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"What was missing is named without the word \"missing\", since the sentence adds it, but was \"{lacking}\".", nameof(what));
        }

        return new ArgumentNullException(name, $"{who} cannot {action} a missing {lacking}.");
    }
}
