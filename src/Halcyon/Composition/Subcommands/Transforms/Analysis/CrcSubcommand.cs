using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Lines;
using Halcyon.Domain.Text.Hashing;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon crc</c>: prints a cyclic redundancy check (CRC-32 by default) of a file or standard input, or of each line on its own.
/// </summary>
internal sealed class CrcSubcommand : TextInputSubcommand<(CrcModel Model, bool PerLine, bool Upper)>
{
    private const string Algorithm = "--algorithm";
    private const string PerLine = "--per-line";
    private const string Upper = "--upper";

    private static readonly NamedChoices<CrcModel> Algorithms = new(
        "algorithm",
        ("crc32", CrcModel.Crc32),
        ("crc32c", CrcModel.Crc32C),
        ("crc16-modbus", CrcModel.Crc16Modbus),
        ("crc16-xmodem", CrcModel.Crc16Xmodem),
        ("crc8", CrcModel.Crc8));

    /// <inheritdoc />
    public override string Name => "crc";

    /// <inheritdoc />
    public override string Summary => "Print a CRC-32 (or CRC-32C, CRC-16, CRC-8) checksum of a text, or of each line.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon crc [<file> | -] [{Algorithm} {Algorithms.Usage}] [{PerLine}] [{Upper}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Algorithm];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [PerLine, Upper];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (CrcModel Model, bool PerLine, bool Upper) options, out string? problem)
    {
        options = default;
        if (!Algorithms.TryResolve(parsed, Algorithm, CrcModel.Crc32, out var model, out problem))
        {
            return false;
        }

        options = (model, parsed.Has(PerLine), parsed.Has(Upper));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((CrcModel Model, bool PerLine, bool Upper) options, string text, SubcommandIo io)
    {
        string Checksum(string part) => options.Model.Format(options.Model.Compute(System.Text.Encoding.UTF8.GetBytes(part)), options.Upper);
        if (!options.PerLine)
        {
            io.Out.WriteLine(Checksum(text));
            return ExitCode.Success;
        }

        foreach (var line in LineSplitter.Split(text))
        {
            io.Out.WriteLine($"{Checksum(line)}  {line}");
        }

        return ExitCode.Success;
    }
}
