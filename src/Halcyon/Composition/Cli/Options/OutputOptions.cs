using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;

namespace Halcyon.Composition.Cli.Options;

/// <summary>Reads the options that say where greetings go: <c>--output</c>, <c>--output-mode</c> and <c>--stream</c>.</summary>
internal static class OutputOptions
{
    /// <summary>Where the greetings go.</summary>
    /// <param name="Target">The screen, or the file to write.</param>
    /// <param name="ToStandardError">Whether screen greetings go to standard error rather than standard output.</param>
    internal readonly record struct Destination(OutputTarget Target, bool ToStandardError);

    /// <summary>Reads the output options from the scanned values.</summary>
    /// <param name="values">The scanned option values.</param>
    /// <param name="destination">Where the greetings go; the screen when no option was given.</param>
    /// <param name="problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    /// <returns><see langword="true"/> when the options are valid together: <c>--output-mode</c> only with a file, and <c>--stream</c> only for the screen (or a dry run).</returns>
    /// <exception cref="ArgumentNullException"><paramref name="values"/> is <see langword="null"/>.</exception>
    public static bool TryRead(IReadOnlyDictionary<string, string> values, out Destination destination, out string? problem)
    {
        ArgumentNullException.ThrowIfNull(values);

        destination = new Destination(OutputTarget.Screen, false);
        problem = null;
        var hasFile = values.TryGetValue(CommandLine.OutputOption, out var path) && path != CommandLine.StandardOutputMarker;

        var append = false;
        if (values.TryGetValue(CommandLine.OutputModeOption, out var outputMode))
        {
            if (!GreetingOutputModes.TryFind(outputMode, out append))
            {
                problem = $"Unknown output mode '{outputMode}'. Choose one of: {string.Join(", ", GreetingOutputModes.Names)}.";
                return false;
            }

            if (!hasFile)
            {
                problem = $"{CommandLine.OutputModeOption} needs {CommandLine.OutputOption} with a file, to say which file to {outputMode}.";
                return false;
            }
        }

        var toError = false;
        if (values.TryGetValue(CommandLine.StreamOption, out var streamName))
        {
            if (!GreetingStreams.TryFind(streamName, out toError))
            {
                problem = $"Unknown stream '{streamName}'. Choose one of: {string.Join(", ", GreetingStreams.Names)}.";
                return false;
            }

            if (hasFile && !values.ContainsKey(CommandLine.DryRunOption))
            {
                problem = $"{CommandLine.StreamOption} picks a screen stream, but {CommandLine.OutputOption} sends the greetings to a file; leave one out.";
                return false;
            }
        }

        destination = new Destination(hasFile ? OutputTarget.File(path!, append) : OutputTarget.Screen, toError);
        return true;
    }
}
