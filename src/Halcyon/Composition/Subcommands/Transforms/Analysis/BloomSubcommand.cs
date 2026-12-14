using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Analysis;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon bloom</c>: pours the words of a file or standard input into a Bloom filter, draws its bits and answers membership queries.
/// </summary>
internal sealed class BloomSubcommand : TextInputSubcommand<(int Bits, int Hashes, IReadOnlyList<string> Queries)>
{
    private const string Bits = "--bits";
    private const string Hashes = "--hashes";
    private const string Query = "--query";
    private const int RowWidth = 64;

    /// <inheritdoc />
    public override string Name => "bloom";

    /// <inheritdoc />
    public override string Summary => "Pour words into a Bloom filter, see its bits, and ask what it might contain.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon bloom [<file> | -] [{Bits} <m>] [{Hashes} <k>] [{Query} <word>]...   (default 256 bits, 3 hashes; words are compared ignoring case)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Bits, Hashes];

    /// <inheritdoc />
    protected override IReadOnlyList<string> RepeatableOptions => [Query];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Bits, int Hashes, IReadOnlyList<string> Queries) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Bits, 1, BloomFilter.MostBits, 256, out var bits, out problem)
            || !parsed.TryGetBoundedNumber(Hashes, 1, BloomFilter.MostHashes, 3, out var hashes, out problem))
        {
            return false;
        }

        options = (bits, hashes, [.. parsed.GetAll(Query)]);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Bits, int Hashes, IReadOnlyList<string> Queries) options, string text, SubcommandIo io)
    {
        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Select(word => word.ToLowerInvariant()).Distinct().ToList();
        var filter = new BloomFilter(options.Bits, options.Hashes);
        words.ForEach(filter.Add);
        io.Out.WriteLine($"{words.Count} distinct {(words.Count == 1 ? "word" : "words")} in {options.Bits} bits with {options.Hashes} {(options.Hashes == 1 ? "hash" : "hashes")}");
        foreach (var row in filter.Render(RowWidth))
        {
            io.Out.WriteLine(row);
        }

        var set = filter.BitsSet;
        io.Out.WriteLine($"{set} of {options.Bits} bits set ({(100.0 * set / options.Bits).ToString("0.#", CultureInfo.InvariantCulture)}%)");
        io.Out.WriteLine($"chance a word never added looks present: {(100 * BloomFilter.FalsePositiveRate(options.Bits, options.Hashes, words.Count)).ToString("0.##", CultureInfo.InvariantCulture)}%");
        foreach (var query in options.Queries)
        {
            io.Out.WriteLine($"{query}: {(filter.MightContain(query.ToLowerInvariant()) ? "probably present" : "definitely absent")}");
        }

        return ExitCode.Success;
    }
}
