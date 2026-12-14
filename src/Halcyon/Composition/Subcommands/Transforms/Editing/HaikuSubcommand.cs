using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Text.Poetry;

namespace Halcyon.Composition.Subcommands.Transforms.Editing;

/// <summary>
/// <c>halcyon haiku</c>: composes haiku (5-7-5 syllables) from the words of a file or standard input, repeatably when given a seed.
/// </summary>
internal sealed class HaikuSubcommand : TextInputSubcommand<(int Count, int Seed)>
{
    private const string Count = "--count";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "haiku";

    /// <inheritdoc />
    public override string Summary => "Compose haiku (5-7-5 syllables) from the words of a text.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon haiku [<file> | -] [{Count} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Count, Seed];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (int Count, int Seed) options, out string? problem)
    {
        options = default;
        if (!parsed.TryGetBoundedNumber(Count, 1, 100, 1, out var count, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (count, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((int Count, int Seed) options, string text, SubcommandIo io)
    {
        IReadOnlyList<IReadOnlyList<string>> poems;
        try
        {
            poems = HaikuMaker.Make(text, options.Count, new Random(options.Seed));
        }
        catch (InvalidOperationException failure)
        {
            io.Error.WriteLine($"halcyon haiku: {failure.Message}");
            return ExitCode.Failure;
        }

        for (var index = 0; index < poems.Count; index++)
        {
            if (index > 0)
            {
                io.Out.WriteLine();
            }

            foreach (var line in poems[index])
            {
                io.Out.WriteLine(line);
            }
        }

        return ExitCode.Success;
    }
}
