using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Wrapping;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>
/// <c>halcyon wrap</c>: reflows a file or standard input to a width, aligning the lines left, right, centred or justified.
/// </summary>
internal sealed class WrapSubcommand : ISubcommand
{
    private const string Width = "--width";
    private const string Align = "--align";

    private static readonly NamedChoices<TextAlignment> Alignments =
        new("alignment", ("left", TextAlignment.Left), ("right", TextAlignment.Right), ("center", TextAlignment.Center), ("justify", TextAlignment.Justify));

    /// <inheritdoc />
    public string Name => "wrap";

    /// <inheritdoc />
    public string Summary => "Reflow text to a width, aligned left, right, centred or justified.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon wrap [<file> | -] [{Width} <columns>] [{Align} {Alignments.Usage}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Width, Align], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!Alignments.TryResolve(parsed, Align, TextAlignment.Left, out var alignment, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (!parsed.TryGetBoundedNumber(Width, 1, 1000, 72, out var width, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        foreach (var line in TextWrapper.Wrap(text, width, alignment))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
