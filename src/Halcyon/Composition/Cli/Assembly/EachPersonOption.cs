using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Cli.Assembly;

/// <summary>
/// The one gate every per-person option passes through: an option that treats people one by one is skipped when it was
/// not typed, refused (with the same sentence every time) unless <c>--group each</c> gives each person a line of their
/// own, and only then read. Keeping the gate here means the rule and its wording live once instead of in every reader.
/// </summary>
internal static class EachPersonOption
{
    /// <summary>Finds whether the people are greeted one by one from the scanned values alone, for readers that run before the grouping is known.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <returns><see langword="true"/> when <c>--group</c> names a grouping that gives each person a line.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool IsEachPerson(IReadOnlyDictionary<string, string> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        return values.TryGetValue(CommandLine.GroupOption, out var group) && GreetingGroupings.TryFind(group, out var grouping) && grouping.EachPerson;
    }

    /// <summary>Writes the sentence that says an option needs <c>--group each</c>.</summary>
    /// <param name="option">The option that was used.</param>
    /// <param name="purpose">What each person gets, as in "to put a title before each person's name".</param>
    /// <returns>The sentence.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static string NeedsEachPerson(string option, string purpose)
    {
        ArgumentNullException.ThrowIfNull(option);
        ArgumentNullException.ThrowIfNull(purpose);

        return $"{option} needs {CommandLine.GroupOption} each, {purpose}.";
    }

    /// <summary>Reads a per-person option when it was typed and the people are greeted one by one.</summary>
    /// <typeparam name="T">What the option's value becomes.</typeparam>
    /// <param name="values">The scanned option values.</param>
    /// <param name="option">The option to read.</param>
    /// <param name="purpose">What each person gets, used in the sentence that asks for <c>--group each</c>.</param>
    /// <param name="eachPerson">Whether each person is greeted on a line of their own.</param>
    /// <param name="read">Turns the typed text into a value, saying what was wrong when it cannot.</param>
    /// <param name="result">The value, or <paramref name="absent"/> when the option was not typed.</param>
    /// <param name="absent">What the value is when the option was not typed.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the option was not typed, or was typed, allowed and readable.</returns>
    /// <exception cref="ArgumentNullException">An argument is <see langword="null"/>.</exception>
    public static bool TryRead<T>(IReadOnlyDictionary<string, string> values, string option, string purpose, bool eachPerson, Reader<T> read, T absent, out T result, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(option);
        ArgumentNullException.ThrowIfNull(purpose);
        ArgumentNullException.ThrowIfNull(read);

        problem = null;
        result = absent;
        if (!values.TryGetValue(option, out var typed))
        {
            return true;
        }

        if (!eachPerson)
        {
            problem = NeedsEachPerson(option, purpose);
            return false;
        }

        return read(typed, out result, out problem);
    }

    /// <summary>Reads the typed text of an option into a value.</summary>
    /// <typeparam name="T">What the text becomes.</typeparam>
    /// <param name="text">What the user typed.</param>
    /// <param name="value">The value, when the text can be used.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the text can be used.</returns>
    public delegate bool Reader<T>(string text, out T value, out string? problem);
}
