using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Trees;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon trie</c>: builds a prefix tree from the words of a file or standard input, then draws it or lists the words under a prefix.
/// </summary>
internal sealed class TrieSubcommand : TextInputSubcommand<(string? Prefix, int Limit, bool Ascii)>
{
    private const string Complete = "--complete";
    private const string Limit = "--limit";
    private const string Ascii = "--ascii";

    /// <inheritdoc />
    public override string Name => "trie";

    /// <inheritdoc />
    public override string Summary => "Build a prefix tree of words, draw it, or autocomplete a prefix.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon trie [<file> | -] [{Complete} <prefix> [{Limit} <n>]] [{Ascii}]   (words are split on whitespace and lower-cased)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Complete, Limit];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Ascii];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string? Prefix, int Limit, bool Ascii) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Limit, 1, 10_000, 20, out var limit, out problem))
        {
            return false;
        }

        if (parsed.TryGet(Limit, out _) && !parsed.TryGet(Complete, out _))
        {
            problem = $"{Limit} only applies with {Complete}.";
            return false;
        }

        options = (parsed.TryGet(Complete, out var prefix) ? prefix.ToLowerInvariant() : null, limit, parsed.Has(Ascii));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string? Prefix, int Limit, bool Ascii) options, string text, SubcommandIo io)
    {
        var trie = new Trie();
        try
        {
            foreach (var word in text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries))
            {
                trie.Insert(word.ToLowerInvariant());
            }
        }
        catch (ArgumentException exception)
        {
            return SubcommandCatalog.Refuse(this, io, exception);
        }

        if (trie.WordCount == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "Give some words to build the trie from.");
        }

        if (options.Prefix is { } prefix)
        {
            var matches = trie.Complete(prefix).ToList();
            io.Out.WriteLine($"{matches.Count} {(matches.Count == 1 ? "word" : "words")} start with '{prefix}'");
            foreach (var word in matches.Take(options.Limit))
            {
                io.Out.WriteLine($"  {word}");
            }

            if (matches.Count > options.Limit)
            {
                io.Out.WriteLine($"  … and {matches.Count - options.Limit} more");
            }

            return ExitCode.Success;
        }

        io.Out.WriteLine($"{trie.WordCount} {(trie.WordCount == 1 ? "word" : "words")} in {trie.NodeCount} {(trie.NodeCount == 1 ? "node" : "nodes")} ({(options.Ascii ? "*" : "•")} marks the end of a word)");
        foreach (var line in trie.Render(options.Ascii))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
