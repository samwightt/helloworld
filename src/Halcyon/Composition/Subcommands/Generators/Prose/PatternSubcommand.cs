using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation.Prose;

namespace Halcyon.Composition.Subcommands.Generators.Prose;

/// <summary>
/// <c>halcyon pattern</c>: writes lines from a pattern of literal text and random generators (<c>{word}</c>, <c>{int:1-99}</c>,
/// <c>{pick:a|b}</c>, <c>{hex:8}</c>, <c>{alpha:5}</c>), any number of them, seeded, optionally all different.
/// </summary>
internal sealed class PatternSubcommand : ISubcommand
{
    private const string Count = "--count";
    private const string Seed = "--seed";
    private const string Unique = "--unique";
    private const int MostCount = 100_000;
    private const int AttemptsPerLine = 100;

    /// <inheritdoc />
    public string Name => "pattern";

    /// <inheritdoc />
    public string Summary => "Write lines from a pattern with random parts: {word} {int:1-99} {pick:a|b} {hex:8} {alpha:5}.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon pattern <pattern> [{Count} <n>] [{Seed} <n>] [{Unique}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Count, Seed], [Unique], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count != 1)
        {
            return SubcommandCatalog.Refuse(this, io, "Give exactly one pattern.");
        }

        if (!parsed.TryGetBoundedNumber(Count, 1, MostCount, 1, out var count, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        Pattern pattern;
        try
        {
            pattern = Pattern.Parse(parsed.Positionals[0]);
        }
        catch (FormatException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure.Message);
        }

        var random = new Random(seed);
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (var line = 0; line < count; line++)
        {
            var text = pattern.Generate(random);
            for (var attempt = 0; parsed.Has(Unique) && !seen.Add(text); attempt++)
            {
                if (attempt >= AttemptsPerLine)
                {
                    io.Error.WriteLine($"halcyon pattern: the pattern cannot make {count} different lines (stopped after {line}).");
                    return ExitCode.Failure;
                }

                text = pattern.Generate(random);
            }

            io.Out.WriteLine(text);
        }

        return ExitCode.Success;
    }
}
