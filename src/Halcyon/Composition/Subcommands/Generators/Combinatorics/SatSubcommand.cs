using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon sat</c>: solves a propositional formula given as clauses, one per line, finding a model, listing models or counting them.</summary>
internal sealed class SatSubcommand : TextInputSubcommand<(bool All, bool Count, int Limit)>
{
    private const string All = "--all";
    private const string Count = "--count";
    private const string Limit = "--limit";

    /// <inheritdoc />
    public override string Name => "sat";

    /// <inheritdoc />
    public override string Summary => "Solve a SAT formula: find a satisfying assignment, list them all, or count them.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon sat [<file> | -] [{All} [{Limit} <n>] | {Count}]   (one clause per line: 'a -b c' means a or not b or c)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Limit];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [All, Count];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool All, bool Count, int Limit) options, out string? problem)
    {
        options = default;
        if (parsed.Has(All) && parsed.Has(Count))
        {
            problem = $"{All} and {Count} cannot be combined.";
            return false;
        }

        if (!parsed.TryGetBoundedNumber(Limit, 1, 10_000, 20, out var limit, out problem))
        {
            return false;
        }

        options = (parsed.Has(All), parsed.Has(Count), limit);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool All, bool Count, int Limit) options, string text, SubcommandIo io)
    {
        CnfFormula formula;
        try
        {
            formula = CnfFormula.Parse(text);
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }

        if (options.Count)
        {
            var count = formula.CountModels();
            io.Out.WriteLine($"{count} {(count.IsOne ? "model" : "models")}");
            return count.IsZero ? ExitCode.Of(1) : ExitCode.Success;
        }

        var models = options.All ? formula.Enumerate(options.Limit) : formula.Solve() is { } model ? [model] : [];
        if (models.Count == 0)
        {
            io.Out.WriteLine("UNSAT");
            return ExitCode.Of(1);
        }

        io.Out.WriteLine("SAT");
        foreach (var found in models)
        {
            io.Out.WriteLine(formula.Format(found));
        }

        return ExitCode.Success;
    }
}
