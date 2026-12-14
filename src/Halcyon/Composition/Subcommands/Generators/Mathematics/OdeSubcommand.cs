using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Charts;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon ode</c>: solves dy/dx = f(x, y) numerically and tabulates or plots the solution.</summary>
internal sealed class OdeSubcommand : OperandsSubcommand<(double X0, double Y0, double X1, int Steps, OdeMethod Method, int Digits, bool All, bool Plot), string>
{
    private const string From = "--from";
    private const string Y0 = "--y0";
    private const string To = "--to";
    private const string Steps = "--steps";
    private const string Method = "--method";
    private const string Digits = "--digits";
    private const string All = "--all";
    private const string Plot = "--plot";

    private static readonly NamedChoices<OdeMethod> Methods = new("method", ("euler", OdeMethod.Euler), ("heun", OdeMethod.Heun), ("rk4", OdeMethod.Rk4));

    /// <inheritdoc />
    public override string Name => "ode";

    /// <inheritdoc />
    public override string Summary => "Solve dy/dx = f(x, y) numerically (Euler, Heun or Runge-Kutta) and tabulate or plot it.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon ode <f(x,y)> [{From} <x>] [{Y0} <y>] [{To} <x>] [{Steps} <n>] [{Method} {Methods.Usage}] [{Digits} <n>] [{All}] [{Plot}]";

    /// <inheritdoc />
    protected override string MissingOperands => "Give the right-hand side of dy/dx = f(x, y), such as: 'y' or 'x - y'.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [From, Y0, To, Steps, Method, Digits];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [All, Plot];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double X0, double Y0, double X1, int Steps, OdeMethod Method, int Digits, bool All, bool Plot) options, out string? problem)
    {
        options = default;
        if (parsed.Positionals.Count != 1)
        {
            problem = MissingOperands;
            return false;
        }

        if (!TryNumber(parsed, From, 0, out var x0, out problem)
            || !TryNumber(parsed, Y0, 1, out var y0, out problem)
            || !TryNumber(parsed, To, 1, out var x1, out problem)
            || !parsed.TryGetBoundedNumber(Steps, 1, 100_000, 100, out var steps, out problem)
            || !parsed.TryGetBoundedNumber(Digits, 1, 15, 8, out var digits, out problem)
            || !Methods.TryResolve(parsed, Method, OdeMethod.Rk4, out var method, out problem))
        {
            return false;
        }

        options = (x0, y0, x1, steps, method, digits, parsed.Has(All), parsed.Has(Plot));
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, (double X0, double Y0, double X1, int Steps, OdeMethod Method, int Digits, bool All, bool Plot) options, out string operand, out string? problem)
    {
        operand = text;
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double X0, double Y0, double X1, int Steps, OdeMethod Method, int Digits, bool All, bool Plot) options, IReadOnlyList<string> operands, SubcommandIo io)
    {
        try
        {
            var points = OdeSolver.Solve(OdeSolver.FunctionOf(operands[0]), options.X0, options.Y0, options.X1, options.Steps, options.Method);
            string Show(double value) => value.ToString("G" + options.Digits, CultureInfo.InvariantCulture);
            var shown = options.All || points.Count <= 25
                ? points
                : [.. Enumerable.Range(0, 21).Select(row => points[(int)Math.Round(row * (points.Count - 1) / 20.0)])];
            foreach (var (x, y) in shown)
            {
                io.Out.WriteLine($"{Show(x)} {Show(y)}");
            }

            if (options.Plot)
            {
                io.Out.WriteLine();
                foreach (var line in ScatterPlot.Render(shown.Count > 60 ? [.. Enumerable.Range(0, 60).Select(i => shown[(int)Math.Round(i * (shown.Count - 1) / 59.0)])] : shown, null, 61, 21))
                {
                    io.Out.WriteLine(line);
                }
            }

            return ExitCode.Success;
        }
        catch (InvalidOperationException failure)
        {
            io.Error.WriteLine($"halcyon ode: {failure.Message}");
            return ExitCode.Failure;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }

    private static bool TryNumber(SubcommandArguments parsed, string option, double fallback, out double value, out string? problem)
    {
        value = fallback;
        problem = null;
        if (!parsed.TryGet(option, out var text))
        {
            return true;
        }

        try
        {
            value = ExpressionEvaluator.Evaluate(text);
            return true;
        }
        catch (FormatException failure)
        {
            problem = $"{option} needs a number or expression, not '{text}': {failure.Message}";
            return false;
        }
    }
}
