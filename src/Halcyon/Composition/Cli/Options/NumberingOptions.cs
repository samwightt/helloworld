using Halcyon.Composition.Cli;
using System.Globalization;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the options that number the lines: <c>--number</c>, <c>--number-from</c>, <c>--number-step</c>, <c>--number-width</c>, <c>--number-restart</c> and <c>--number-down</c>.</summary>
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

    /// <summary>Reads how many digits the numbers are padded to.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="numbering">How lines are numbered, as read by <see cref="TryRead"/>.</param>
    /// <param name="width">The digits each number is padded to with zeros; 1 (no padding) when <c>--number-width</c> was not given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the width is valid: a whole number from 1 to <see cref="GreetingRequest.MostNumberWidth"/>, given only when lines are numbered.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryReadWidth(IReadOnlyDictionary<string, string> values, LineNumbering numbering, out int width, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        width = 1;
        problem = null;
        if (!values.TryGetValue(CommandLine.NumberWidthOption, out var widthText))
        {
            return true;
        }

        if (numbering == LineNumbering.None)
        {
            problem = $"{CommandLine.NumberWidthOption} needs {CommandLine.NumberOption}, to say how the lines are numbered.";
            return false;
        }

        if (!int.TryParse(widthText, NumberStyles.None, CultureInfo.InvariantCulture, out width)
            || width is < 1 or > GreetingRequest.MostNumberWidth)
        {
            problem = $"{CommandLine.NumberWidthOption} needs a whole number from 1 to {GreetingRequest.MostNumberWidth}, not '{widthText}'.";
            return false;
        }

        return true;
    }

    /// <summary>Reads after how many lines the numbering starts over.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="numbering">How lines are numbered, as read by <see cref="TryRead"/>.</param>
    /// <param name="every">How many lines are numbered before the count starts again; 0 (never) when <c>--number-restart</c> was not given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the count is valid: a whole number from 1 to <see cref="GreetingRequest.MostNumberRestart"/>, given only when lines are numbered.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryReadRestart(IReadOnlyDictionary<string, string> values, LineNumbering numbering, out int every, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        every = 0;
        problem = null;
        if (!values.TryGetValue(CommandLine.NumberRestartOption, out var everyText))
        {
            return true;
        }

        if (numbering == LineNumbering.None)
        {
            problem = $"{CommandLine.NumberRestartOption} needs {CommandLine.NumberOption}, to say how the lines are numbered.";
            return false;
        }

        if (!int.TryParse(everyText, NumberStyles.None, CultureInfo.InvariantCulture, out every)
            || every is < 1 or > GreetingRequest.MostNumberRestart)
        {
            problem = $"{CommandLine.NumberRestartOption} needs a whole number from 1 to {GreetingRequest.MostNumberRestart}, not '{everyText}'.";
            return false;
        }

        return true;
    }

    /// <summary>Reads whether the lines are numbered from the last to the first.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="numbering">How lines are numbered, as read by <see cref="TryRead"/>.</param>
    /// <param name="down">Whether <c>--number-down</c> was given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the flag is valid: given only when lines are numbered.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryReadDown(IReadOnlyDictionary<string, string> values, LineNumbering numbering, out bool down, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        down = values.ContainsKey(CommandLine.NumberDownOption);
        problem = null;
        if (down && numbering == LineNumbering.None)
        {
            problem = $"{CommandLine.NumberDownOption} needs {CommandLine.NumberOption}, to say how the lines are numbered.";
            return false;
        }

        return true;
    }
}
