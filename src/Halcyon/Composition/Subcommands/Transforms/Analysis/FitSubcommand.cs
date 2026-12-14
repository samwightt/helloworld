using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon fit</c>: fits a least-squares line or polynomial to the <c>x y</c> points of a file or standard input.</summary>
internal sealed class FitSubcommand : TextInputSubcommand<(int Degree, int Digits, IReadOnlyList<double> At, bool Residuals, bool Plot)>
{
    private const string Degree = "--degree";
    private const string Digits = "--digits";
    private const string At = "--at";
    private const string Residuals = "--residuals";
    private const string Plot = "--plot";

    /// <inheritdoc />
    public override string Name => "fit";

    /// <inheritdoc />
    public override string Summary => "Fit a least-squares line or polynomial to x,y points, with R-squared and predictions.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon fit [<file> | -] [{Degree} <1-{PolynomialFit.MostDegree}>] [{Digits} <n>] [{At} <x>]... [{Residuals}] [{Plot}]   (one 'x y' pair per line)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Degree, Digits];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Residuals, Plot];

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [At];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Degree, int Digits, IReadOnlyList<double> At, bool Residuals, bool Plot) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Degree, 1, PolynomialFit.MostDegree, 1, out var degree, out problem)
            || !parsed.TryGetBoundedNumber(Digits, 1, 15, 6, out var digits, out problem))
        {
            return false;
        }

        var at = new List<double>();
        foreach (var text in parsed.GetAll(At))
        {
            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var x) || !double.IsFinite(x))
            {
                problem = $"{At} needs a number, not '{text}'.";
                return false;
            }

            at.Add(x);
        }

        options = (degree, digits, at, parsed.Has(Residuals), parsed.Has(Plot));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Degree, int Digits, IReadOnlyList<double> At, bool Residuals, bool Plot) options, string text, SubcommandIo io)
    {
        try
        {
            var points = PolynomialFit.ParsePoints(text);
            var fit = PolynomialFit.Fit(points, options.Degree);
            string Show(double value) => value.ToString("G" + options.Digits, CultureInfo.InvariantCulture);
            io.Out.WriteLine(fit.Equation(options.Digits));
            io.Out.WriteLine($"R² = {Show(fit.RSquared)}, rmse = {Show(fit.RootMeanSquareError)}, {fit.Points} points");
            foreach (var x in options.At)
            {
                io.Out.WriteLine($"f({Show(x)}) = {Show(fit.Predict(x))}");
            }

            if (options.Residuals)
            {
                foreach (var (x, y) in points)
                {
                    io.Out.WriteLine($"{Show(x)} {Show(y)} residual {Show(y - fit.Predict(x))}");
                }
            }

            if (options.Plot)
            {
                io.Out.WriteLine();
                foreach (var line in ScatterPlot.Render(points, fit.Predict, 61, 21))
                {
                    io.Out.WriteLine(line);
                }
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
