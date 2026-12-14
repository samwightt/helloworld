using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Dice;

namespace Halcyon.Composition.Subcommands.Generators.Games;

/// <summary><c>halcyon odds</c>: shows how likely each total of a dice expression is, as a bar chart with the average.</summary>
internal sealed class OddsSubcommand : ISubcommand
{
    private const string Width = "--width";
    private const string AtLeast = "--at-least";

    /// <inheritdoc />
    public string Name => "odds";

    /// <inheritdoc />
    public string Summary => "Show the probability of every total of a dice expression.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon odds <expression> [{Width} <chars>] [{AtLeast}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Width], [AtLeast], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 1)
        {
            return SubcommandCatalog.Refuse(this, io, "Give one dice expression, such as 2d6+3.");
        }

        if (!parsed.TryGetBoundedNumber(Width, 1, 200, 40, out var width, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        DiceDistribution distribution;
        try
        {
            distribution = DiceExpression.Parse(parsed.Positionals[0]).Distribution();
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }

        foreach (var line in distribution.Render(width, parsed.Has(AtLeast)))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
