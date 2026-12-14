using System.Numerics;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon base</c>: converts whole numbers between bases 2 to 36 and can draw their bits.</summary>
internal sealed class BaseSubcommand : OperandsSubcommand<BaseSubcommand.BaseOptions, BigInteger>
{
    /// <summary>The validated options of <c>halcyon base</c>.</summary>
    /// <param name="From">The base the digits are in, or <see langword="null" /> to let a prefix decide.</param>
    /// <param name="To">The single base to print in, or <see langword="null" /> for the usual four.</param>
    /// <param name="Bits">Whether to draw the bits.</param>
    internal sealed record BaseOptions(int? From, int? To, bool Bits);

    private const string From = "--from";
    private const string To = "--to";
    private const string Bits = "--bits";

    private static readonly (string Name, int Base)[] Table = [("binary", 2), ("octal", 8), ("decimal", 10), ("hex", 16)];

    /// <inheritdoc />
    public override string Name => "base";

    /// <inheritdoc />
    public override string Summary => "Convert whole numbers between bases 2 to 36 and draw their bits.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon base <number>... [{From} <base>] [{To} <base>] [{Bits}]   (0x, 0b and 0o prefixes are understood)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give at least one number to convert.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [From, To];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Bits];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out BaseOptions options, out string? problem)
    {
        options = new BaseOptions(null, null, parsed.Has(Bits));
        if (!parsed.TryGetBoundedNumber(From, NumberBases.LeastBase, NumberBases.MostBase, 0, out var from, out problem)
            || !parsed.TryGetBoundedNumber(To, NumberBases.LeastBase, NumberBases.MostBase, 0, out var to, out problem))
        {
            return false;
        }

        options = new BaseOptions(parsed.TryGet(From, out _) ? from : null, parsed.TryGet(To, out _) ? to : null, parsed.Has(Bits));
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, BaseOptions options, out BigInteger operand, out string? problem)
    {
        problem = null;
        try
        {
            operand = NumberBases.Parse(text, options.From);
            return true;
        }
        catch (FormatException failure)
        {
            operand = BigInteger.Zero;
            problem = $"'{text}': {failure.Message}";
            return false;
        }
    }

    /// <inheritdoc />
    protected override ExitCode Execute(BaseOptions options, IReadOnlyList<BigInteger> operands, SubcommandIo io)
    {
        foreach (var value in operands)
        {
            Print(value, options.To, options.Bits, io);
        }

        return ExitCode.Success;
    }

    private static void Print(BigInteger value, int? to, bool bits, SubcommandIo io)
    {
        if (to is { } single)
        {
            io.Out.WriteLine(NumberBases.Format(value, single));
        }
        else
        {
            io.Out.WriteLine(string.Join("  ", Table.Select(entry => $"{entry.Name} {NumberBases.Format(value, entry.Base)}")));
        }

        if (bits)
        {
            io.Out.WriteLine(NumberBases.DrawBits(value));
        }
    }
}
