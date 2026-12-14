using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary><c>halcyon magic</c>: builds a magic square of any order from 3 to 31.</summary>
internal sealed class MagicSubcommand : OptionsSubcommand<int>
{
    private const string Order = "--order";

    /// <inheritdoc />
    public override string Name => "magic";

    /// <inheritdoc />
    public override string Summary => "Build a magic square: every row, column and diagonal adds up to the same number.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon magic [{Order} <n>]   (n from {MagicSquare.LeastOrder} to {MagicSquare.MostOrder}, default 3)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Order];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out int options, out string? problem) =>
        parsed.TryGetBoundedNumber(Order, MagicSquare.LeastOrder, MagicSquare.MostOrder, 3, out options, out problem);

    /// <inheritdoc />
    protected override ExitCode Execute(int options, SubcommandIo io)
    {
        foreach (var line in MagicSquare.Render(MagicSquare.Build(options)))
        {
            io.Out.WriteLine(line);
        }

        io.Out.WriteLine($"every row, column and diagonal adds up to {MagicSquare.Constant(options)}");
        return ExitCode.Success;
    }
}
