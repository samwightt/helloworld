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

        io.Out.WriteLine(expressions[0].DescribeComparison(expressions[1]));
        return expressions[0].FindDifference(expressions[1]) is null ? ExitCode.Success : ExitCode.Of(1);
    }

    private static ExitCode Tables(List<BooleanExpression> expressions, List<string> lines, SubcommandIo io)
    {
        for (var index = 0; index < expressions.Count; index++)
        {
            if (index > 0)
            {
                io.Out.WriteLine();
            }

            if (lines.Count > 1)
            {
                io.Out.WriteLine(lines[index]);
            }

            foreach (var line in expressions[index].RenderTable())
            {
                io.Out.WriteLine(line);
            }
        }

        return ExitCode.Success;
    }
}
