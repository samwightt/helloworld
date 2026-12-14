using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Huffman;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>
/// <c>halcyon huffman</c>: builds the Huffman code for a file or standard input and shows the table of characters, counts and bit strings
/// with the size it saves, optionally with the encoded bits.
/// </summary>
internal sealed class HuffmanSubcommand : TextInputSubcommand<bool>
{
    private const string Bits = "--bits";

    /// <inheritdoc />
    public override string Name => "huffman";

    /// <inheritdoc />
    public override string Summary => "Build the Huffman code for a text: the bit-string table, the size saved, optionally the bits.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon huffman [<file> | -] [{Bits}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Bits];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out bool options, out string? problem)
    {
        problem = null;
        options = parsed.Has(Bits);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(bool options, string text, SubcommandIo io)
    {
        var body = text.TrimEnd('\r', '\n');
        if (body.Length == 0)
        {
            io.Error.WriteLine("halcyon huffman: there is no text to build a code for.");
            return ExitCode.Failure;
        }

        var code = HuffmanCode.For(body);
        foreach (var (symbol, count, bits) in code.Table)
        {
            io.Out.WriteLine($"{Show(symbol),-6} {count,6} {bits}");
        }

        var original = (long)System.Text.Encoding.UTF8.GetByteCount(body) * 8;
        io.Out.WriteLine(string.Create(
            CultureInfo.InvariantCulture,
            $"{original} bits as UTF-8 -> {code.EncodedLength} bits ({100.0 * code.EncodedLength / original:0.#}%); entropy limit {code.Entropy:0.#} bits"));
        if (options)
        {
            io.Out.WriteLine(code.Encode(body));
        }

        return ExitCode.Success;
    }

    private static string Show(char symbol) => symbol switch
    {
        ' ' => "' '",
        '\n' => "\\n",
        '\r' => "\\r",
        '\t' => "\\t",
        _ when char.IsControl(symbol) => $"\\u{(int)symbol:x4}",
        _ => symbol.ToString(),
    };
}
