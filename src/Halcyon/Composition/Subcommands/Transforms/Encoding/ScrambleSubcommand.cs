using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Scrambling;

namespace Halcyon.Composition.Subcommands.Transforms.Encoding;

/// <summary>
/// <c>halcyon scramble</c>: mixes up the words of a file or standard input: the middle letters of each word (the default, still readable),
/// all the letters of each word, or the words among their places.
/// </summary>
internal sealed class ScrambleSubcommand : TextInputSubcommand<(ScrambleMode Mode, int Seed)>
{
    private const string Mode = "--mode";
    private const string Seed = "--seed";

    private static readonly NamedChoices<ScrambleMode> Modes = new("mode", ("inner", ScrambleMode.Inner), ("letters", ScrambleMode.Letters), ("words", ScrambleMode.Words));

    /// <inheritdoc />
    public override string Name => "scramble";

    /// <inheritdoc />
    public override string Summary => "Mix up text: shuffle each word's inner letters, all its letters, or the words themselves.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon scramble [<file> | -] [{Mode} {Modes.Usage}] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Mode, Seed];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (ScrambleMode Mode, int Seed) options, out string? problem)
    {
        options = default;
        if (!Modes.TryResolve(parsed, Mode, ScrambleMode.Inner, out var mode, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (mode, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((ScrambleMode Mode, int Seed) options, string text, SubcommandIo io)
    {
        io.Out.Write(Scrambler.Scramble(text, options.Mode, new Random(options.Seed)));
        return ExitCode.Success;
    }
}
