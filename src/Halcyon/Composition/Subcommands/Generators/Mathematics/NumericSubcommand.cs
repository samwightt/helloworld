using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon numeric</c>: numerical calculus on an expression of x: roots, definite integrals, derivatives and extrema.</summary>
internal sealed class NumericSubcommand : OperandsSubcommand<(double From, double To, double? At, int Digits), string>
{
    private const string From = "--from";
    private const string To = "--to";
    private const string At = "--at";
    private const string Digits = "--digits";

    private static readonly string[] Modes = ["root", "integral", "derivative", "min", "max"];

    /// <inheritdoc />
    public override string Name => "numeric";

    /// <inheritdoc />
    public override string Summary => "Numerical calculus on an expression of x: find roots, integrate, differentiate, find minima and maxima.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon numeric <{string.Join('|', Modes)}> <f(x)> [{From} <x>] [{To} <x>] [{At} <x>] [{Digits} <n>]   (limits may be expressions such as 2*pi; {At} is for derivative)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give a mode and a function of x, such as: root 'x^2 - 2'.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [From, To, At, Digits];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (double From, double To, double? At, int Digits) options, out string? problem)
    {
        options = default;
        if (parsed.Positionals.Count != 2)
        {
            problem = MissingOperands;
            return false;
        }

        if (!Modes.Contains(parsed.Positionals[0]))
        {
            problem = $"Unknown mode '{parsed.Positionals[0]}'. Choose one of: {string.Join(", ", Modes)}.";
            return false;
        }

        if (!TryNumber(parsed, From, -10, out var from, out problem)
            || !TryNumber(parsed, To, 10, out var to, out problem)
            || !TryNumber(parsed, At, double.NaN, out var at, out problem)
            || !parsed.TryGetBoundedNumber(Digits, 1, 15, 10, out var digits, out problem))
        {
            return false;
        }

        var derivative = parsed.Positionals[0] == "derivative";
        if (derivative && double.IsNaN(at))
        {
            problem = $"derivative needs {At} <x>.";
            return false;
        }

        if (!derivative && !double.IsNaN(at))
        {
            problem = $"{At} only applies to derivative.";
            return false;
        }

        options = (from, to, double.IsNaN(at) ? null : at, digits);
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, (double From, double To, double? At, int Digits) options, out string operand, out string? problem)
    {
        operand = text;
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((double From, double To, double? At, int Digits) options, IReadOnlyList<string> operands, SubcommandIo io)
    {
        string Show(double value) => value.ToString("G" + options.Digits, CultureInfo.InvariantCulture);
        try
        {
            var f = NumericalAnalysis.FunctionOf(operands[1]);
            switch (operands[0])
            {
                case "root":
                    var roots = NumericalAnalysis.Roots(f, options.From, options.To);
                    foreach (var root in roots)
                    {
                        io.Out.WriteLine($"x = {Show(root)}");
                    }

                    if (roots.Count == 0)
                    {
                        io.Error.WriteLine("halcyon numeric: no sign change found in the range.");
                        return ExitCode.Of(1);
                    }

                    return ExitCode.Success;
                case "integral":
                    io.Out.WriteLine(Show(NumericalAnalysis.Integral(f, options.From, options.To)));
                    return ExitCode.Success;
                case "derivative":
                    io.Out.WriteLine(Show(NumericalAnalysis.Derivative(f, options.At!.Value)));
                    return ExitCode.Success;
                default:
                    var (x, value) = NumericalAnalysis.Extremum(f, options.From, options.To, operands[0] == "max");
                    io.Out.WriteLine($"x = {Show(x)}, f(x) = {Show(value)}");
                    return ExitCode.Success;
            }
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
