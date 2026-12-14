using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Lines;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon diff</c>: compares two texts line by line (one may be standard input) and prints what was removed (<c>-</c>) and added (<c>+</c>).
/// It exits with 0 when the texts are the same and 1 when they differ.
/// </summary>
internal sealed class DiffSubcommand : ISubcommand
{
    private const string Changes = "--changes-only";

    /// <inheritdoc />
    public string Name => "diff";

    /// <inheritdoc />
    public string Summary => "Compare two texts line by line (exit 1 when they differ).";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon diff <file|-> <file|-> [{Changes}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [], [Changes], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 2)
        {
            return SubcommandCatalog.Refuse(this, io, "Give exactly two files (or - for standard input).");
        }

        if (parsed.Positionals.All(source => source == SubcommandInput.Standard))
        {
            return SubcommandCatalog.Refuse(this, io, "Only one of the two texts can come from standard input.");
        }

        var texts = new List<List<string>>();
        foreach (var source in parsed.Positionals)
        {
            if (!SubcommandInput.TryRead(Name, io, source, out var text))
            {
                return ExitCode.Of(2);
            }

            texts.Add(LineSplitter.Split(text));
        }

        IReadOnlyList<DiffLine> diff;
        try
        {
            diff = LineDiff.Compute(texts[0], texts[1]);
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }

        var different = diff.Any(line => line.Kind != DiffKind.Same);
        foreach (var line in diff.Where(line => !parsed.Has(Changes) || line.Kind != DiffKind.Same))
        {
            io.Out.WriteLine((line.Kind switch { DiffKind.Removed => "- ", DiffKind.Added => "+ ", _ => "  " }) + line.Text);
        }

        return different ? ExitCode.Failure : ExitCode.Success;
    }
}
