using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Similarity;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon soundex</c>: gives each word of a file or standard input a phonetic code, or groups the words that sound alike.
/// </summary>
internal sealed class SoundexSubcommand : TextInputSubcommand<(PhoneticAlgorithm Algorithm, bool Group)>
{
    private static readonly NamedChoices<PhoneticAlgorithm> Algorithms = new(
        "algorithm",
        ("soundex", PhoneticAlgorithm.Soundex),
        ("refined", PhoneticAlgorithm.Refined));

    private const string Algorithm = "--algorithm";
    private const string Group = "--group";

    /// <inheritdoc />
    public override string Name => "soundex";

    /// <inheritdoc />
    public override string Summary => "Give words phonetic codes (Soundex), or group the words that sound alike.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon soundex [<file> | -] [{Algorithm} {Algorithms.Usage}] [{Group}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Algorithm];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Group];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (PhoneticAlgorithm Algorithm, bool Group) options, out string? problem)
    {
        options = default;
        if (!Algorithms.TryResolve(parsed, Algorithm, PhoneticAlgorithm.Soundex, out var algorithm, out problem))
        {
            return false;
        }

        options = (algorithm, parsed.Has(Group));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((PhoneticAlgorithm Algorithm, bool Group) options, string text, SubcommandIo io)
    {
        var words = text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Where(word => word.Any(char.IsAsciiLetter)).ToList();
        if (words.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "Give some words made of letters.");
        }

        if (options.Group)
        {
            foreach (var (code, group) in PhoneticCode.Group(words, options.Algorithm))
            {
                io.Out.WriteLine($"{code}: {string.Join(' ', group)}");
            }

            return ExitCode.Success;
        }

        foreach (var word in words)
        {
            io.Out.WriteLine($"{word} {PhoneticCode.Encode(word, options.Algorithm)}");
        }

        return ExitCode.Success;
    }
}
