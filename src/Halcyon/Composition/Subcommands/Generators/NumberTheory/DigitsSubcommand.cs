using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon digits</c>: prints the decimals of pi, e, the square root of two or the golden ratio, and finds digit strings in them.</summary>
internal sealed class DigitsSubcommand : ISubcommand
{
    private const string Count = "--count";
    private const string Group = "--group";
    private const string Find = "--find";

    /// <inheritdoc />
    public string Name => "digits";

    /// <inheritdoc />
    public string Summary => "Print digits of pi, e, sqrt2 or phi, grouped, and find a number inside them.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon digits <{string.Join('|', ConstantDigits.Names)}> [{Count} <n>] [{Group} <n>] [{Find} <digits>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Count, Group, Find], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 1 || !ConstantDigits.Names.Contains(parsed.Positionals[0]))
        {
            return SubcommandCatalog.Refuse(this, io, $"Name one constant: {string.Join(", ", ConstantDigits.Names)}.");
        }

        if (!parsed.TryGetBoundedNumber(Count, 1, ConstantDigits.MostDecimals, 50, out var count, out problem)
            || !parsed.TryGetBoundedNumber(Group, 0, 100, 10, out var group, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var needle = parsed.TryGet(Find, out var pattern) ? pattern : null;
        if (needle is not null && (needle.Length == 0 || !needle.All(char.IsAsciiDigit)))
        {
            return SubcommandCatalog.Refuse(this, io, $"{Find} needs one or more digits.");
        }

        var name = parsed.Positionals[0];
        var decimals = ConstantDigits.Decimals(name, count);
        io.Out.WriteLine($"{ConstantDigits.IntegerPart(name)}.{ConstantDigits.Group(decimals, group)}");
        if (needle is not null)
        {
            var position = ConstantDigits.Find(decimals, needle);
            io.Out.WriteLine(position is { } at
                ? $"{needle} first appears at decimal {at}."
                : $"{needle} does not appear in the first {count} decimals.");
        }

        return ExitCode.Success;
    }
}
