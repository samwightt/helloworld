using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Ciphers;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary><c>halcyon cryptogram</c>: turns text into a substitution-cipher puzzle with a random (seeded) key, or applies a given key in either direction.</summary>
internal sealed class CryptogramSubcommand : TextInputSubcommand<(SubstitutionCipher? Cipher, string Key, bool ShowKey, bool Decode)>
{
    private const string Seed = "--seed";
    private const string Key = "--key";
    private const string ShowKey = "--show-key";
    private const string Decode = "--decode";

    /// <inheritdoc />
    public override string Name => "cryptogram";

    /// <inheritdoc />
    public override string Summary => "Make a substitution-cipher puzzle (a cryptogram) from text, or decode one with its key.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon cryptogram [<file> | -] [{Seed} <n>] [{Key} <26 letters>] [{ShowKey}] [{Decode}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Seed, Key];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [ShowKey, Decode];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (SubstitutionCipher? Cipher, string Key, bool ShowKey, bool Decode) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        if (parsed.Has(Decode) && !parsed.TryGet(Key, out _))
        {
            problem = $"{Decode} needs the {Key} the puzzle was made with.";
            return false;
        }

        try
        {
            var key = parsed.TryGet(Key, out var given) ? given : SubstitutionCipher.RandomKey(new Random(seed));
            options = (new SubstitutionCipher(key), key.ToUpperInvariant(), parsed.Has(ShowKey), parsed.Has(Decode));
            return true;
        }
        catch (ArgumentException failure)
        {
            problem = failure.Message.Split(" (Parameter")[0];
            return false;
        }
    }

    /// <inheritdoc />
    protected override ExitCode Execute((SubstitutionCipher? Cipher, string Key, bool ShowKey, bool Decode) options, string text, SubcommandIo io)
    {
        io.Out.Write(options.Decode ? options.Cipher!.Decode(text) : options.Cipher!.Encode(text));
        if (options.ShowKey)
        {
            io.Error.WriteLine($"key: {options.Key}");
        }

        return ExitCode.Success;
    }
}
