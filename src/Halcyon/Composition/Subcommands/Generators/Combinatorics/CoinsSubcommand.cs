using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon coins</c>: makes change with the fewest coins, shows where the greedy method goes wrong, and counts the ways to pay.</summary>
internal sealed class CoinsSubcommand : OperandsSubcommand<CoinsSubcommand.CoinOptions, int>
{
    private const string With = "--with";
    private const string Ways = "--ways";

    /// <summary>The validated options of <c>halcyon coins</c>.</summary>
    /// <param name="Denominations">The coin values, largest first.</param>
    /// <param name="Ways">Whether to also count the ways to pay.</param>
    internal sealed record CoinOptions(IReadOnlyList<int> Denominations, bool Ways);

    /// <inheritdoc />
    public override string Name => "coins";

    /// <inheritdoc />
    public override string Summary => "Make change with the fewest coins, compare with greedy, and count the ways to pay.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon coins <amount>... [{With} <values>] [{Ways}]   (values are comma separated, default 1,5,10,25)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one amount.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [With];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Ways];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out CoinOptions options, out string? problem)
    {
        options = new CoinOptions([], false);
        problem = null;
        var text = parsed.TryGet(With, out var given) ? given : "1,5,10,25";
        var values = new List<int>();
        foreach (var part in text.Split(',', StringSplitOptions.TrimEntries))
        {
            if (!int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out var value))
            {
                problem = $"{With} needs positive whole numbers separated by commas, not '{part}'.";
                return false;
            }

            values.Add(value);
        }

        try
        {
            options = new CoinOptions(CoinChange.Normalise(values), parsed.Has(Ways));
            return true;
        }
        catch (ArgumentException failure)
        {
            problem = failure.Message.Split(" (Parameter")[0];
            return false;
        }
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, CoinOptions options, out int operand, out string? problem)
    {
        problem = null;
        if (int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand) && operand <= CoinChange.MostAmount)
        {
            return true;
        }

        problem = $"'{text}' is not a whole amount from 0 to {CoinChange.MostAmount}.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(CoinOptions options, IReadOnlyList<int> operands, SubcommandIo io)
    {
        foreach (var amount in operands)
        {
            var fewest = CoinChange.Fewest(amount, options.Denominations);
            io.Out.WriteLine(fewest is null ? $"{amount}: impossible" : $"{amount}: {Describe(fewest)}");
            if (fewest is not null && CoinChange.Greedy(amount, options.Denominations) is var greedy && greedy?.Count != fewest.Count)
            {
                io.Out.WriteLine($"  greedy {(greedy is null ? "gets stuck" : $"needs {greedy.Count} coins: {string.Join(' ', greedy)}")}");
            }

            if (options.Ways)
            {
                io.Out.WriteLine($"  ways: {CoinChange.Ways(amount, options.Denominations)}");
            }
        }

        return ExitCode.Success;
    }

    private static string Describe(IReadOnlyList<int> coins) =>
        coins.Count == 0 ? "no coins" : $"{string.Join(' ', coins)} ({coins.Count} {(coins.Count == 1 ? "coin" : "coins")})";
}
