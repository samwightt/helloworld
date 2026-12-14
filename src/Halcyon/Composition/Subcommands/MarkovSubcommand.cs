using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// <c>halcyon markov</c>: learns from sample text (a file, or standard input) and writes new text in its style, seeded so the same
/// seed gives the same text, optionally wrapped to a width.
/// </summary>
internal sealed class MarkovSubcommand : ISubcommand
{
    private const string Words = "--words";
    private const string Order = "--order";
    private const string Seed = "--seed";
    private const string Wrap = "--wrap";

    private static readonly string[] ValueOptions = [Words, Order, Seed, Wrap];

    /// <inheritdoc />
    public string Name => "markov";

    /// <inheritdoc />
    public string Summary => "Learn from sample text (a file or standard input) and write new text in its style.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon markov [<file> | -] [{Words} <n>] [{Order} <n>] [{Seed} <n>] [{Wrap} <width>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, ValueOptions, [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Words, 1, MarkovChain.MostWords, 50, out var count, out problem)
            || !parsed.TryGetBoundedNumber(Order, 1, MarkovChain.MostOrder, 2, out var order, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem)
            || !parsed.TryGetBoundedNumber(Wrap, TextWrapper.LeastWidth, TextWrapper.MostWidth, 0, out var width, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals.Count == 0 ? "-" : parsed.Positionals[0];
        string corpus;
        try
        {
            using var reader = source == "-" ? null : io.Context.OpenInputFile(source);
            corpus = (reader ?? io.Context.Input).ReadToEnd();
        }
        catch (Exception failure) when (failure is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {
            io.Error.WriteLine($"halcyon markov: cannot read '{source}': {failure.Message}");
            return ExitCode.Failure;
        }

        MarkovChain chain;
        try
        {
            chain = MarkovChain.Learn(corpus, order);
        }
        catch (ArgumentException failure)
        {
            io.Error.WriteLine($"halcyon markov: {failure.Message.Split(" (Parameter")[0]}");
            return ExitCode.Failure;
        }

        var text = chain.Generate(count, seed);
        io.Out.WriteLine(width > 0 ? TextWrapper.Wrap(text, width) : text);
        return ExitCode.Success;
    }
}
