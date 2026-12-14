using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Elections;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon match</c>: pairs two groups by their ranked preferences so that no two people would both prefer each other to their partners (the stable marriage problem).</summary>
internal sealed class MatchSubcommand : TextInputSubcommand<(bool SecondProposes, bool Check)>
{
    private const string SecondProposes = "--second-proposes";
    private const string Check = "--check";

    /// <inheritdoc />
    public override string Name => "match";

    /// <inheritdoc />
    public override string Summary => "Pair two groups by ranked preferences so no two would rather be together (stable marriage).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon match [<file> | -] [{SecondProposes}] [{Check}]   (two blocks of 'name: choice > choice' lines separated by a blank line)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [SecondProposes, Check];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool SecondProposes, bool Check) options, out string? problem)
    {
        options = (parsed.Has(SecondProposes), parsed.Has(Check));
        problem = null;
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool SecondProposes, bool Check) options, string text, SubcommandIo io)
    {
        try
        {
            var problem = StableMatching.Parse(text);
            var pairs = problem.Solve(options.SecondProposes);
            var width = pairs.Max(pair => pair.First.Length);
            foreach (var pair in pairs)
            {
                io.Out.WriteLine($"{pair.First.PadRight(width)} - {pair.Second} (choice {pair.FirstRank} of theirs, choice {pair.SecondRank} of {pair.Second}'s)");
            }

            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"average rank: first group {pairs.Average(pair => pair.FirstRank):0.##}, second group {pairs.Average(pair => pair.SecondRank):0.##}; {(options.SecondProposes ? "second" : "first")} group proposed"));
            if (options.Check)
            {
                var blocking = problem.BlockingPairs(pairs);
                io.Out.WriteLine(blocking.Count == 0 ? "stable: no pair would both prefer each other" : $"unstable: {string.Join(", ", blocking.Select(pair => $"{pair.First}+{pair.Second}"))}");
            }

            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }
    }
}
