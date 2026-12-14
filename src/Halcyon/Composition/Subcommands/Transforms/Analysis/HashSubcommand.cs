using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Lines;
using Halcyon.Domain.Text.Hashing;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon hash</c>: prints a digest (SHA-256 by default) of a file or standard input, or of each line on its own.
/// </summary>
internal sealed class HashSubcommand : TextInputSubcommand<(HashKind Kind, bool PerLine, bool Upper)>
{
    private const string Algorithm = "--algorithm";
    private const string PerLine = "--per-line";
    private const string Upper = "--upper";

    private static readonly NamedChoices<HashKind> Algorithms =
        new("algorithm", ("sha256", HashKind.Sha256), ("sha512", HashKind.Sha512), ("sha1", HashKind.Sha1), ("md5", HashKind.Md5));

    /// <inheritdoc />
    public override string Name => "hash";

    /// <inheritdoc />
    public override string Summary => "Print a SHA-256 (or SHA-512, SHA-1, MD5) digest of a text, or of each line.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon hash [<file> | -] [{Algorithm} {Algorithms.Usage}] [{PerLine}] [{Upper}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Algorithm];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [PerLine, Upper];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (HashKind Kind, bool PerLine, bool Upper) options, out string? problem)
    {
        options = default;
        if (!Algorithms.TryResolve(parsed, Algorithm, HashKind.Sha256, out var kind, out problem))
        {
            return false;
        }

        options = (kind, parsed.Has(PerLine), parsed.Has(Upper));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((HashKind Kind, bool PerLine, bool Upper) options, string text, SubcommandIo io)
    {
        if (!options.PerLine)
        {
            io.Out.WriteLine(TextHasher.Hash(text, options.Kind, options.Upper));
            return ExitCode.Success;
        }

        foreach (var line in LineSplitter.Split(text))
        {
            io.Out.WriteLine($"{TextHasher.Hash(line, options.Kind, options.Upper)}  {line}");
        }

        return ExitCode.Success;
    }
}
