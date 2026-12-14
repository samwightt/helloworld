using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Inspection;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>
/// <c>halcyon inspect</c>: lists every character of a file or standard input with its code point, Unicode category and UTF-8 bytes.
/// </summary>
internal sealed class InspectSubcommand : ISubcommand
{
    private const string Limit = "--limit";

    /// <inheritdoc />
    public string Name => "inspect";

    /// <inheritdoc />
    public string Summary => "List each character of a text with its code point, category and UTF-8 bytes.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon inspect [<file> | -] [{Limit} <n>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Limit], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Limit, 1, 100_000, 10_000, out var limit, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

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
