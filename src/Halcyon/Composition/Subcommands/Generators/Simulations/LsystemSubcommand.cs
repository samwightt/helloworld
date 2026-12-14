using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary>
/// <c>halcyon lsystem</c>: grows a Lindenmayer system from an axiom and rewriting rules and prints the string, or draws it with turtle graphics.
/// </summary>
internal sealed class LsystemSubcommand : ISubcommand
{
    private const string Axiom = "--axiom";
    private const string Rule = "--rule";
    private const string Generations = "--generations";
    private const string Draw = "--draw";

    /// <inheritdoc />
    public string Name => "lsystem";

    /// <inheritdoc />
    public string Summary => "Grow an L-system from an axiom and rules, as a string or a turtle drawing.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon lsystem {Axiom} <symbols> [{Rule} <symbol>=<symbols>]... [{Generations} <n>] [{Draw}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Axiom, Generations], [Draw], [Rule], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        if (!parsed.TryGet(Axiom, out var axiom))
        {
            return SubcommandCatalog.Refuse(this, io, $"{Axiom} needs the starting symbols, such as {Axiom} A.");
        }

        if (!parsed.TryGetAssignments(Rule, "symbol=replacement", out var rules, out problem)
            || !parsed.TryGetBoundedNumber(Generations, 0, LSystem.MostGenerations, 4, out var generations, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        LSystem system;
        try
        {
            system = LSystem.Create(axiom, rules);
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }

        try
        {
            var result = system.Expand(generations);
            if (parsed.Has(Draw))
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
