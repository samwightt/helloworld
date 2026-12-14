using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary>
/// <c>halcyon lsystem</c>: grows a Lindenmayer system from an axiom and rewriting rules and prints the string, or draws it with turtle graphics.
/// </summary>
internal sealed class LsystemSubcommand : OptionsSubcommand<(LSystem System, int Generations, bool Draw)>
{
    private const string Axiom = "--axiom";
    private const string Rule = "--rule";
    private const string Generations = "--generations";
    private const string Draw = "--draw";

    /// <inheritdoc />
    public override string Name => "lsystem";

    /// <inheritdoc />
    public override string Summary => "Grow an L-system from an axiom and rules, as a string or a turtle drawing.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon lsystem {Axiom} <symbols> [{Rule} <symbol>=<symbols>]... [{Generations} <n>] [{Draw}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Axiom, Generations];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Draw];

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [Rule];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (LSystem System, int Generations, bool Draw) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGet(Axiom, out var axiom))
        {
            problem = $"{Axiom} needs the starting symbols, such as {Axiom} A.";
            return false;
        }

        if (!parsed.TryGetAssignments(Rule, "symbol=replacement", out var rules, out problem)
            || !parsed.TryGetBoundedNumber(Generations, 0, LSystem.MostGenerations, 4, out var generations, out problem))
        {
            return false;
        }

        try
        {
            options = (LSystem.Create(axiom, rules), generations, parsed.Has(Draw));
            return true;
        }
        catch (ArgumentException failure)
        {
            problem = failure.Message.Split(" (Parameter")[0];
            return false;
        }
    }

    /// <inheritdoc />
    protected override ExitCode Execute((LSystem System, int Generations, bool Draw) options, SubcommandIo io)
    {
        try
        {
            var result = options.System.Expand(options.Generations);
            if (options.Draw)
            {
                foreach (var line in LSystem.Draw(result))
                {
                    io.Out.WriteLine(line);
                }
            }
            else
            {
                io.Out.WriteLine(result);
            }

            return ExitCode.Success;
        }
        catch (InvalidOperationException failure)
        {
            io.Error.WriteLine($"halcyon lsystem: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
