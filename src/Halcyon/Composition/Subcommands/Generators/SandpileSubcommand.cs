using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands.Generators;

/// <summary><c>halcyon sandpile</c>: drops grains on the middle of a table and draws the fractal pattern they settle into.</summary>
internal sealed class SandpileSubcommand : ISubcommand
{
    private const string Size = "--size";
    private const string Grains = "--grains";
    private const string Glyphs = "--glyphs";

    /// <inheritdoc />
    public string Name => "sandpile";

    /// <inheritdoc />
    public string Summary => "Drop grains of sand on a table and draw the fractal they settle into.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon sandpile [{Size} <odd n>] [{Grains} <n>] [{Glyphs} <4 characters>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Size, Grains, Glyphs], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Size, Sandpile.MinimumSize, Sandpile.MaximumSize, 31, out var size, out problem)
            || !parsed.TryGetBoundedNumber(Grains, 0, Sandpile.MaximumGrains, 1000, out var grains, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var glyphs = parsed.TryGet(Glyphs, out var given) ? given : " .*#";
        try
        {
            io.Out.WriteLine(Sandpile.Render(Sandpile.Settle(size, grains), glyphs));
            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
