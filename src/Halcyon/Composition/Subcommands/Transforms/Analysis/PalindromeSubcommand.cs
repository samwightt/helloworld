using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Symmetry;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary><c>halcyon palindrome</c>: finds the longest palindromes hidden in text, ignoring case, spaces and punctuation.</summary>
internal sealed class PalindromeSubcommand : TextInputSubcommand<(int Minimum, int Top)>
{
    private const string Minimum = "--min";
    private const string Top = "--top";

    /// <inheritdoc />
    public override string Name => "palindrome";

    /// <inheritdoc />
    public override string Summary => "Find the longest palindromes hidden in text.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon palindrome [<file> | -] [{Minimum} <letters>] [{Top} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Minimum, Top];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Minimum, int Top) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Minimum, 1, 1000, 5, out var minimum, out problem)
            || !parsed.TryGetBoundedNumber(Top, 1, 1000, 5, out var top, out problem))
        {
            return false;
        }

        options = (minimum, top);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Minimum, int Top) options, string text, SubcommandIo io)
    {
        var found = PalindromeFinder.Find(text, options.Minimum, options.Top);
        foreach (var palindrome in found)
        {
            io.Out.WriteLine($"{palindrome.Letters} {palindrome.Text.ReplaceLineEndings(" ")}");
        }

        return found.Count == 0 ? ExitCode.Failure : ExitCode.Success;
    }
}
