using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Dice;

namespace Halcyon.Composition.Subcommands.Generators.Games;

/// <summary>
/// <c>halcyon dice</c>: rolls dice expressions such as <c>2d6+3</c> or <c>4d6k3</c>, any number of times, seeded, with the dice shown on request.
/// </summary>
internal sealed class DiceSubcommand : ISubcommand
{
    private const string Count = "--count";
    private const string Seed = "--seed";
    private const string Verbose = "--verbose";
    private const int MostCount = 10_000;

    /// <inheritdoc />
    public string Name => "dice";

    /// <inheritdoc />
    public string Summary => "Roll dice expressions like 2d6+3, 4d6k3 (keep best 3) or d%.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon dice <expression>... [{Count} <n>] [{Seed} <n>] [{Verbose}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Count, Seed], [Verbose], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "Give at least one dice expression, such as 2d6+3.");
        }

        if (!parsed.TryGetBoundedNumber(Count, 1, MostCount, 1, out var count, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var expressions = new List<DiceExpression>();
        foreach (var text in parsed.Positionals)
        {
            try
            {
                expressions.Add(DiceExpression.Parse(text));
            }
            catch (FormatException failure)
            {
                return SubcommandCatalog.Refuse(this, io, $"'{text}': {failure.Message}");
            }
        }

        var random = new Random(seed);
        for (var round = 0; round < count; round++)
        {
            foreach (var expression in expressions)
            {
                var roll = expression.Roll(random);
                io.Out.WriteLine(parsed.Has(Verbose) ? $"{expression.Text}: {roll.Detail} = {roll.Total}" : roll.Total.ToString(System.Globalization.CultureInfo.InvariantCulture));
            }
        }

        return ExitCode.Success;
    }
}
