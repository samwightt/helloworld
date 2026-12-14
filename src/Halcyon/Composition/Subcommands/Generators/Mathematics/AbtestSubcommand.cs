using Halcyon.Domain.Calculation.Statistics;
using System.Globalization;
using Halcyon.Application.ExitCodes;
using Halcyon.Domain.Calculation;

namespace Halcyon.Composition.Subcommands.Generators.Mathematics;

/// <summary><c>halcyon abtest</c>: compares two conversion rates with a z-test, a confidence interval and a Bayesian probability that one beats the other.</summary>
internal sealed class AbtestSubcommand : OptionsSubcommand<(long SuccessesA, long TrialsA, long SuccessesB, long TrialsB, int Draws, int Seed)>
{
    private const string A = "--a";
    private const string B = "--b";
    private const string Draws = "--draws";
    private const string Seed = "--seed";

    /// <inheritdoc />
    public override string Name => "abtest";

    /// <inheritdoc />
    public override string Summary => "Compare two conversion rates: z-test, confidence interval and the chance B beats A.";

    /// <inheritdoc />
    public override string Usage => $"Usage: halcyon abtest {A} <conversions>/<visitors> {B} <conversions>/<visitors> [{Draws} <n>] [{Seed} <n>]";

    /// <inheritdoc />
    protected override IReadOnlyList<string> ValueOptions => [A, B, Draws, Seed];

    /// <inheritdoc />
    protected override IReadOnlyList<string> FlagOptions => [];

    /// <inheritdoc />
    protected override bool TryReadOptions(SubcommandArguments parsed, out (long SuccessesA, long TrialsA, long SuccessesB, long TrialsB, int Draws, int Seed) options, out string? problem)
    {
        options = default;
        if (!TryGroup(parsed, A, out var a, out problem)
            || !TryGroup(parsed, B, out var b, out problem)
            || !parsed.TryGetBoundedNumber(Draws, ConversionTest.LeastDraws, ConversionTest.MostDraws, 20000, out var draws, out problem)
            || !parsed.TryGetSeed(Seed, out var seed, out problem))
        {
            return false;
        }

        options = (a.Successes, a.Trials, b.Successes, b.Trials, draws, seed);
        return true;
    }

    /// <inheritdoc />
    protected override ExitCode Execute((long SuccessesA, long TrialsA, long SuccessesB, long TrialsB, int Draws, int Seed) options, SubcommandIo io)
    {
        try
        {
            var r = ConversionTest.Compare(options.SuccessesA, options.TrialsA, options.SuccessesB, options.TrialsB, options.Draws, new Random(options.Seed));
            var lift = double.IsInfinity(r.Lift) ? "infinite" : string.Create(CultureInfo.InvariantCulture, $"{r.Lift * 100:+0.##;-0.##;0}%");
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"A: {options.SuccessesA}/{options.TrialsA} = {r.RateA * 100:0.##}%   B: {options.SuccessesB}/{options.TrialsB} = {r.RateB * 100:0.##}%   (lift {lift})"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"z = {r.Z:0.###}, p = {r.PValue:0.####}; 95% interval for B - A: {r.LowDifference * 100:0.##}% to {r.HighDifference * 100:0.##}% points"));
            io.Out.WriteLine(string.Create(CultureInfo.InvariantCulture, $"chance B is really better than A: {r.ChanceBBeatsA * 100:0.#}%"));
            io.Out.WriteLine(r.PValue < 0.05 ? "verdict: the difference is statistically significant at the 5% level" : "verdict: not significant at the 5% level; more data is needed to call it");
            return ExitCode.Success;
        }
        catch (ArgumentException failure)
        {
            return SubcommandCatalog.Refuse(this, io, failure);
        }
    }

    private static bool TryGroup(SubcommandArguments parsed, string option, out (long Successes, long Trials) group, out string? problem)
    {
        group = default;
        problem = null;
        if (!parsed.TryGet(option, out var text))
        {
            problem = $"Give {option} <conversions>/<visitors>, such as {option} 120/1000.";
            return false;
        }

        var parts = text.Split('/');
        if (parts.Length != 2 || !long.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var successes) || !long.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var trials)
            || trials < 1 || trials > ConversionTest.MostTrials || successes > trials)
        {
            problem = $"{option} must look like <conversions>/<visitors> with visitors from 1 to {ConversionTest.MostTrials} and no more conversions than visitors, not '{text}'.";
            return false;
        }

        group = (successes, trials);
        return true;
    }
}
