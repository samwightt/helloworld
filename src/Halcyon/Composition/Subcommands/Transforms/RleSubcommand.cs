using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.RunLength;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>
/// <c>halcyon rle</c>: run-length encodes a file or standard input (<c>aaab</c> becomes <c>3ab</c>), or decodes it again with <c>--decode</c>.
/// </summary>
internal sealed class RleSubcommand : ISubcommand
{
    private const string Decode = "--decode";

    /// <inheritdoc />
    public string Name => "rle";

    /// <inheritdoc />
    public string Summary => "Run-length encode text (aaab becomes 3ab), or decode it again.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon rle [<file> | -] [{Decode}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [], [Decode], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        if (!parsed.Has(Decode))
        {
            io.Out.WriteLine(RunLengthCodec.Encode(text));
            return ExitCode.Success;
        }

        try
        {
            io.Out.Write(RunLengthCodec.Decode(text.TrimEnd('\r', '\n')));
        }
        catch (FormatException exception)
        {
            return SubcommandCatalog.Refuse(this, io, exception);
        }

        return ExitCode.Success;
    }
}
