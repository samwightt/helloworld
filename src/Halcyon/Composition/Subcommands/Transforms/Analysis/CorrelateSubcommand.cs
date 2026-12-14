using Halcyon.Domain.Calculation.Statistics;
using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon correlate</c>: measures how strongly the two columns of <c>x y</c> lines move together.</summary>
internal sealed class CorrelateSubcommand : TextInputSubcommand<bool>
{
    /// <inheritdoc />
    public override string Name => "correlate";

    /// <inheritdoc />
    public override string Summary => "Measure how strongly two columns of numbers move together (Pearson and Spearman).";

    /// <inheritdoc />
    public override string Usage => "Usage: halcyon correlate [<file> | -]   (one 'x y' pair per line)";

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        options = false;
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, string text, SubcommandIo io)
    {
        try
        {
            var result = Correlation.Of(PolynomialFit.ParsePoints(text));
            io.Out.WriteLine(Line("Pearson ", result.Pearson));
            io.Out.WriteLine(Line("Spearman", result.Spearman));
            if (result.Low is { } low && result.High is { } high)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"Pearson 95% interval: {low:0.000} to {high:0.000}"));
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{result.Count} pairs"));
            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }

    private static string Line(string name, CorrelationCoefficient c) =>
        string.Create(CultureInfo.InvariantCulture, $"{name} r = {c.Coefficient,6:0.000}  p = {c.PValue:0.####}  ({Correlation.Strength(c.Coefficient)})");
}
