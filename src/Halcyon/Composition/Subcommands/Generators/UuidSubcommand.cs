using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands.Generators;

/// <summary>
/// <c>halcyon uuid</c>: prints UUIDs, version 4 (random) or 7 (time-ordered) or the nil UUID, in a chosen number and style, seedable for tests and fixtures.
/// </summary>
internal sealed class UuidSubcommand : ISubcommand
{
    private const string Count = "--count";
    private const string Version = "--version";
    private const string Seed = "--seed";
    private const string Upper = "--upper";
    private const string NoHyphens = "--no-hyphens";
    private const int MostCount = 10_000;

    /// <inheritdoc />
    public string Name => "uuid";

    /// <inheritdoc />
    public string Summary => "Print UUIDs (version 4, version 7 or nil), optionally seeded for reproducible fixtures.";

    /// <inheritdoc />
    public string Usage => $"Usage: halcyon uuid [{Count} <n>] [{Version} 4|7|nil] [{Seed} <n>] [{Upper}] [{NoHyphens}]";

    /// <inheritdoc />
    public ExitCode Run(IReadOnlyList<string> args, SubcommandIo io)
    {
        if (!SubcommandArguments.TryParse(args, [Count, Version, Seed], [Upper, NoHyphens], out var parsed, out var problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        if (parsed.Positionals.Count > 0)
        {
            return SubcommandCatalog.Refuse(this, io, $"Unexpected argument '{parsed.Positionals[0]}'.");
        }

        var version = parsed.TryGet(Version, out var chosen) ? chosen.ToLowerInvariant() : "4";
        if (version is not ("4" or "7" or "nil"))
        {
            return SubcommandCatalog.Refuse(this, io, $"Unknown version '{chosen}'. Choose one of: 4, 7, nil.");
        }

        if (!parsed.TryGetBoundedNumber(Count, 1, MostCount, 1, out var count, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return SubcommandCatalog.Refuse(this, io, problem!);
        }

        var random = new Random(seed);
        var now = new DateTimeOffset(io.Context.Now());
        for (var index = 0; index < count; index++)
        {
            var bytes = version switch
            {
                "7" => Uuid.Version7(now, random),
                "nil" => new byte[16],
                _ => Uuid.Version4(random),
            };
            io.Out.WriteLine(Uuid.Format(bytes, parsed.Has(Upper), !parsed.Has(NoHyphens)));
        }

        return ExitCode.Success;
    }
}
