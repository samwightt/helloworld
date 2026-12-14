using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Scrambling;

namespace Halcyon.Composition.Subcommands.Transforms;

/// <summary>
/// <c>halcyon scramble</c>: mixes up the words of a file or standard input: the middle letters of each word (the default, still readable),
/// all the letters of each word, or the words among their places.
/// </summary>
internal sealed class ScrambleSubcommand : ISubcommand
{
    private const string Mode = "--mode";
    private const string Seed = "--seed";

    private static readonly (string Name, ScrambleMode Mode)[] Modes = [("inner", ScrambleMode.Inner), ("letters", ScrambleMode.Letters), ("words", ScrambleMode.Words)];

    /// <inheritdoc />
    public string Name => "scramble";

    /// <inheritdoc />
    public string Summary => "Mix up text: shuffle each word's inner letters, all its letters, or the words themselves.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon scramble [<file> | -] [{Mode} {string.Join("|", Modes.Select(mode => mode.Name))}] [{Seed} <n>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Mode, Seed], [], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        var mode = ScrambleMode.Inner;
        if (parsed.TryGet(Mode, out var modeName))
        {
            var found = Modes.Where(candidate => candidate.Name == modeName.ToLowerInvariant()).ToList();
            if (found.Count == 0)
            {
                return SubcommandCatalog.Refuse(this, io, $"Unknown mode '{modeName}'. Choose one of: {string.Join(", ", Modes.Select(candidate => candidate.Name))}.");
            }

            mode = found[0].Mode;
        }

        if (!parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        if (!SubcommandInput.TryRead(Name, io, source, out var text))
        {
            return ExitCode.Failure;
        }

        io.Out.Write(Scrambler.Scramble(text, mode, new Random(seed)));
        return ExitCode.Success;
    }
}
