using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Digesting;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon digest</c>: summarises a file or standard input by keeping its most representative sentences.</summary>
internal sealed class DigestSubcommand : TextInputSubcommand<(int Sentences, bool Lines)>
{
    private const string Sentences = "--sentences";
    private const string Lines = "--lines";

    /// <inheritdoc />
    public override string Name => "digest";

    /// <inheritdoc />
    public override string Summary => "Summarise a text by keeping its most representative sentences.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon digest [<file> | -] [{Sentences} <n>] [{Lines}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Sentences];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Lines];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Sentences, bool Lines) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Sentences, 1, 1000, 3, out var count, out problem))
        {
            return false;
        }

        options = (count, parsed.Has(Lines));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Sentences, bool Lines) options, string text, SubcommandIo io)
    {
        var kept = TextDigester.Digest(text, options.Sentences);
        if (options.Lines)
        {
            foreach (var sentence in kept)
            {
                io.Out.WriteLine(sentence);
            }
        }
        else if (kept.Count > 0)
        {
            io.Out.WriteLine(string.Join(' ', kept));
        }

        return ExitCode.Success;
    }
}
