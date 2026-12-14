using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Similarity;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon lcs</c>: finds the longest common subsequence of two texts and marks which characters belong to it.</summary>
internal sealed class LcsSubcommand : ISubcommand
{
    private const string IgnoreCase = "--ignore-case";

    /// <inheritdoc />
    public string Name => "lcs";

    /// <inheritdoc />
    public string Summary => "Find the longest common subsequence of two texts and mark it in both.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon lcs <text> <text> [{IgnoreCase}]   (at most {LongestCommonSubsequence.MostLength} characters each)";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [], [IgnoreCase], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 2)
        {
            return SubcommandCatalog.Refuse(this, io, "Give exactly two texts.");
        }

        var (first, second) = (parsed.Positionals[0], parsed.Positionals[1]);
        if (first.Length > LongestCommonSubsequence.MostLength || second.Length > LongestCommonSubsequence.MostLength)
        {
            return SubcommandCatalog.Refuse(this, io, $"Each text may be at most {LongestCommonSubsequence.MostLength} characters.");
        }

        var found = LongestCommonSubsequence.Find(first, second, parsed.Has(IgnoreCase));
        if (found.Text.Length == 0)
        {
            io.Out.WriteLine("no common subsequence");
            return ExitCode.Success;
        }

        io.Out.WriteLine($"{found.Text} ({found.Text.Length} characters)");
        Mark(first, found.FirstIndexes, io);
        Mark(second, found.SecondIndexes, io);
        return ExitCode.Success;
    }

    private static void Mark(string text, IReadOnlyList<int> kept, SubcommandIo io)
    {
        io.Out.WriteLine(text);
        io.Out.WriteLine(new string([.. Enumerable.Range(0, text.Length).Select(index => kept.Contains(index) ? '^' : ' ')]).TrimEnd());
    }
}
