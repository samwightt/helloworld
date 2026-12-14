using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Generation;

namespace Halcyon.Composition.Subcommands.Generators.Utilities;

/// <summary>
/// <c>halcyon uuid</c>: prints UUIDs, version 4 (random) or 7 (time-ordered) or the nil UUID, in a chosen number and style, seedable for tests and fixtures.
/// </summary>
internal sealed class UuidSubcommand : OptionsSubcommand<(string Version, int Count, int Seed, bool Upper, bool Hyphens)>
{
    private const string Count = "--count";
    private const string Version = "--version";
    private const string Seed = "--seed";
    private const string Upper = "--upper";
    private const string NoHyphens = "--no-hyphens";
    private const int MostCount = 10_000;

    /// <inheritdoc />
    public override string Name => "uuid";

    /// <inheritdoc />
    public override string Summary => "Print UUIDs (version 4, version 7 or nil), optionally seeded for reproducible fixtures.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon uuid [{Count} <n>] [{Version} 4|7|nil] [{Seed} <n>] [{Upper}] [{NoHyphens}]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [Count, Version, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [Upper, NoHyphens];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (string Version, int Count, int Seed, bool Upper, bool Hyphens) options, out string? problem)
    {
        options = default;
        var version = parsed.TryGet(Version, out var chosen) ? chosen.ToLowerInvariant() : "4";
        if (version is not ("4" or "7" or "nil"))
        {
            problem = $"Unknown version '{chosen}'. Choose one of: 4, 7, nil.";
            return false;
        }

        if (!parsed.TryGetBoundedNumber(Count, 1, MostCount, 1, out var count, out problem)
            || !parsed.TryGetBoundedNumber(Seed, int.MinValue, int.MaxValue, Random.Shared.Next(), out var seed, out problem))
        {
            return false;
        }

        options = (version, count, seed, parsed.Has(Upper), !parsed.Has(NoHyphens));
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((string Version, int Count, int Seed, bool Upper, bool Hyphens) options, SubcommandIo io)
    {
        var random = new Random(options.Seed);
        var now = new DateTimeOffset(io.Context.Now());
        for (var index = 0; index < options.Count; index++)
        {
            var bytes = options.Version switch
            {
                "7" => Uuid.Version7(now, random),
                "nil" => new byte[16],
                _ => Uuid.Version4(random),
            };
            io.Out.WriteLine(Uuid.Format(bytes, options.Upper, options.Hyphens));
        }

        return ExitCode.Success;
    }
}
