using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon rpn</c>: converts an ordinary arithmetic expression to reverse Polish notation, or evaluates postfix, optionally showing the stack at each step.</summary>
internal sealed class RpnSubcommand : ISubcommand
{
    private const string Eval = "--eval";
    private const string Steps = "--steps";

    /// <inheritdoc />
    public string Name => "rpn";

    /// <inheritdoc />
    public string Summary => "Convert an expression to reverse Polish notation, or evaluate postfix step by step.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon rpn <expression>... [{Eval}] [{Steps}]   (without {Eval} the expression is ordinary arithmetic)";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [], [Eval, Steps], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "Give an expression.");
        }

        var text = string.Join(' ', parsed.Positionals);
        try
        {
            var tokens = parsed.Has(Eval) ? text.Split(' ', StringSplitOptions.RemoveEmptyEntries) : ReversePolish.ToPostfix(text);
            if (!parsed.Has(Eval) && !parsed.Has(Steps))
            {
                io.Out.WriteLine(string.Join(' ', tokens));
                return ExitCode.Success;
            }

            var steps = ReversePolish.Evaluate(tokens);
            if (!parsed.Has(Eval))
            {
                io.Out.WriteLine(string.Join(' ', tokens));
            }

            if (parsed.Has(Steps))
            {
                foreach (var step in steps)
                {
                    io.Out.WriteLine($"{step.Token,-4} [{string.Join(", ", step.Stack.Select(Number))}]");
                }
            }

            io.Out.WriteLine($"= {Number(steps[^1].Stack[0])}");
            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }

    private static string Number(double value) => value.ToString("0.############", CultureInfo.InvariantCulture);
}
