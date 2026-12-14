using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Composition.Subcommands.Generators.Prose;

/// <summary>
/// <c>halcyon madlib</c>: fills a story's blanks (<c>{noun}</c>, <c>{verb}</c>, <c>{animal:pet}</c>...) with random words. Blanks sharing a label get the
/// same word; <c>--set label=word</c> chooses it; <c>--count</c> writes several stories and <c>--seed</c> makes them repeatable.
/// </summary>
internal sealed class MadlibSubcommand : ISubcommand
{
    private const string Set = "--set";
    private const string Count = "--count";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public string Name => "madlib";

    /// <inheritdoc />
    public string Summary => $"Fill a story's blanks ({{{string.Join("}, {", WordBank.Kinds)}}}) with random words; {{kind:label}} repeats one word.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon madlib (<story> | -) [{Set} <label>=<word>]... [{Count} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Count, Seed], [], [Set], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count == 0)
        {
            return SubcommandCatalog.Refuse(this, io, "Give the story, or - to read it from standard input.");
        }

        if (!parsed.TryGetBoundedNumber(Count, 1, 1000, 1, out var count, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (!parsed.TryGetAssignments(Set, "label=word", out var pins, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var story = parsed.Positionals is ["-"]
            ? io.Context.Input.ReadToEnd().TrimEnd('\r', '\n')
            : string.Join(' ', parsed.Positionals);

        try
        {
            var madlib = MadLib.Parse(story);
            var random = new Random(seed);
            for (var index = 0; index < count; index++)
            {
                io.Out.WriteLine(madlib.Fill(random, pins));
            }

            return ExitCode.Success;
        }
        catch (Exception failure) when (failure is FormatException or ArgumentException)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }
}
