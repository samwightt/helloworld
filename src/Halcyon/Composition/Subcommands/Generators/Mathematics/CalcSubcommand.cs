using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;
using Halcyon.Domain.Lines;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary>
/// <c>halcyon calc</c>: evaluates an arithmetic expression given with <c>--eval</c>, or one expression per line of a file or standard input.
/// </summary>
internal sealed class CalcSubcommand : ISubcommand
{
    private const string Eval = "--eval";
    private const string Precision = "--precision";

    /// <inheritdoc />
    public string Name => "calc";

    /// <inheritdoc />
    public string Summary => "Evaluate arithmetic expressions (one per line, or --eval) with functions and constants.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon calc ({Eval} <expression> | [<file> | -]) [{Precision} <digits>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Eval, Precision], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var hasExpression = parsed.TryGet(Eval, out var expression);
        if (parsed.Positionals.Count > 1 || (hasExpression && parsed.Positionals.Count > 0))
        {
            return SubcommandCatalog.Refuse(this, io, $"Give either {Eval} <expression> or one file (or - for standard input).");
        }

        if (!parsed.TryGetBoundedNumber(Precision, 0, 15, -1, out var precision, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var text = expression;
        if (!hasExpression)
        {
            var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
            if (!SubcommandInput.TryRead(Name, io, source, out text))
            {
                return ExitCode.Failure;
            }
        }

        var lines = LineSplitter.Split(text).Select((line, index) => (Line: line, Number: index + 1)).Where(entry => entry.Line.Trim().Length > 0).ToList();
        if (lines.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "There is nothing to calculate.");
        }

        foreach (var (line, number) in lines)
        {
            try
            {
                io.Out.WriteLine(Format(ExpressionEvaluator.Evaluate(line), precision));
            }
            catch (FormatException failure)
            {
                io.Error.WriteLine($"halcyon calc: {(hasExpression ? string.Empty : $"line {number}: ")}{failure.Message}");
                return ExitCode.Failure;
            }
        }

        return ExitCode.Success;
    }

    private static string Format(double value, int precision)
    {
        var text = precision < 0 ? value.ToString("G15", CultureInfo.InvariantCulture) : value.ToString("F" + precision, CultureInfo.InvariantCulture);
        return text is "-0" || (text.StartsWith("-0.") && text.Skip(3).All(digit => digit == '0')) ? text[1..] : text;
    }
}
