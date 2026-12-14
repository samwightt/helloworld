using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class BayesSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new BayesSubcommand(), args);

    private static readonly string[] Screening = ["--prior", "1%", "--sensitivity", "0.99", "--specificity", "95%"];

    [Fact]
    public void ItShowsTheLikelihoodsFrequenciesAndPosterior()
    {
        var (code, output, _) = Run(Screening);
        var lines = output.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(ExitCode.Success, code);
        Assert.Equal("prior 1%, sensitivity 99%, specificity 95%", lines[0]);
        Assert.Equal("likelihood ratio: positive 19.8, negative 0.011", lines[1]);
        Assert.Equal("of 10,000 people: 100 have it (99 test positive), 9,900 do not (495 test positive)", lines[2]);
        Assert.Equal("after positive: 16.67%", lines[3]);
    }

    [Fact]
    public void ResultsAccumulate()
    {
        var lines = Run([.. Screening, "--result", "positive", "--result", "positive"]).Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal("after positive: 16.67%", lines[3]);
        Assert.Equal("after positive, positive: 79.84%", lines[4]);
    }

    [Fact]
    public void ANegativeResultIsAccepted() => Assert.Contains("after negative: 0.01%", Run([.. Screening, "--result", "negative"]).Out);

    [Fact]
    public void APerfectTestHasAnInfiniteRatio() => Assert.Contains("positive infinite", Run("--prior", "0.1", "--sensitivity", "0.9", "--specificity", "1").Out);

    [Theory]
    [InlineData("--prior", "2")]
    [InlineData("--prior", "x")]
    [InlineData("--sensitivity", "150%")]
    [InlineData("--result", "maybe")]
    public void BadOptionsExitTwo(string option, string value)
    {
        var args = new List<string> { "--prior", "0.1", "--sensitivity", "0.9", "--specificity", "0.9" };
        args.AddRange([option, value]);

        Assert.Equal(ExitCode.Of(2), Run([.. args]).Code);
    }

    [Fact]
    public void AMissingProbabilityExitsTwo() => Assert.Equal(ExitCode.Of(2), Run("--prior", "0.1", "--sensitivity", "0.9").Code);

    [Fact]
    public void AnImpossibleResultExitsTwo() => Assert.Equal(ExitCode.Of(2), Run("--prior", "0", "--sensitivity", "0.9", "--specificity", "1").Code);
}
