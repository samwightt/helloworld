using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Composition.Subcommands.Generators.Prose;

/// <summary>
/// <c>halcyon acrostic</c>: spells a word down the first letters of generated lines, with the words of each line taken from a Markov chain
/// of a sample text (a file, or standard input for <c>-</c>; a built-in sample when none is given).
/// </summary>
internal sealed class AcrosticSubcommand : ISubcommand
{
    private const string Words = "--words";
    private const string Order = "--order";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public string Name => "acrostic";

    /// <inheritdoc />
    public string Summary => "Spell a word down the first letters of generated lines.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon acrostic <word> [<sample-file> | -] [{Words} <per line>] [{Order} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Words, Order, Seed], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count is 0 or > 2)
        {
            return SubcommandCatalog.Refuse(this, io, "Give the word to spell and, optionally, a sample file (or - for standard input).");
        }

        if (!parsed.TryGetBoundedNumber(Words, 1, Acrostic.MostWordsPerLine, 5, out var wordsPerLine, out problem)
            || !parsed.TryGetBoundedNumber(Order, 1, MarkovChain.MostOrder, 1, out var order, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var sample = LoremIpsum.Words(600, 7);
        if (parsed.Positionals.Count == 2 && !SubcommandInput.TryRead(Name, io, parsed.Positionals[1], out sample))
        {
            return ExitCode.Failure;
        }

        try
        {
            foreach (var line in Acrostic.Write(parsed.Positionals[0], MarkovChain.Learn(sample, order), wordsPerLine, new Random(seed)))
            {
                io.Out.WriteLine(line);
            }

            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
