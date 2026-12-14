using Halcyon.Composition.Cli;
namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets <c>--name @people.txt</c> (and <c>--exclude @blocked.txt</c> and <c>--only @allowed.txt</c>) mean "read the names from that file, one per line", so a long guest list
/// need not be typed on the command line. Like <see cref="StandardInputNames"/> and <see cref="ConfigFile"/>,
/// the file is read before parsing and handed to the parser as an ordinary comma list, so the parser stays a
/// pure function of its arguments.
/// </summary>
internal static class NameFile
{
    /// <summary>What goes in front of a file name in the value of <c>--name</c>.</summary>
    public const char Marker = '@';

    /// <summary>What expanding the arguments gave.</summary>
    /// <param name="Args">The arguments with the file's names in place of <c>@file</c>; <see langword="null"/> when there is a problem.</param>
    /// <param name="Problem">A sentence saying why the file could not be read, or <see langword="null"/>.</param>
    public sealed record Result(IReadOnlyList<string>? Args, string? Problem);

    /// <summary>Replaces a <c>--name @file</c> in the arguments with the names in the file.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <param name="open">Opens a file for reading; not called unless <c>--name @file</c> is present.</param>
    /// <returns>
    /// The arguments with the value replaced by the file's non-blank lines, trimmed and joined with commas (blank when there are
    /// none, which the parser then refuses); the same arguments when there is no <c>--name @file</c>; or the problem when the file cannot be read.
    /// </returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static Result Expand(IReadOnlyList<string> args, Func<string, TextReader> open)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(open);

        var current = args;
        foreach (var option in new[] { CommandLine.NameOption, CommandLine.ExcludeOption, CommandLine.OnlyOption })
        {
            var result = ExpandOption(current, option, open);
            if (result.Problem is not null)
            {
                return result;
            }

            current = result.Args!;
        }

        return new Result(current, null);
    }

    /// <summary>Replaces one option's <c>@file</c> value with the names in the file.</summary>
    /// <param name="args">The arguments to rewrite.</param>
    /// <param name="option">The option whose value may be <c>@file</c>.</param>
    /// <param name="open">Opens a file for reading.</param>
    /// <returns>
    /// The rewritten arguments; for <c>--exclude</c> an empty file removes the option altogether (nobody is excluded), where for
    /// <c>--name</c> it leaves a blank value for the parser to refuse. Or the problem when the file cannot be read.
    /// </returns>
    private static Result ExpandOption(IReadOnlyList<string> args, string option, Func<string, TextReader> open)
    {
        var at = Enumerable.Range(0, Math.Max(args.Count - 1, 0))
            .Cast<int?>()
            .FirstOrDefault(i => args[i!.Value] == option && args[i.Value + 1].Length > 1 && args[i.Value + 1][0] == Marker);
        if (at is null)
        {
            return new Result(args, null);
        }

        var path = args[at.Value + 1][1..];
        try
        {
            using var reader = open(path);
            var names = new List<string>();
            while (reader.ReadLine() is { } line)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    names.Add(line.Trim());
                }
            }

            var expanded = args.ToList();
            if (names.Count == 0 && option == CommandLine.ExcludeOption)
            {
                expanded.RemoveRange(at.Value, 2);
            }
            else
            {
                expanded[at.Value + 1] = string.Join(NameList.Separator, names);
            }

            return new Result(expanded, null);
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            return new Result(null, $"cannot read the names file '{path}': {failure.Message}");
        }
    }
}
