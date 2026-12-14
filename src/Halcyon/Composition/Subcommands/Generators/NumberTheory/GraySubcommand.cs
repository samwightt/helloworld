using System.Globalization;
using System.Numerics;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon gray</c>: converts numbers to and from Gray code and lists Gray code tables.</summary>
internal sealed class GraySubcommand : OperandsSubcommand<(bool Decode, bool Table), BigInteger>
{
    private const string Decode = "--decode";
    private const string Table = "--table";

    /// <inheritdoc />
    public override string Name => "gray";

    /// <inheritdoc />
    public override string Summary => "Convert numbers to and from Gray code, or list a Gray code table.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon gray <number>... [{Decode}]   or   halcyon gray <bits>... {Table}   (bits 1 to {GrayCode.MostTableBits})";

    /// <inheritdoc />
    protected override string MissingOperands => $"Give at least one whole number (or, with {Table}, a bit width).";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Decode, Table];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool Decode, bool Table) options, out string? problem)
    {
        options = (parsed.Has(Decode), parsed.Has(Table));
        problem = options.Decode && options.Table ? $"{Decode} and {Table} cannot be used together." : null;
        return problem is null;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, (bool Decode, bool Table) options, out BigInteger operand, out string? problem)
    {
        problem = null;
        if (!BigInteger.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand))
        {
            problem = $"'{text}' is not a non-negative whole number.";
        }
        else if (options.Table && (operand < 1 || operand > GrayCode.MostTableBits))
        {
            problem = $"{text} is not a bit width from 1 to {GrayCode.MostTableBits}.";
        }

        return problem is null;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool Decode, bool Table) options, IReadOnlyList<BigInteger> operands, SubcommandIo io)
    {
        foreach (var operand in operands)
        {
            if (options.Table)
            {
                WriteTable((int)operand, io);
            }
            else if (options.Decode)
            {
                var number = GrayCode.Decode(operand);
                io.Out.WriteLine($"{operand}: gray {GrayCode.Binary(operand, 1)} → binary {GrayCode.Binary(number, 1)} ({number})");
            }
            else
            {
                var gray = GrayCode.Encode(operand);
                io.Out.WriteLine($"{operand}: binary {GrayCode.Binary(operand, 1)} → gray {GrayCode.Binary(gray, 1)} ({gray})");
            }
        }

        return ExitCode.Success;
    }

    private static void WriteTable(int bits, SubcommandIo io)
    {
        var table = GrayCode.Table(bits);
        var width = table.Count.ToString(CultureInfo.InvariantCulture).Length;
        for (var index = 0; index < table.Count; index++)
        {
            io.Out.WriteLine($"{index.ToString(CultureInfo.InvariantCulture).PadLeft(width)}  {GrayCode.Binary(index, bits)}  {GrayCode.Binary(table[index], bits)}");
        }
    }
}
