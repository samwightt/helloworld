using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Anagrams;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon anagram</c>: uses the words of a file or standard input as its dictionary to group the words that are anagrams of each other,
/// or (with <c>--of</c>) to find the words that can be made from some letters.
/// </summary>
internal sealed class AnagramSubcommand : TextInputSubcommand<(string? Letters, bool Partial, int MinLength)>
{
    private const string Of = "--of";
    private const string Partial = "--partial";
    private const string MinLength = "--min-length";

    /// <inheritdoc />
    public override string Name => "anagram";

    /// <inheritdoc />
    public override string Summary => "Find anagrams among the words of a text, or the words that fit some letters.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon anagram [<file> | -] [{Of} <letters> [{Partial}]] [{MinLength} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Of, MinLength];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Partial];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string? Letters, bool Partial, int MinLength) options, out string? problem)
    {
        options = default;
        var letters = parsed.TryGet(Of, out var given) ? given : null;
        if (letters is not null && !letters.Any(char.IsLetter))
        {
            problem = $"{Of} needs some letters, not '{letters}'.";
            return false;
        }

        if (letters is null && parsed.Has(Partial))
        {
            problem = $"{Partial} only makes sense with {Of} <letters>.";
            return false;
        }

        if (!parsed.TryGetBoundedNumber(MinLength, 1, 100, 2, out var minLength, out problem))
        {
            return false;
        }

        options = (letters, parsed.Has(Partial), minLength);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string? Letters, bool Partial, int MinLength) options, string text, SubcommandIo io)
    {
        if (options.Letters is null)
        {
            foreach (var group in AnagramFinder.Groups(text, options.MinLength))
            {
                io.Out.WriteLine(string.Join(' ', group));
            }
        }
        else
        {
            foreach (var word in AnagramFinder.Matching(text, options.Letters, options.Partial, options.MinLength))
            {
                io.Out.WriteLine(word);
            }
        }

        return ExitCode.Success;
    }
}
