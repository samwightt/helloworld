using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Logic;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon truth</c>: draws the truth table of propositional expressions (one per line) and says whether each is a tautology, a contradiction or contingent, or checks two for equivalence.</summary>
internal sealed class TruthSubcommand : TextInputSubcommand<bool>
{
    private const string Equivalent = "--equivalent";

    /// <inheritdoc />
    public override string Name => "truth";

    /// <inheritdoc />
    public override string Summary => "Draw truth tables for logic expressions like 'a and (b or not c)', or check two are equivalent.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon truth [<file> | -] [{Equivalent}]   (one expression per line; and or not xor -> <-> ( ), true/false; {Equivalent} compares exactly two lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Equivalent];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = parsed.Has(Equivalent);
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool equivalent, string text, SubcommandIo io)
    {
        var lines = text.Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0 && !line.StartsWith('#')).ToList();
        if (lines.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "Give a logic expression.");
        }

        try
        {
            var expressions = lines.Select(BooleanExpression.Parse).ToList();
            return equivalent ? Compare(expressions, lines, io) : Tables(expressions, lines, io);
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }
    }

    private ExitCode Compare(List<BooleanExpression> expressions, List<string> lines, SubcommandIo io)
    {
        if (expressions.Count != 2)
        {
            return SubcommandCatalog.Refuse(this, io, $"{Equivalent} needs exactly two expressions, one per line.");
        }

        if (expressions[0].FindDifference(expressions[1]) is not { } difference)
        {
            io.Out.WriteLine("equivalent");
            return ExitCode.Success;
        }

        io.Out.WriteLine($"not equivalent: they differ when {string.Join(", ", difference.Select(pair => $"{pair.Key}={(pair.Value ? 1 : 0)}"))}");
        return ExitCode.Of(1);
    }

    private static ExitCode Tables(List<BooleanExpression> expressions, List<string> lines, SubcommandIo io)
    {
        for (var index = 0; index < expressions.Count; index++)
        {
            if (index > 0)
            {
                io.Out.WriteLine();
            }

            var expression = expressions[index];
            var rows = expression.Table().ToList();
            var header = expression.Variables.Count == 0 ? "result" : $"{string.Join(' ', expression.Variables)} | result";
            io.Out.WriteLine(lines.Count > 1 ? $"{lines[index]}" : header);
            if (lines.Count > 1)
            {
                io.Out.WriteLine(header);
            }

            foreach (var (values, result) in rows)
            {
                var cells = values.Select((value, column) => (value ? "1" : "0").PadRight(expression.Variables[column].Length));
                io.Out.WriteLine(values.Length == 0 ? (result ? "1" : "0") : $"{string.Join(' ', cells)} | {(result ? 1 : 0)}");
            }

            var ones = rows.Count(row => row.Result);
            io.Out.WriteLine(ones == rows.Count ? "tautology" : ones == 0 ? "contradiction" : $"contingent ({ones} of {rows.Count} rows true)");
        }

        return ExitCode.Success;
    }
}
