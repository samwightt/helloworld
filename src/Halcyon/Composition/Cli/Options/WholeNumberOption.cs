using System.Globalization;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads an option whose value is a whole number within a range, so every counting option words its problem the same way.</summary>
internal static class WholeNumberOption
{
    /// <summary>Reads one counting option from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="option">The option's name, such as <c>--repeat</c>.</param>
    /// <param name="least">The smallest number allowed.</param>
    /// <param name="most">The largest number allowed.</param>
    /// <param name="number">The number, or <see langword="null"/> when the option was not given or is not valid.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the option was absent or holds a whole number from <paramref name="least"/> to <paramref name="most"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> or <paramref name="option"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, string option, int least, int most, out int? number, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);
        ArgumentNullException.ThrowIfNull(option);

        number = null;
        problem = null;
        if (!values.TryGetValue(option, out var text))
        {
            return true;
        }

        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) || parsed < least || parsed > most)
        {
            problem = $"{option} needs a whole number from {least} to {most}, not '{text}'.";
            return false;
        }

        number = parsed;
        return true;
    }
}
