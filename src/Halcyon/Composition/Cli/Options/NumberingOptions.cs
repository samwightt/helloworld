using Halcyon.Composition.Cli;
using System.Globalization;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the options that number the lines: <c>--number</c>, <c>--number-from</c> and <c>--number-step</c>.</summary>
internal static class NumberingOptions
{
    /// <summary>Reads the numbering options from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="numbering">How lines are numbered; <see cref="LineNumbering.None"/> when <c>--number</c> was not given.</param>
    /// <param name="from">The number of the first line; 1 when <c>--number-from</c> was not given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the options are valid: a known numbering, and a start from 1 to <see cref="GreetingRequest.MostNumberFrom"/> only when lines are numbered.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out LineNumbering numbering, out int from, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        numbering = LineNumbering.None;
        from = 1;
        problem = null;
        if (values.TryGetValue(CommandLine.NumberOption, out var numberName) && !GreetingNumberings.TryFind(numberName, out numbering))
        {
            problem = $"Unknown numbering '{numberName}'. Choose one of: {string.Join(", ", GreetingNumberings.Names)}.";
            return false;
        }

        if (values.TryGetValue(CommandLine.NumberFromOption, out var fromText))
        {
            if (numbering == LineNumbering.None)
            {
                problem = $"{CommandLine.NumberFromOption} needs {CommandLine.NumberOption}, to say how the lines are numbered.";
                return false;
            }

            if (!int.TryParse(fromText, NumberStyles.None, CultureInfo.InvariantCulture, out from)
                || from is < 1 or > GreetingRequest.MostNumberFrom)
            {
                problem = $"{CommandLine.NumberFromOption} needs a whole number from 1 to {GreetingRequest.MostNumberFrom}, not '{fromText}'.";
                return false;
            }
        }

        return true;
    }

    /// <summary>Reads how far apart the numbers of neighbouring lines are.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="numbering">How lines are numbered, as read by <see cref="TryRead"/>.</param>
    /// <param name="step">The gap between one line's number and the next; 1 when <c>--number-step</c> was not given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the step is valid: a whole number from 1 to <see cref="GreetingRequest.MostNumberStep"/>, given only when lines are numbered.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryReadStep(IReadOnlyDictionary<string, string> values, LineNumbering numbering, out int step, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        step = 1;
        problem = null;
        if (!values.TryGetValue(CommandLine.NumberStepOption, out var stepText))
        {
            return true;
        }

        if (numbering == LineNumbering.None)
        {
            problem = $"{CommandLine.NumberStepOption} needs {CommandLine.NumberOption}, to say how the lines are numbered.";
            return false;
        }

        if (!int.TryParse(stepText, NumberStyles.None, CultureInfo.InvariantCulture, out step)
            || step is < 1 or > GreetingRequest.MostNumberStep)
        {
            problem = $"{CommandLine.NumberStepOption} needs a whole number from 1 to {GreetingRequest.MostNumberStep}, not '{stepText}'.";
            return false;
        }

        return true;
    }
}
