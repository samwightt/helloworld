using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Puzzles;

namespace Halcyon.Composition.Subcommands.Generators.Puzzles;

/// <summary>
/// <c>halcyon wordsearch</c>: hides the given words in a seeded letter grid and prints the puzzle, its word list and optionally the answer key.
/// </summary>
internal sealed class WordsearchSubcommand : ISubcommand
{
    private const string Size = "--size";
    private const string Seed = "--seed";
    private const string Answers = "--answers";

    /// <inheritdoc />
    public string Name => "wordsearch";

    /// <inheritdoc />
    public string Summary => "Hide words in a letter grid and print the word-search puzzle (and optionally its answers).";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon wordsearch <word>... [{Size} <n>] [{Seed} <n>] [{Answers}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Size, Seed], [Answers], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var longest = parsed.Positionals.Select(word => word.Length).DefaultIfEmpty(0).Max();
        var fallback = Math.Clamp(Math.Max(10, longest + 2), WordSearch.LeastSize, WordSearch.MostSize);
        if (!parsed.TryGetBoundedNumber(Size, WordSearch.LeastSize, WordSearch.MostSize, fallback, out var size, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        WordSearch puzzle;
        try
        {
            puzzle = WordSearch.Create(parsed.Positionals, size, new Random(seed));
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
        catch (InvalidOperationException failure)
        {
            io.Error.WriteLine($"halcyon wordsearch: {failure.Message}");
            return ExitCode.Failure;
        }

        io.Out.WriteLine(puzzle.Render(answersOnly: false));
        io.Out.WriteLine();
        io.Out.WriteLine("Words: " + string.Join(", ", puzzle.Words));
        if (parsed.Has(Answers))
        {
            io.Out.WriteLine();
            io.Out.WriteLine(puzzle.Render(answersOnly: true));
        }

        return ExitCode.Success;
    }
}
