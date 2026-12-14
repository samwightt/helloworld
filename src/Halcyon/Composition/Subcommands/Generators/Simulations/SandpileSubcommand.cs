using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Simulations;

namespace Halcyon.Composition.Subcommands.Generators.Simulations;

/// <summary><c>halcyon sandpile</c>: drops grains on the middle of a table and draws the fractal pattern they settle into.</summary>
internal sealed class SandpileSubcommand : OptionsSubcommand<(int Size, int Grains, string Glyphs)>
{
    private const string Size = "--size";
    private const string Grains = "--grains";
    private const string Glyphs = "--glyphs";

    /// <inheritdoc />
    public override string Name => "sandpile";

    /// <inheritdoc />
    public override string Summary => "Drop grains of sand on a table and draw the fractal they settle into.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon sandpile [{Size} <odd n>] [{Grains} <n>] [{Glyphs} <4 characters>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Size, Grains, Glyphs];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Size, int Grains, string Glyphs) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Size, Sandpile.MinimumSize, Sandpile.MaximumSize, 31, out var size, out problem)
            || !parsed.TryGetBoundedNumber(Grains, 0, Sandpile.MaximumGrains, 1000, out var grains, out problem))
        {
            return false;
        }

        options = (size, grains, parsed.TryGet(Glyphs, out var given) ? given : " .*#");
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Size, int Grains, string Glyphs) options, SubcommandIo io)
    {
        try
        {
            io.Out.WriteLine(Sandpile.Render(Sandpile.Settle(options.Size, options.Grains), options.Glyphs));
            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
