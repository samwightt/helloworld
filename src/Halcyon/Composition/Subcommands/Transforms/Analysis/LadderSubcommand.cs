using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Ladders;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon ladder</c>: finds the shortest word ladder between two words, changing one letter at a time through the words of a
/// word list read from a file or standard input.
/// </summary>
internal sealed class LadderSubcommand : TextInputSubcommand<(string From, string To, bool Inline)>
{
    private const string From = "--from";
    private const string To = "--to";
    private const string Inline = "--inline";

    /// <inheritdoc />
    public override string Name => "ladder";

    /// <inheritdoc />
    public override string Summary => "Find the shortest word ladder between two words, one letter at a time.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon ladder {From} <word> {To} <word> [<wordlist> | -] [{Inline}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [From, To];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Inline];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string From, string To, bool Inline) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGet(From, out var from) || !parsed.TryGet(To, out var to))
        {
            problem = $"{From} <word> and {To} <word> are required.";
            return false;
        }

        if (from.Trim().Length == 0 || from.Trim().Length != to.Trim().Length)
        {
            problem = $"{From} and {To} must be non-blank words of the same length.";
            return false;
        }

        problem = null;
        options = (from, to, parsed.Has(Inline));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string From, string To, bool Inline) options, string text, SubcommandIo io)
    {
        var words = text.Split((char[])[' ', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
        var ladder = WordLadder.Find(words, options.From, options.To);
        if (ladder is null)
        {
            io.Error.WriteLine($"halcyon ladder: no ladder from '{options.From}' to '{options.To}' through that word list.");
            return ExitCode.Failure;
        }

        if (options.Inline)
        {
            io.Out.WriteLine(string.Join(" -> ", ladder));
        }
        else
        {
            foreach (var word in ladder)
            {
                io.Out.WriteLine(word);
            }
        }

        return ExitCode.Success;
    }
}
