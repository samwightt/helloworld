namespace Halcyon.Composition.Cli;

/// <summary>
/// The first stage of reading a command line: turns raw arguments into a map of option to value,
/// checking only the shape (known option, value present, not repeated, not blank) and never what a value means.
/// </summary>
/// <remarks>Separating shape from meaning keeps <see cref="CommandLine"/> focused on turning values into a request.</remarks>
/// <param name="options">Every option that may appear.</param>
/// <param name="flags">The options that take no value.</param>
/// <param name="blankAllowed">The options whose value may be blank.</param>
internal sealed class OptionScanner(IReadOnlyCollection<string> options, IReadOnlyCollection<string> flags, IReadOnlyCollection<string> blankAllowed)
{
    /// <summary>What a scan found: the values, or the first problem.</summary>
    /// <param name="Values">Option to value; a flag maps to an empty string. Empty when there is a problem.</param>
    /// <param name="Problem">A sentence saying what was wrong, or <see langword="null"/>.</param>
    internal readonly record struct ScanResult(IReadOnlyDictionary<string, string> Values, string? Problem);

    /// <summary>Reads the arguments left to right.</summary>
    /// <param name="args">The arguments to read.</param>
    /// <returns>The option values, or the first shape problem found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="args"/> is <see langword="null"/>.</exception>
    public ScanResult Scan(IReadOnlyList<string> args)
    {
        ArgumentNullException.ThrowIfNull(args);

        var values = new Dictionary<string, string>();
        for (var i = 0; i < args.Count; i++)
        {
            var option = args[i];
            if (!options.Contains(option))
            {
                return Failed($"Unknown argument '{option}'.");
            }

            if (values.ContainsKey(option))
            {
                return Failed($"{option} was given more than once.");
            }

            if (flags.Contains(option))
            {
                values[option] = "";
                continue;
            }

            if (i + 1 >= args.Count)
            {
                return Failed($"{option} needs a value.");
            }

            var value = args[++i];
            if (string.IsNullOrWhiteSpace(value) && !blankAllowed.Contains(option))
            {
                return Failed($"{option} needs a value that is not blank.");
            }

            values[option] = value;
        }

        return new ScanResult(values, null);
    }

    private static ScanResult Failed(string problem) => new(new Dictionary<string, string>(), problem);
}
