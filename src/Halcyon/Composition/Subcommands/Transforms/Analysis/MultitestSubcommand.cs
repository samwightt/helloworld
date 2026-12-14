using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Signals;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon multitest</c>: corrects a batch of p-values for multiple comparisons.</summary>
internal sealed class MultitestSubcommand : TextInputSubcommand<(CorrectionMethod Method, double Alpha)>
{
    private const string Method = "--method";
    private const string Alpha = "--alpha";

    private static readonly NamedChoices<CorrectionMethod> Methods = new(
        "method",
        ("holm", CorrectionMethod.Holm),
        ("bonferroni", CorrectionMethod.Bonferroni),
        ("bh", CorrectionMethod.BenjaminiHochberg));

    /// <inheritdoc />
    public override string Name => "multitest";

    /// <inheritdoc />
    public override string Summary => "Adjust a batch of p-values for multiple comparisons (Holm, Bonferroni, Benjamini-Hochberg).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon multitest [<file> | -] [{Method} {Methods.Usage}] [{Alpha} <0-1>]   (p-values separated by spaces, commas or lines)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Method, Alpha];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (CorrectionMethod Method, double Alpha) options, out string? problem)
    {
        options = default;
        if (!Methods.TryResolve(parsed, Method, CorrectionMethod.Holm, out var method, out problem)
            || !parsed.TryGetBoundedDouble(Alpha, 0.0001, 0.5, 0.05, out var alpha, out problem))
        {
            return false;
        }

        options = (method, alpha);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((CorrectionMethod Method, double Alpha) options, string text, SubcommandIo io)
    {
        try
        {
            var results = MultipleComparisons.Adjust(SeriesFilter.Parse(text), options.Method);
            io.Out.WriteLine("test      p   adjusted");
            foreach (var r in results)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{r.Index + 1,4}{r.PValue,7:0.####}{r.Adjusted,11:0.####}{(r.Adjusted < options.Alpha ? "  significant" : string.Empty)}"));
            }

            var kept = results.Count(r => r.Adjusted < options.Alpha);
            var raw = results.Count(r => r.PValue < options.Alpha);
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{kept} of {results.Count} significant at {options.Alpha} after correction ({raw} before)"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
