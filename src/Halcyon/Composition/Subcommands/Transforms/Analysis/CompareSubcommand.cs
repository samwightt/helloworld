using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Similarity;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon compare</c>: measures how alike two texts are by edit distance, shared words, cosine similarity and their longest common run.</summary>
internal sealed class CompareSubcommand : ISubcommand
{
    /// <inheritdoc />
    public string Name => "compare";

    /// <inheritdoc />
    public string Summary => "Measure how alike two texts are (edit similarity, word overlap, cosine, longest common run).";

    /// <inheritdoc />
    public string Usage => "Usage: halcyon compare <file-a> <file-b>   (one of them may be - for standard input)";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 2)
        {
            return SubcommandCatalog.Refuse(this, io, "Give exactly two files to compare.");
        }

        if (parsed.Positionals.All(source => source == SubcommandInput.Standard))
        {
            return SubcommandCatalog.Refuse(this, io, "Only one of the two texts can come from standard input.");
        }

        if (!SubcommandInput.TryRead(Name, io, parsed.Positionals[0], out var first) || !SubcommandInput.TryRead(Name, io, parsed.Positionals[1], out var second))
        {
            return ExitCode.Failure;
        }

        var result = TextComparison.Compare(first, second);
        io.Out.WriteLine($"edit similarity {(result.EditSimilarity is { } edit ? Percent(edit) : "n/a (texts too long)")}");
        io.Out.WriteLine($"word overlap {Percent(result.WordOverlap)} ({result.SharedWords} shared words)");
        io.Out.WriteLine($"cosine similarity {Percent(result.Cosine)}");
        io.Out.WriteLine(result.CommonRun.Length == 0 ? "longest common run none" : $"longest common run {result.CommonRun.Length} characters: \"{result.CommonRun.ReplaceLineEndings(" ")}\"");
        return ExitCode.Success;
    }

    private static string Percent(double value) => (value * 100).ToString("0.0", CultureInfo.InvariantCulture) + "%";
}
