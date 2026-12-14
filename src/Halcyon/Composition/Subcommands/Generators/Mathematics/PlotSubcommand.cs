using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon plot</c>: plots functions of x, such as <c>sin(x)</c>, as text.</summary>
internal sealed class PlotSubcommand : OperandsSubcommand<(double From, double To, int Width, int Height, double? Low, double? High), string>
{
    private const string From = "--from";
    private const string To = "--to";
    private const string Width = "--width";
    private const string Height = "--height";
    private const string Low = "--ymin";
    private const string High = "--ymax";

    /// <inheritdoc />
    public override string Name => "plot";

    /// <inheritdoc />
    public override string Summary => "Plot functions of x, like 'sin(x)' or 'x^2 - 2', as text with axes.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon plot <f(x)>... [{From} <x>] [{To} <x>] [{Width} <n>] [{Height} <n>] [{Low} <y>] [{High} <y>]   (up to {FunctionPlot.MostFunctions} functions)";

    /// <inheritdoc />
    protected override string MissingOperands => $"Give 1 to {FunctionPlot.MostFunctions} functions of x to plot.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [From, To, Width, Height, Low, High];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double From, double To, int Width, int Height, double? Low, double? High) options, out string? problem)
    {
        options = default;
        if (parsed.Positionals.Count > FunctionPlot.MostFunctions)
        {
            problem = MissingOperands;
            return false;
        }

        if (!TryReal(parsed, From, -10, out var from, out problem)
            || !TryReal(parsed, To, 10, out var to, out problem)
            || !TryReal(parsed, Low, double.NaN, out var low, out problem)
            || !TryReal(parsed, High, double.NaN, out var high, out problem)
            || !parsed.TryGetBoundedNumber(Width, FunctionPlot.LeastSide, FunctionPlot.MostSide, 61, out var width, out problem)
            || !parsed.TryGetBoundedNumber(Height, FunctionPlot.LeastSide, FunctionPlot.MostSide, 21, out var height, out problem))
        {
            return false;
        }

        options = (from, to, width, height, double.IsNaN(low) ? null : low, double.IsNaN(high) ? null : high);
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, (double From, double To, int Width, int Height, double? Low, double? High) options, out string operand, out string? problem)
    {
        operand = text;
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double From, double To, int Width, int Height, double? Low, double? High) options, IReadOnlyList<string> operands, SubcommandIo io)
    {
        try
        {
            foreach (var line in FunctionPlot.Render(operands, options.From, options.To, options.Width, options.Height, options.Low, options.High))
            {
                io.Out.WriteLine(line);
            }

            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }

    private static bool TryReal(SubcommandArguments parsed, string option, double fallback, out double value, out string? problem)
    {
        value = fallback;
        problem = null;
        if (!parsed.TryGet(option, out var text))
        {
            return true;
        }

        if (double.TryParse(text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out value) && double.IsFinite(value))
        {
            return true;
        }

        problem = $"{option} needs a number, not '{text}'.";
        return false;
    }
}
