using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Ciphers;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>
/// <c>halcyon crack</c>: breaks a shift (Caesar) or Vigenère cipher on English text without the key, by letter-frequency analysis, and prints
/// the key found and the decoded text.
/// </summary>
internal sealed class CrackSubcommand : TextInputSubcommand<(string Method, int MaxKey, int Top)>
{
    private const string Method = "--method";
    private const string MaxKey = "--max-key";
    private const string Top = "--top";

    private static readonly NamedChoices<string> Methods = NamedChoices.Of("method", "shift", "vigenere");

    /// <inheritdoc />
    public override string Name => "crack";

    /// <inheritdoc />
    public override string Summary => "Break a Caesar or Vigenère cipher on English text without the key.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon crack [<file> | -] [{Method} {Methods.Usage}] [{MaxKey} <n>] [{Top} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Method, MaxKey, Top];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string Method, int MaxKey, int Top) options, out string? problem)
    {
        options = default;
        if (!Methods.TryResolve(parsed, Method, "shift", out var method, out problem)
            || !parsed.TryGetBoundedNumber(MaxKey, 1, CipherBreaker.MaximumKeyLength, 12, out var maxKey, out problem)
            || !parsed.TryGetBoundedNumber(Top, 1, 26, 1, out var top, out problem))
        {
            return false;
        }

        options = (method, maxKey, top);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string Method, int MaxKey, int Top) options, string text, SubcommandIo io)
    {
        if (!text.Any(char.IsAsciiLetter))
        {
            io.Error.WriteLine("halcyon crack: there are no letters to analyse.");
            return ExitCode.Failure;
        }

        if (options.Method == "vigenere")
        {
            var key = CipherBreaker.FindVigenereKey(text, options.MaxKey);
            io.Out.WriteLine($"key: {key}");
            io.Out.Write(new VigenereCipher(key).Decode(text));
            return ExitCode.Success;
        }

        var ranked = CipherBreaker.RankShifts(text).Take(options.Top).ToArray();
        foreach (var (shift, _) in ranked)
        {
            var decoded = new ShiftCipher(shift).Decode(text);
            io.Out.WriteLine(options.Top == 1 ? $"shift: {shift}" : $"shift {shift}: {Preview(decoded)}");
            if (options.Top == 1)
            {
                io.Out.Write(decoded);
            }
        }

        return ExitCode.Success;
    }

    private static string Preview(string text)
    {
        var line = text.Split('\n')[0].TrimEnd('\r');
        return line.Length > 60 ? line[..60] + "..." : line;
    }
}
