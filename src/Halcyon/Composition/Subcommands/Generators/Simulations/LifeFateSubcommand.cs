using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon life-fate</c>: runs a Game of Life pattern until it dies out or repeats and reports which, and when.</summary>
internal sealed class LifeFateSubcommand : TextInputSubcommand<int>
{
    private const string Limit = "--limit";

    /// <inheritdoc />
    public override string Name => "life-fate";

    /// <inheritdoc />
    public override string Summary => "Report whether a Game of Life pattern dies out, settles or oscillates, and when.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon life-fate [<pattern-file> | -] [{Limit} <generations>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Limit];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out int options, out string? problem) =>
        parsed.TryGetBoundedNumber(Limit, 0, 5000, 500, out options, out problem);

    /// <inheritdoc />
    protected override ExitCode Execute(int limit, string text, SubcommandIo io)
    {
        LifeFate fate;
        try
        {
            fate = LifeFateFinder.Find(Life.Parse(text), limit);
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }

        io.Out.WriteLine(fate.Describe());
        return fate.Outcome == LifeOutcome.Undecided ? ExitCode.Failure : ExitCode.Success;
    }
}
