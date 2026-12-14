using System.Globalization;
using System.Security.Cryptography;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Passphrases;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>
/// <c>halcyon passphrase</c>: makes passphrases of random words taken from a file or standard input, using a cryptographically secure
/// random source unless a <c>--seed</c> is given (which makes them repeatable, and so unfit for real use).
/// </summary>
internal sealed class PassphraseSubcommand : TextInputSubcommand<PassphraseSubcommand.Options>
{
    private const string Words = "--words";
    private const string Count = "--count";
    private const string Separator = "--separator";
    private const string MinLength = "--min-length";
    private const string MaxLength = "--max-length";
    private const string Seed = "--seed";
    private const string Capitalize = "--capitalize";
    private const string Digit = "--digit";
    private const string Entropy = "--entropy";

    /// <inheritdoc />
    public override string Name => "passphrase";

    /// <inheritdoc />
    public override string Summary => "Make passphrases of random words from a word list (the input).";

    /// <inheritdoc />
    public override string Usage =>
        $"Usage: halcyon passphrase [<file> | -] [{Words} <n>] [{Count} <n>] [{Separator} <text>] [{MinLength} <n>] [{MaxLength} <n>] [{Capitalize}] [{Digit}] [{Entropy}] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Words, Count, Separator, MinLength, MaxLength, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Capitalize, Digit, Entropy];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out Options options, out string? problem)
    {
        options = default!;
        if (!parsed.TryGetBoundedNumber(Words, 1, 20, 4, out var words, out problem)
            || !parsed.TryGetBoundedNumber(Count, 1, 100, 1, out var count, out problem)
            || !parsed.TryGetBoundedNumber(MinLength, 1, 50, 3, out var minLength, out problem)
            || !parsed.TryGetBoundedNumber(MaxLength, 1, 50, 12, out var maxLength, out problem)
            || !parsed.TryGetNumber(Seed, out var seed, out problem))
        {
            return false;
        }

        if (maxLength < minLength)
        {
            problem = $"{MaxLength} ({maxLength}) is less than {MinLength} ({minLength}).";
            return false;
        }

        options = new Options(words, count, parsed.TryGet(Separator, out var separator) ? separator : "-", minLength, maxLength, seed, parsed.Has(Capitalize), parsed.Has(Digit), parsed.Has(Entropy));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute(Options options, string text, SubcommandIo io)
    {
        PassphraseMaker maker;
        try
        {
            maker = PassphraseMaker.From(text, options.MinLength, options.MaxLength);
        }
        catch (InvalidOperationException failure)
        {
            io.Error.WriteLine($"halcyon passphrase: {failure.Message}");
            return ExitCode.Failure;
        }

        Func<int, int> pick = options.Seed is { } seed ? new Random(seed).Next : bound => RandomNumberGenerator.GetInt32(bound);
        for (var index = 0; index < options.Count; index++)
        {
            io.Out.WriteLine(maker.Make(options.Words, options.Separator, options.Capitalize, options.Digit, pick));
        }

        if (options.Entropy)
        {
            io.Error.WriteLine(string.Create(
                CultureInfo.InvariantCulture,
                $"about {maker.Entropy(options.Words, options.Digit):0.#} bits of entropy per passphrase, from {maker.VocabularySize} different words{(options.Seed is null ? string.Empty : " (but a --seed makes them guessable: do not use these)")}"));
        }

        return ExitCode.Success;
    }

    /// <summary>The validated options of the command.</summary>
    /// <param name="Words">Words per passphrase.</param>
    /// <param name="Count">How many passphrases.</param>
    /// <param name="Separator">Text between words.</param>
    /// <param name="MinLength">The fewest letters in a usable word.</param>
    /// <param name="MaxLength">The most letters in a usable word.</param>
    /// <param name="Seed">A seed for repeatable (insecure) output, or <see langword="null" /> for secure randomness.</param>
    /// <param name="Capitalize">Capitalise each word.</param>
    /// <param name="Digit">End with a random digit.</param>
    /// <param name="Entropy">Report the strength on standard error.</param>
    internal sealed record Options(int Words, int Count, string Separator, int MinLength, int MaxLength, int? Seed, bool Capitalize, bool Digit, bool Entropy);
}
