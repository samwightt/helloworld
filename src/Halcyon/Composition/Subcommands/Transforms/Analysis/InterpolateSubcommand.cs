using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon interpolate</c>: estimates values between known <c>x y</c> points by straight lines, a polynomial, a smooth spline or the nearest point.</summary>
internal sealed class InterpolateSubcommand : TextInputSubcommand<(InterpolationMethod Method, IReadOnlyList<double> At, int Samples, bool Plot)>
{
    private const string Method = "--method";
    private const string At = "--at";
    private const string Samples = "--samples";
    private const string Plot = "--plot";

    private static readonly NamedChoices<InterpolationMethod> Methods = new(
        "method",
        ("linear", InterpolationMethod.Linear),
        ("lagrange", InterpolationMethod.Lagrange),
        ("spline", InterpolationMethod.Spline),
        ("nearest", InterpolationMethod.Nearest));

    /// <inheritdoc />
    public override string Name => "interpolate";

    /// <inheritdoc />
    public override string Summary => "Estimate values between known x,y points (linear, Lagrange polynomial, cubic spline or nearest).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon interpolate [<file> | -] [{Method} {Methods.Usage}] [{At} <x>]... [{Samples} <2-1000>] [{Plot}]   (one 'x y' pair per line)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Method, Samples];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Plot];

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [At];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (InterpolationMethod Method, IReadOnlyList<double> At, int Samples, bool Plot) options, out string? problem)
    {
        options = default;
        if (!Methods.TryResolve(parsed, Method, InterpolationMethod.Spline, out var method, out problem)
            || !parsed.TryGetBoundedNumber(Samples, 2, 1000, 11, out var samples, out problem))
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

        options = (method, at, samples, parsed.Has(Plot));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((InterpolationMethod Method, IReadOnlyList<double> At, int Samples, bool Plot) options, string text, SubcommandIo io)
    {
        try
        {
            var points = PolynomialFit.ParsePoints(text);
            var curve = Interpolation.Through(points, options.Method);
            var queries = options.At.Count > 0
                ? options.At
                : [.. Enumerable.Range(0, options.Samples).Select(i => curve.Low + ((curve.High - curve.Low) * i / (options.Samples - 1)))];
            foreach (var x in queries)
            {
                io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{x:0.######} {curve.At(x):0.######}"));
            }

            if (options.Plot)
            {
                foreach (var line in ScatterPlot.Render(points, x => curve.At(Math.Clamp(x, curve.Low, curve.High)), 60, 20))
                {
                    io.Out.WriteLine(line);
                }
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
