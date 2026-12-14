using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Lines;
using Halcyon.Domain.Text.Hashing;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>
/// <c>halcyon hash</c>: prints a digest (SHA-256 by default) of a file or standard input, or of each line on its own.
/// </summary>
internal sealed class HashSubcommand : ISubcommand
{
    private const string Algorithm = "--algorithm";
    private const string PerLine = "--per-line";
    private const string Upper = "--upper";

    private static readonly NamedChoices<HashKind> Algorithms =
        new("algorithm", ("sha256", HashKind.Sha256), ("sha512", HashKind.Sha512), ("sha1", HashKind.Sha1), ("md5", HashKind.Md5));

    /// <inheritdoc />
    public string Name => "hash";

    /// <inheritdoc />
    public string Summary => "Print a SHA-256 (or SHA-512, SHA-1, MD5) digest of a text, or of each line.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon hash [<file> | -] [{Algorithm} {Algorithms.Usage}] [{PerLine}] [{Upper}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Algorithm], [PerLine, Upper], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!Algorithms.TryResolve(parsed, Algorithm, HashKind.Sha256, out var kind, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        var upper = parsed.Has(Upper);
        if (parsed.Has(PerLine))
        {
            foreach (var line in LineSplitter.Split(text))
            {
                io.Out.WriteLine($"{TextHasher.Hash(line, kind, upper)}  {line}");
            }
        }
        else
        {
            io.Out.WriteLine(TextHasher.Hash(text, kind, upper));
        }

        return ExitCode.Success;
    }
}
