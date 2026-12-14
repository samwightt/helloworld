using Halcyon.Composition.Cli;
using Halcyon.Composition.Cli.Choices;
namespace Halcyon.Composition.Hosting.Expansion;

/// <summary>
/// Lets <c>--name -</c> mean "read the names from standard input", the usual Unix meaning of a lone
/// dash, so <c>printf 'Ada\nGrace\n' | halcyon --name -</c> greets both. The names are read here, before
/// parsing, and handed to the parser as an ordinary comma list, so the parser stays a pure function of
/// its arguments and needs no idea that input exists.
/// </summary>
internal static class StandardInputNames
{
    /// <summary>The value of <c>--name</c> that asks for the names to be read from input.</summary>
    public const string Marker = "-";

    /// <summary>Replaces a <c>--name -</c> in the arguments with the names read from the input.</summary>
    /// <param name="args">The command-line arguments.</param>
    /// <param name="input">Where the names are read from, one per line; not touched unless <c>--name -</c> is present.</param>
    /// <returns>
    /// The arguments with the dash replaced by the input's non-blank lines joined with commas (blank when there are none, which
    /// the parser then refuses); the same arguments when there is no <c>--name -</c>.
    /// </returns>
    /// <exception cref="ArgumentNullException">Any argument is <see langword="null"/>.</exception>
    public static IReadOnlyList<string> Expand(IReadOnlyList<string> args, TextReader input)
    {
        if (args is null)
        {
            throw new ArgumentNullException(nameof(args), "There are no arguments to look for a name marker in.");
        }

        if (input is null)
        {
            throw new ArgumentNullException(nameof(input), "There is no input to read names from.");
        }

        var at = Enumerable.Range(0, Math.Max(args.Count - 1, 0))
            .Cast<int?>()
            .FirstOrDefault(i => args[i!.Value] == CommandLine.NameOption && args[i.Value + 1] == Marker);
        if (at is null)
        {
            return args;
        }

        var names = new List<string>();
        while (input.ReadLine() is { } line)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                names.Add(line.Trim());
            }
        }

        var expanded = args.ToList();
        expanded[at.Value + 1] = string.Join(NameList.Separator, names);
        return expanded;
    }
}
