using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Statistics;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon regress</c>: fits a multiple linear regression to rows of a response and its predictors, with the significance of each coefficient.</summary>
internal sealed class RegressSubcommand : TextInputSubcommand<IReadOnlyList<string>>
{
    private const string At = "--at";

    /// <inheritdoc />
    public override string Name => "regress";

    /// <inheritdoc />
    public override string Summary => "Fit a multiple linear regression: coefficients, their significance and R-squared.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon regress [<file> | -] [{At} \"x1 x2 ...\"]...   (one 'y x1 x2 ...' row per observation)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [At];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out IReadOnlyList<string> options, out string? problem)
    {
        options = [.. parsed.GetAll(At)];
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(IReadOnlyList<string> options, string text, SubcommandIo io)
    {
        try
        {
            var model = MultipleRegression.Fit(MultipleRegression.Parse(text));
            io.Out.WriteLine("term             estimate  std error        t        p");
            foreach (var term in model.Terms)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{term.Name,-12}{term.Value,12:0.####}{term.StandardError,11:0.####}{term.T,9:0.##}{term.PValue,9:0.####}"));
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"R-squared {model.RSquared:0.####} (adjusted {model.AdjustedRSquared:0.####}); F({model.FDegrees.Model}, {model.FDegrees.Residual}) = {model.F:0.###}, p = {model.FPValue:0.####}; residual error {model.ResidualStandardError:0.####}"));
            foreach (var query in options)
            {
                var values = query.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);
                if (!values.All(v => double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var x) && double.IsFinite(x)))
                {
                    return SubcommandCatalog.Refuse(this, io, $"{At} needs numbers, not '{query}'.");
                }

                var prediction = model.Predict([.. values.Select(v => double.Parse(v, CultureInfo.InvariantCulture))]);
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"at {string.Join(' ', values)}: {prediction:0.####}"));
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
