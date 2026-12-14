using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Barcodes;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary><c>halcyon barcode-read</c>: reads the text back out of a Code 39 barcode drawn by <c>halcyon barcode</c> (or by hand).</summary>
internal sealed class BarcodeReadSubcommand : PlainTextSubcommand
{
    /// <inheritdoc />
    public override string Name => "barcode-read";

    /// <inheritdoc />
    public override string Summary => "Read the text back out of a drawn Code 39 barcode.";

    /// <inheritdoc />
    public override string Usage => "Usage: halcyon barcode-read [<file> | -]   (any non-space character is a bar)";

    /// <inheritdoc />
    protected override ExitCode Execute(string text, SubcommandIo io)
    {
        try
        {
            io.Out.WriteLine(Code39Reader.Read(text));
            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
