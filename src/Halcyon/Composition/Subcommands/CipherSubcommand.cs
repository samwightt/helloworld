using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Ciphers;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// <c>halcyon cipher</c>: encodes or decodes text with a simple cipher (caesar, rot13, atbash, vigenere, morse). The text is the arguments,
/// or standard input with <c>-</c>, so ciphers can sit in a pipeline after the generators.
/// </summary>
internal sealed class CipherSubcommand : ISubcommand
{
    private const string Shift = "--shift";
    private const string Key = "--key";
    private const string Decode = "--decode";

    /// <inheritdoc />
    public string Name => "cipher";

    /// <inheritdoc />
    public string Summary => $"Encode or decode text with a cipher: {string.Join(", ", CipherFactory.Methods)}.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon cipher <{string.Join("|", CipherFactory.Methods)}> (<text>... | -) [{Shift} <n>] [{Key} <word>] [{Decode}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Shift, Key], [Decode], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count < 2)
        {
            return SubcommandCatalog.Refuse(this, io, $"Give a method ({string.Join(", ", CipherFactory.Methods)}) and the text, or - to read it from standard input.");
        }

        var method = parsed.Positionals[0];
        if (!parsed.TryGetBoundedNumber(Shift, -1_000_000, 1_000_000, 3, out var shift, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        ITextCipher cipher;
        try
        {
            cipher = CipherFactory.Create(method, shift, parsed.TryGet(Key, out var key) ? key : null);
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }

        var text = parsed.Positionals is [_, "-"]
            ? io.Context.Input.ReadToEnd().TrimEnd('\r', '\n')
            : string.Join(' ', parsed.Positionals.Skip(1));

        try
        {
            io.Out.WriteLine(parsed.Has(Decode) ? cipher.Decode(text) : cipher.Encode(text));
            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }
}
