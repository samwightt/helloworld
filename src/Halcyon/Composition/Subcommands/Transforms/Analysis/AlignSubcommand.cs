using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Alignment;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon align</c>: aligns two words or sequences letter by letter (Needleman-Wunsch), showing gaps, matches and the score.</summary>
internal sealed class AlignSubcommand : ISubcommand
{
    private const string Match = "--match";
    private const string Mismatch = "--mismatch";
    private const string Gap = "--gap";
    private const string IgnoreCase = "--ignore-case";
    private const string ScoreOnly = "--score";

    /// <inheritdoc />
    public string Name => "align";

    /// <inheritdoc />
    public string Summary => "Align two sequences letter by letter, showing gaps, matches and the score.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon align <first> <second> [{Match} <n>] [{Mismatch} <n>] [{Gap} <n>] [{IgnoreCase}] [{ScoreOnly}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Match, Mismatch, Gap], [IgnoreCase, ScoreOnly], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 2)
        {
            return SubcommandCatalog.Refuse(this, io, "Give exactly two sequences to align.");
        }

        if (!parsed.TryGetBoundedNumber(Match, -100, 100, 1, out var match, out problem)
            || !parsed.TryGetBoundedNumber(Mismatch, -100, 100, -1, out var mismatch, out problem)
            || !parsed.TryGetBoundedNumber(Gap, -100, 100, -1, out var gap, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        try
        {
            var result = SequenceAligner.Align(parsed.Positionals[0], parsed.Positionals[1], match, mismatch, gap, parsed.Has(IgnoreCase));
            if (parsed.Has(ScoreOnly))
            {
                io.Out.WriteLine(result.Score);
                return ExitCode.Success;
            }

            io.Out.WriteLine(result.Top);
            io.Out.WriteLine(result.Marks.TrimEnd());
            io.Out.WriteLine(result.Bottom);
            io.Out.WriteLine($"score {result.Score}");
            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
