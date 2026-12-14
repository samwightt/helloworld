using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon bezier</c>: draws the Bézier curve of some control points, or lists points along it.</summary>
internal sealed class BezierSubcommand : OperandsSubcommand<(int Width, int Height, int Samples, double? At), (double X, double Y)>
{
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Samples = "--samples";
    private const string At = "--at";

    /// <inheritdoc />
    public override string Name => "bezier";

    /// <inheritdoc />
    public override string Summary => "Draw the Bézier curve of control points x,y (de Casteljau), or list points along it.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon bezier <x,y> <x,y> [<x,y> ...] [{Width} <n>] [{Height} <n>] [{Samples} <n>] [{At} <0-1>]";

    /// <inheritdoc />
    protected override string MissingOperands => $"Give {BezierCurve.LeastPoints} to {BezierCurve.MostPoints} control points such as: 0,0 1,3 4,3 5,0";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Width, Height, Samples, At];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Width, int Height, int Samples, double? At) options, out string? problem)
    {
        options = default;
        double? at = null;
        if (!parsed.TryGetBoundedNumber(Width, BezierCurve.LeastSide, BezierCurve.MostSide, 60, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, BezierCurve.LeastSide, BezierCurve.MostSide, 20, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Samples, 0, 1000, 0, out var samples, out problem))
        {
            return false;
        }

        if (parsed.TryGet(At, out _))
        {
            if (!parsed.TryGetBoundedDouble(At, 0, 1, 0, out var t, out problem))
            {
                return false;
            }

            at = t;
        }

        if (samples == 1)
        {
            problem = $"{Samples} needs at least 2 points (or 0 to draw instead).";
            return false;
        }

        options = (width, height, samples, at);
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, (int Width, int Height, int Samples, double? At) options, out (double X, double Y) operand, out string? problem)
    {
        operand = default;
        problem = null;
        try
        {
            operand = BezierCurve.ParsePoint(text);
            return true;
        }
        catch (FormatException failure)
        {
            problem = failure.Message;
            return false;
        }
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Width, int Height, int Samples, double? At) options, IReadOnlyList<(double X, double Y)> operands, SubcommandIo io)
    {
        BezierCurve curve;
        try
        {
            curve = BezierCurve.Of(operands);
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }

        string Show((double X, double Y) point) => string.Create(CultureInfo.InvariantCulture, $"{point.X:0.####},{point.Y:0.####}");
        if (options.At is { } t)
        {
            io.Out.WriteLine(Show(curve.At(t)));
        }
        else if (options.Samples > 0)
        {
            foreach (var point in curve.Sample(options.Samples))
            {
                io.Out.WriteLine(Show(point));
            }
        }
        else
        {
            foreach (var line in curve.Render(options.Width, options.Height))
            {
                io.Out.WriteLine(line);
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"degree {curve.Degree}, length {curve.Length():0.###}  (* curve, . control polygon, O control points)"));
        }

        return ExitCode.Success;
    }
}
