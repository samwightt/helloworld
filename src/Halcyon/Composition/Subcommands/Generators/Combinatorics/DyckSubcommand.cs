using System.Globalization;
using System.Numerics;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.Combinatorics;

namespace Halcyon.Composition.Subcommands.Generators.Combinatorics;

/// <summary><c>halcyon dyck</c>: counts, lists, picks and draws balanced parentheses (Dyck words).</summary>
internal sealed class DyckSubcommand : OperandsSubcommand<(bool Draw, int Limit, BigInteger? Index), int>
{
    private const string Draw = "--draw";
    private const string Limit = "--limit";
    private const string Index = "--index";

    /// <inheritdoc />
    public override string Name => "dyck";

    /// <inheritdoc />
    public override string Summary => "Count, list, pick and draw the balanced parentheses of n pairs (Catalan numbers).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon dyck <pairs>... [{Draw}] [{Limit} <m> | {Index} <k>]   (pairs up to {DyckPaths.MostPairs}; lists 20 by default, {Limit} 0 only counts)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one number of pairs, for example 3.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Limit, Index];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Draw];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool Draw, int Limit, BigInteger? Index) options, out string? problem)
    {
        options = default;
        BigInteger? index = null;
        if (parsed.TryGet(Index, out var text))
        {
            if (parsed.TryGet(Limit, out _))
            {
                problem = $"{Limit} and {Index} cannot be used together.";
                return false;
            }

            if (!BigInteger.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var parsedIndex))
            {
                problem = $"'{text}' is not a whole number position.";
                return false;
            }

            index = parsedIndex;
        }

        if (!parsed.TryGetBoundedNumber(Limit, 0, 10_000, 20, out var limit, out problem))
        {
            return false;
        }

        options = (parsed.Has(Draw), limit, index);
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, (bool Draw, int Limit, BigInteger? Index) options, out int operand, out string? problem)
    {
        problem = null;
        if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand) || operand > DyckPaths.MostPairs)
        {
            problem = $"'{text}' is not a whole number from 0 to {DyckPaths.MostPairs}.";
        }
        else if (options.Index is { } index && index >= DyckPaths.Count(operand))
        {
            problem = $"{Index} {index} is out of range: {operand} pairs have only {DyckPaths.Count(operand)} arrangements (0 to {DyckPaths.Count(operand) - 1}).";
        }

        return problem is null;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool Draw, int Limit, BigInteger? Index) options, IReadOnlyList<int> operands, SubcommandIo io)
    {
        foreach (var pairs in operands)
        {
            var count = DyckPaths.Count(pairs);
            io.Out.WriteLine($"{pairs}: {count} balanced {(count.IsOne ? "string" : "strings")}");
            var words = options.Index is { } index ? [DyckPaths.At(pairs, index)] : DyckPaths.List(pairs).Take(options.Limit);
            foreach (var word in words)
            {
                Show(word, options.Draw, io);
            }
        }

        return ExitCode.Success;
    }

    private static void Show(string word, bool draw, SubcommandIo io)
    {
        io.Out.WriteLine(word.Length == 0 ? "  (empty)" : $"  {word}");
        if (draw)
        {
            foreach (var line in DyckPaths.Draw(word))
            {
                io.Out.WriteLine($"    {line}");
            }
        }
    }
}
