using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.RunLength;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>
/// <c>halcyon rle</c>: run-length encodes a file or standard input (<c>aaab</c> becomes <c>3ab</c>), or decodes it again with <c>--decode</c>.
/// </summary>
internal sealed class RleSubcommand : FlagTextSubcommand
{
    private const string Decode = "--decode";

    /// <inheritdoc />
    public override string Name => "rle";

    /// <inheritdoc />
    public override string Summary => "Run-length encode text (aaab becomes 3ab), or decode it again.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon rle [<file> | -] [{Decode}]";

    /// <inheritdoc />
    protected override string Flag => Decode;

    /// <inheritdoc />
    protected override ExitCode Execute(string text, bool decode, SubcommandIo io)
    {
        if (!decode)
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
