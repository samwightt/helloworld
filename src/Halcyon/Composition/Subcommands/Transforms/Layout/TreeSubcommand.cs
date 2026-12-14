using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Trees;

namespace Halcyon.Composition.Subcommands.Transforms.Layout;

/// <summary>
/// <c>halcyon tree</c>: draws an indented outline, or with <c>--paths</c> a list of paths, as a tree with branch characters.
/// </summary>
internal sealed class TreeSubcommand : ISubcommand
{
    private const string Paths = "--paths";
    private const string Ascii = "--ascii";

    /// <inheritdoc />
    public string Name => "tree";

    /// <inheritdoc />
    public string Summary => "Draw an indented outline (or a list of paths) as a tree with branch lines.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon tree [<file> | -] [{Paths}] [{Ascii}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [], [Paths, Ascii], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        try
        {
            var tree = parsed.Has(Paths) ? OutlineTree.FromPaths(text) : OutlineTree.FromOutline(text);
            io.Out.WriteLine(tree.Render(parsed.Has(Ascii)));
            return ExitCode.Success;
        }
        catch (FormatException failure)
        {
            io.Error.WriteLine($"halcyon tree: {failure.Message}");
            return ExitCode.Failure;
        }
    }
}
