using Halcyon.Composition.Cli;
namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets <c>--config file</c> supply options from a file of <c>name=value</c> lines (blank lines and lines
/// starting with <c>#</c> are skipped), such as <c>style = formal</c>. The file is read here, before parsing,
/// and its settings become ordinary arguments, so the parser stays a pure function of its arguments and
/// every rule it has (unknown value, blank value, and the rest) applies to a file exactly as it does to the
/// command line. An option given on the command line is never overridden by the file.
/// </summary>
internal static class ConfigFile
{
    /// <summary>What reading the configuration came to.</summary>
    /// <param name="Args">The arguments with <c>--config</c> removed and the file's settings added; <see langword="null"/> when there is a problem.</param>
    /// <param name="Problem">A sentence saying what was wrong with the option or the file; <see langword="null"/> when there was none.</param>
    /// <param name="Path">The file that was read; <see langword="null"/> when <c>--config</c> was not given.</param>
    public sealed record Result(IReadOnlyList<string>? Args, string? Problem, string? Path);

    /// <summary>Replaces <c>--config file</c> in the arguments with the settings in the file.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <param name="open">Opens a file for reading by its path; not called unless <c>--config</c> is present.</param>
    /// <returns>
    /// The arguments with the file's settings added for every option not already given; the same arguments when there is no
    /// <c>--config</c>; or a problem for a missing file name, a repeated <c>--config</c>, a file that cannot be read, or a
    /// line that is not <c>name=value</c> or names an option a file cannot set.
    /// </returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static Result Expand(IReadOnlyList<string> args, Func<string, TextReader> open)
    {
        if (args is null)
        {
            throw new ArgumentNullException(nameof(args), "There are no arguments to look for a config file in.");
        }

        if (open is null)
        {
            throw new ArgumentNullException(nameof(open), "There is no way to open a config file.");
        }

        var at = args.Select((arg, index) => (arg, index)).Where(pair => pair.arg == CommandLine.ConfigOption).Select(pair => pair.index).ToArray();
        if (at.Length == 0)
        {
            return new Result(args, null, null);
        }

        if (at.Length > 1)
        {
            return Failed($"{CommandLine.ConfigOption} was given more than once.");
        }

        if (at[0] + 1 >= args.Count || string.IsNullOrWhiteSpace(args[at[0] + 1]))
        {
            return Failed($"{CommandLine.ConfigOption} needs a file.");
        }

        var path = args[at[0] + 1];
        var remaining = args.Where((_, index) => index != at[0] && index != at[0] + 1).ToList();
        try
        {
            using var reader = open(path);
            var settings = Read(reader, path);
            if (settings.Problem is not null)
            {
                return Failed(settings.Problem);
            }

            foreach (var (option, value) in settings.Pairs!.Where(pair => !remaining.Contains(pair.Option)))
            {
                remaining.Add(option);
                remaining.Add(value);
            }

            return new Result(remaining, null, path);
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return Failed($"cannot read the config file '{path}': {failure.Message}");
        }
    }

    /// <summary>Reads the settings of a config file.</summary>
    /// <param name="reader">The file's text.</param>
    /// <param name="path">The file's name, for messages.</param>
    /// <returns>The settings as option and value, in file order; or a problem naming the line at fault.</returns>
    private static (IReadOnlyList<(string Option, string Value)>? Pairs, string? Problem) Read(TextReader reader, string path)
    {
        var pairs = new List<(string Option, string Value)>();
        var number = 0;
        while (reader.ReadLine() is { } line)
        {
            number++;
            var text = line.Trim();
            if (text.Length == 0 || text[0] == '#')
            {
                continue;
            }

            var equals = text.IndexOf('=');
            if (equals <= 0)
            {
                return (null, $"{path} line {number}: expected name=value, not '{text}'.");
            }

            var option = "--" + text[..equals].Trim().ToLowerInvariant();
            if (!CommandLine.ConfigurableOptions.Contains(option))
            {
                return (null, $"{path} line {number}: '{text[..equals].Trim()}' is not a setting a config file can give.");
            }

            if (pairs.Any(pair => pair.Option == option))
            {
                return (null, $"{path} line {number}: {option[2..]} is set more than once.");
            }

            pairs.Add((option, text[(equals + 1)..].Trim()));
        }

        return (pairs, null);
    }

    /// <summary>Builds the result for something that went wrong.</summary>
    /// <param name="problem">What was wrong, in a sentence.</param>
    /// <returns>A result with only the problem.</returns>
    private static Result Failed(string problem) => new(null, problem, null);
}
