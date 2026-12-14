using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Elections;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon elect</c>: counts ranked ballots (<c>A &gt; B &gt; C</c>, one per line) by plurality, Borda count, instant runoff or Condorcet
/// pairwise comparison, and reports the count and the winner.
/// </summary>
internal sealed class ElectSubcommand : TextInputSubcommand<Func<BallotBox, ElectionResult>>
{
    private const string Method = "--method";

    private static readonly NamedChoices<Func<BallotBox, ElectionResult>> Methods = new(
        "method",
        ("irv", box => box.InstantRunoff()), ("plurality", box => box.Plurality()), ("borda", box => box.Borda()), ("condorcet", box => box.Condorcet()));

    /// <inheritdoc />
    public override string Name => "elect";

    /// <inheritdoc />
    public override string Summary => "Count ranked ballots by instant runoff, plurality, Borda or Condorcet.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon elect [<file> | -] [{Method} {Methods.Usage}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Method];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out Func<BallotBox, ElectionResult> options, out string? problem)
    {
        options = default!;
        if (!Methods.TryResolve(parsed, Method, box => box.InstantRunoff(), out var method, out problem))
        {
            return false;
        }

        options = method;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(Func<BallotBox, ElectionResult> options, string text, SubcommandIo io)
    {
        BallotBox box;
        try
        {
            box = BallotBox.Parse(text);
        }
        catch (FormatException failure)
        {
            io.Error.WriteLine($"halcyon elect: {failure.Message}");
            return ExitCode.Failure;
        }

        var result = options(box);
        io.Out.WriteLine($"{box.Count} ballots, {box.Candidates.Count} candidates");
        foreach (var line in result.Report)
        {
            io.Out.WriteLine(line);
        }

        return result.Winner is null ? ExitCode.Failure : ExitCode.Success;
    }
}
