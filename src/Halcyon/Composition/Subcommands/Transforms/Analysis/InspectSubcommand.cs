using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Inspection;

namespace Halcyon.Composition.Subcommands.Transforms.Analysis;

/// <summary>
/// <c>halcyon inspect</c>: lists every character of a file or standard input with its code point, Unicode category and UTF-8 bytes.
/// </summary>
internal sealed class InspectSubcommand : TextInputSubcommand<int>
{
    private const string Limit = "--limit";

    /// <inheritdoc />
    public override string Name => "inspect";

    /// <inheritdoc />
    public override string Summary => "List each character of a text with its code point, category and UTF-8 bytes.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon inspect [<file> | -] [{Limit} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Limit];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out int limit, out string? problem) =>
        parsed.TryGetBoundedNumber(Limit, 1, 100_000, 10_000, out limit, out problem);

    /// <inheritdoc />
    protected override ExitCode Execute(int limit, string text, SubcommandIo io)
    {
        var characters = CharacterInspector.Describe(text);
        foreach (var line in CharacterInspector.Render(characters.Take(limit).ToList()))
        {
            io.Out.WriteLine(line);
        }

        if (characters.Count > limit)
        {
            io.Out.WriteLine($"... {characters.Count - limit} more characters (raise {Limit} to see them)");
        }

        return ExitCode.Success;
    }
}
