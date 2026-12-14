using System.Globalization;
using System.Numerics;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation.NumberTheory;

namespace Halcyon.Composition.Subcommands.Generators.NumberTheory;

/// <summary><c>halcyon rsa</c>: builds a toy RSA key pair from two primes and can encrypt or decrypt a number with it.</summary>
internal sealed class RsaSubcommand : OperandsSubcommand<RsaSubcommand.RsaOptions, long>
{
    private const string Exponent = "--exponent";
    private const string Encrypt = "--encrypt";
    private const string Decrypt = "--decrypt";

    /// <summary>The validated options of <c>halcyon rsa</c>.</summary>
    /// <param name="Exponent">The public exponent asked for, or <see langword="null" /> for the default.</param>
    /// <param name="Encrypt">A number to encrypt, or <see langword="null" />.</param>
    /// <param name="Decrypt">A number to decrypt, or <see langword="null" />.</param>
    internal sealed record RsaOptions(long? Exponent, BigInteger? Encrypt, BigInteger? Decrypt);

    /// <inheritdoc />
    public override string Name => "rsa";

    /// <inheritdoc />
    public override string Summary => "Build a toy RSA key pair from two primes and encrypt or decrypt a number (for learning).";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon rsa <prime> <prime> [{Exponent} <e>] [{Encrypt} <number> | {Decrypt} <number>]   (primes up to 10^12; not secure)";

    /// <inheritdoc />
    protected override string MissingOperands => "Give two different primes.";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Exponent, Encrypt, Decrypt];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out RsaOptions options, out string? problem)
    {
        options = new RsaOptions(null, null, null);
        problem = null;
        if (parsed.Positionals.Count != 2)
        {
            problem = MissingOperands;
            return false;
        }

        if (parsed.TryGet(Encrypt, out var encrypt) && parsed.TryGet(Decrypt, out _))
        {
            problem = $"{Encrypt} and {Decrypt} cannot be used together.";
            return false;
        }

        long? exponent = null;
        if (parsed.TryGet(Exponent, out var exponentText))
        {
            if (!long.TryParse(exponentText, NumberStyles.None, CultureInfo.InvariantCulture, out var value))
            {
                problem = $"{Exponent} needs a positive whole number, not '{exponentText}'.";
                return false;
            }

            exponent = value;
        }

        if (!TryNumber(parsed, Encrypt, out var toEncrypt, out problem) || !TryNumber(parsed, Decrypt, out var toDecrypt, out problem))
        {
            return false;
        }

        options = new RsaOptions(exponent, toEncrypt, toDecrypt);
        return true;
    }

    /// <inheritdoc />
    protected override bool TryReadOperand(string text, RsaOptions options, out long operand, out string? problem)
    {
        problem = null;
        if (long.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out operand))
        {
            return true;
        }

        problem = $"'{text}' is not a whole number.";
        return false;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(RsaOptions options, IReadOnlyList<long> operands, SubcommandIo io)
    {
        try
        {
            var keys = ToyRsa.CreateKeys(operands[0], operands[1], options.Exponent);
            io.Out.WriteLine($"p {keys.P}, q {keys.Q}");
            io.Out.WriteLine($"modulus n {keys.Modulus}, totient {keys.Totient}");
            io.Out.WriteLine($"public key (e, n) = ({keys.PublicExponent}, {keys.Modulus})");
            io.Out.WriteLine($"private key (d, n) = ({keys.PrivateExponent}, {keys.Modulus})");
            if (options.Encrypt is { } plain)
            {
                io.Out.WriteLine($"{plain} encrypts to {ToyRsa.Encrypt(keys, plain)}");
            }

            if (options.Decrypt is { } cipher)
            {
                io.Out.WriteLine($"{cipher} decrypts to {ToyRsa.Decrypt(keys, cipher)}");
            }

            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message.Split(" (Parameter")[0]);
        }
    }

    private static bool TryNumber(SubcommandArguments parsed, string option, out BigInteger? number, out string? problem)
    {
        number = null;
        problem = null;
        if (!parsed.TryGet(option, out var text))
        {
            return true;
        }

        if (BigInteger.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value))
        {
            number = value;
            return true;
        }

        problem = $"{option} needs a whole number, not '{text}'.";
        return false;
    }
}
