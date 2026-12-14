using System.Numerics;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Generators.Utilities;

/// <summary><c>halcyon base</c>: converts whole numbers between bases 2 to 36 and can draw their bits.</summary>
internal sealed class BaseSubcommand : ISubcommand
{
    private const string From = "--from";
    private const string To = "--to";
    private const string Bits = "--bits";

    private static readonly (string Name, int Base)[] Table = [("binary", 2), ("octal", 8), ("decimal", 10), ("hex", 16)];

    /// <inheritdoc />
    public string Name => "base";

    /// <inheritdoc />
    public string Summary => "Convert whole numbers between bases 2 to 36 and draw their bits.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon base <number>... [{From} <base>] [{To} <base>] [{Bits}]   (0x, 0b and 0o prefixes are understood)";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [From, To], [Bits], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "Give at least one number to convert.");
        }

        if (!parsed.TryGetBoundedNumber(From, NumberBases.LeastBase, NumberBases.MostBase, 0, out var from, out problem)
            || !parsed.TryGetBoundedNumber(To, NumberBases.LeastBase, NumberBases.MostBase, 0, out var to, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var values = new List<BigInteger>();
        foreach (var text in parsed.Positionals)
        {
            try
            {
                values.Add(NumberBases.Parse(text, parsed.TryGet(From, out _) ? from : null));
            }
            catch (FormatException failure)
            {
                return SubcommandCatalog.Refuse(this, io, $"'{text}': {failure.Message}");
            }
        }

        foreach (var value in values)
        {
            Print(value, parsed.TryGet(To, out _) ? to : null, parsed.Has(Bits), io);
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
