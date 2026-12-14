using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Framing;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>
/// <c>halcyon frame</c>: draws a border around a file or standard input, with optional padding and a title in the top edge.
/// </summary>
internal sealed class FrameSubcommand : ISubcommand
{
    private const string Style = "--style";
    private const string Padding = "--padding";
    private const string Title = "--title";

    private static readonly NamedChoices<FrameStyle> Styles =
        new("style", ("ascii", FrameStyle.Ascii), ("single", FrameStyle.Single), ("double", FrameStyle.Double), ("round", FrameStyle.Round));

    /// <inheritdoc />
    public string Name => "frame";

    /// <inheritdoc />
    public string Summary => "Draw a border around text, with padding and an optional title.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon frame [<file> | -] [{Style} {Styles.Usage}] [{Padding} <n>] [{Title} <text>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Style, Padding, Title], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!Styles.TryResolve(parsed, Style, FrameStyle.Single, out var style, out problem)
            || !parsed.TryGetBoundedNumber(Padding, 0, 20, 1, out var padding, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        parsed.TryGet(Title, out var title);
        foreach (var line in TextFrame.Draw(text, style, padding, title))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
