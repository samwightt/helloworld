using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary>
/// <c>halcyon pascal</c>: draws Pascal's triangle, or with <c>--mod</c> the pattern of its entries that are not divisible by a number
/// (the Sierpinski triangle for 2).
/// </summary>
internal sealed class PascalSubcommand : OptionsSubcommand<(int Rows, int? Modulus)>
{
    private const string Rows = "--rows";
    private const string Mod = "--mod";

    /// <inheritdoc />
    public override string Name => "pascal";

    /// <inheritdoc />
    public override string Summary => "Draw Pascal's triangle, or with --mod 2 the Sierpinski triangle.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon pascal [{Rows} <n>] [{Mod} <m>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Rows, Mod];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Rows, int? Modulus) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetNumber(Mod, out var modulus, out problem))
        {
            return false;
        }

        var most = modulus is null ? PascalTriangle.MostNumberRows : PascalTriangle.MostPatternRows;
        if (!parsed.TryGetBoundedNumber(Rows, 1, most, modulus is null ? 8 : 32, out var rows, out problem))
        {
            return false;
        }

        options = (rows, modulus);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Rows, int? Modulus) options, SubcommandIo io)
    {
        try
        {
            io.Out.WriteLine(PascalTriangle.Render(options.Rows, options.Modulus));
            return ExitCode.Success;
        }
        catch (ArgumentOutOfRangeException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
