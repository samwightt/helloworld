using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Lines;

namespace Halcyon.Composition.Subcommands;

/// <summary>
/// <c>halcyon lines</c>: reshapes the lines of a file or standard input: unique, sort, reverse, seeded shuffle, take, number.
/// </summary>
internal sealed class LinesSubcommand : ISubcommand
{
    private const string Unique = "--unique";
    private const string Sort = "--sort";
    private const string Reverse = "--reverse";
    private const string Shuffle = "--shuffle";
    private const string Seed = "--seed";
    private const string Take = "--take";
    private const string Number = "--number";

    /// <inheritdoc />
    public string Name => "lines";

    /// <inheritdoc />
    public string Summary => "Reshape lines from a file or standard input: unique, sort, reverse, shuffle, take, number.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon lines [<file> | -] [{Unique}] [{Sort}] [{Reverse}] [{Shuffle} [{Seed} <n>]] [{Take} <n>] [{Number}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Seed, Take], [Unique, Sort, Reverse, Shuffle, Number], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 1)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[1]}'.");
        }

        if (!parsed.TryGetBoundedNumber(Take, 0, int.MaxValue, int.MaxValue, out var take, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (!parsed.Has(Shuffle) && parsed.TryGet(Seed, out _))
        {
            return SubcommandCatalog.Refuse(this, io, $"{Seed} only makes sense with {Shuffle}.");
        }

        var source = parsed.Positionals.Count == 0 ? SubcommandInput.Standard : parsed.Positionals[0];
        string text;
        try
        {
            text = SubcommandInput.Read(io, source);
        }
        catch (Exception failure) when (SubcommandInput.IsUnreadable(failure))
        {
            io.Error.WriteLine($"halcyon lines: cannot read '{source}': {failure.Message}");
            return ExitCode.Failure;
        }

        var pipeline = new LinePipeline
        {
            Unique = parsed.Has(Unique),
            Sort = parsed.Has(Sort),
            Reverse = parsed.Has(Reverse),
            ShuffleSeed = parsed.Has(Shuffle) ? seed : null,
            Take = parsed.TryGet(Take, out _) ? take : null,
            Number = parsed.Has(Number),
        };
        foreach (var line in pipeline.Apply(text))
        {
            io.Out.WriteLine(line);
        }

        return ExitCode.Success;
    }
}
