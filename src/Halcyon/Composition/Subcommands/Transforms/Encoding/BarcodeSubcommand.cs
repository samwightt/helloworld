using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Barcodes;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary><c>halcyon barcode</c>: draws text as a Code 39 barcode in text characters.</summary>
internal sealed class BarcodeSubcommand : ISubcommand
{
    private const string Height = "--height";
    private const string Scale = "--scale";
    private const string Ascii = "--ascii";
    private const string Label = "--label";

    /// <inheritdoc />
    public string Name => "barcode";

    /// <inheritdoc />
    public string Summary => "Draw text as a Code 39 barcode.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon barcode <text> [{Height} <lines>] [{Scale} <columns>] [{Ascii}] [{Label}]   (digits, letters and - . space $ / + %)";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Height, Scale], [Ascii, Label], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 1)
        {
            return SubcommandCatalog.Refuse(this, io, "Give the text to encode as one argument.");
        }

        if (!parsed.TryGetBoundedNumber(Height, 1, 50, 5, out var height, out problem)
            || !parsed.TryGetBoundedNumber(Scale, 1, 4, 1, out var scale, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        try
        {
            var text = parsed.Positionals[0];
            foreach (var line in Code39.Render(text, scale, height, parsed.Has(Ascii) ? '#' : '█'))
            {
                io.Out.WriteLine(line);
            }

            if (parsed.Has(Label))
            {
                io.Out.WriteLine("  " + text.ToUpperInvariant());
            }

            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
