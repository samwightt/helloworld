using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands.Generators;

/// <summary>
/// <c>halcyon pascal</c>: draws Pascal's triangle, or with <c>--mod</c> the pattern of its entries that are not divisible by a number
/// (the Sierpinski triangle for 2).
/// </summary>
internal sealed class PascalSubcommand : ISubcommand
{
    private const string Rows = "--rows";
    private const string Mod = "--mod";

    /// <inheritdoc />
    public string Name => "pascal";

    /// <inheritdoc />
    public string Summary => "Draw Pascal's triangle, or with --mod 2 the Sierpinski triangle.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon pascal [{Rows} <n>] [{Mod} <m>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Rows, Mod], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        if (!parsed.TryGetNumber(Mod, out var modulus, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var most = modulus is null ? PascalTriangle.MostNumberRows : PascalTriangle.MostPatternRows;
        if (!parsed.TryGetBoundedNumber(Rows, 1, most, modulus is null ? 8 : 32, out var rows, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        try
        {
            io.Out.WriteLine(PascalTriangle.Render(rows, modulus));
            return ExitCode.Success;
        }
        catch (ArgumentOutOfRangeException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
