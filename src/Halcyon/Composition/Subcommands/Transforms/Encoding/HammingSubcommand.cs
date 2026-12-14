using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Compression;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>
/// <c>halcyon hamming</c>: encodes text with the Hamming(7,4) error-correcting code (optionally damaging it), or decodes and repairs it.
/// </summary>
internal sealed class HammingSubcommand : TextInputSubcommand<(bool Decode, int Damage, int Seed)>
{
    private const string Decode = "--decode";
    private const string Damage = "--damage";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "hamming";

    /// <inheritdoc />
    public override string Summary => "Encode text with the Hamming(7,4) error-correcting code, damage it, and watch it repair itself.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon hamming [<file> | -] [{Damage} <words> [{Seed} <n>] | {Decode}]   (writes 7-bit words; {Decode} repairs one wrong bit per word)";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Damage, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Decode];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (bool Decode, int Damage, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Damage, 0, 1_000_000, 0, out var damage, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        if (parsed.Has(Decode) && (parsed.TryGet(Damage, out _) || parsed.TryGet(Seed, out _)))
        {
            problem = $"{Decode} cannot be combined with {Damage} or {Seed}.";
            return false;
        }

        options = (parsed.Has(Decode), damage, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((bool Decode, int Damage, int Seed) options, string text, SubcommandIo io)
    {
        try
        {
            return options.Decode ? RunDecode(text, io) : RunEncode(text.TrimEnd('\r', '\n'), options, io);
        }
        catch (Exception exception) when (exception is ArgumentException or FormatException)
        {
            return SubcommandCatalog.Refuse(this, io, exception);
        }
    }

    private static ExitCode RunEncode(string text, (bool Decode, int Damage, int Seed) options, SubcommandIo io)
    {
        var words = HammingCode.Encode(System.Text.Encoding.UTF8.GetBytes(text));
        if (options.Damage > 0)
        {
            words = HammingCode.Damage(words, options.Damage, new Random(options.Seed));
        }

        io.Out.WriteLine(string.Join(' ', words));
        return ExitCode.Success;
    }

    private static ExitCode RunDecode(string text, SubcommandIo io)
    {
        var (data, repaired) = HammingCode.Decode(text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        io.Out.WriteLine(System.Text.Encoding.UTF8.GetString(data));
        io.Error.WriteLine($"repaired {repaired} {(repaired == 1 ? "word" : "words")}");
        return ExitCode.Success;
    }
}
