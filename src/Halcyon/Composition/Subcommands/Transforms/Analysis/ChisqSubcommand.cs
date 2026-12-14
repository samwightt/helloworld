using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon chisq</c>: runs a chi-square test on a table of counts, for independence of rows and columns or, for a single row, a uniform spread.</summary>
internal sealed class ChisqSubcommand : TextInputSubcommand<double>
{
    private const string Alpha = "--alpha";

    /// <inheritdoc />
    public override string Name => "chisq";

    /// <inheritdoc />
    public override string Summary => "Chi-square test of a table of counts: are rows and columns independent (or, for one row, is the spread even)?";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon chisq [<file> | -] [{Alpha} <0-0.5>]   (one row of counts per line)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Alpha];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out double options, out string? problem) =>
        parsed.TryGetBoundedDouble(Alpha, 0.0001, 0.5, 0.05, out options, out problem);

    /// <inheritdoc />
    protected override ExitCode Execute(double options, string text, SubcommandIo io)
    {
        try
        {
            var result = ChiSquareTest.Test(ChiSquareTest.Parse(text));
            var single = result.Observed.Count == 1 || result.Observed[0].Count == 1;
            io.Out.WriteLine("expected counts if " + (single ? "the spread were even:" : "rows and columns were independent:"));
            foreach (var row in result.Expected)
            {
                io.Out.WriteLine("  " + string.Join("  ", row.Select(v => v.ToString("0.##", CultureInfo.InvariantCulture).PadLeft(7))));
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"chi-square = {result.ChiSquare:0.###}, df = {result.Degrees}, p = {result.PValue:0.####}, {(single ? "Cohen's w" : "Cramer's V")} = {result.EffectSize:0.###}"));
            io.Out.WriteLine(result.PValue < options
                ? string.Create(CultureInfo.InvariantCulture, $"{(single ? "the spread is not even" : "rows and columns are associated")} (p < {options})")
                : string.Create(CultureInfo.InvariantCulture, $"no significant {(single ? "departure from an even spread" : "association")} (p >= {options})"));
            if (result.SmallExpected > 0)
            {
                io.Out.WriteLine($"warning: {result.SmallExpected} cell{(result.SmallExpected == 1 ? string.Empty : "s")} expect fewer than 5, so the p-value is only approximate");
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
