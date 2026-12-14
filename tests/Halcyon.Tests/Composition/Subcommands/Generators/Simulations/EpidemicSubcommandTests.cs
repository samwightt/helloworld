using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Simulations;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Simulations;

public class EpidemicSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new EpidemicSubcommand(), args);

    [Fact]
    public void ItChartsTheEpidemicAndReportsTheDefaults()
    {
        var (code, output, _) = Run("--width", "40", "--height", "12");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("S susceptible", output);
        Assert.Contains("R0 4; herd immunity at 75%", output);
        Assert.Contains("peak: 40.4% infected on day 27", output);
    }

    [Fact]
    public void SummaryOmitsTheChart()
    {
        var lines = Run("--summary").Out.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(3, lines.Length);
    }

    [Fact]
    public void RatesChangeTheReproductionNumber() => Assert.Contains("R0 2.5; herd immunity at 60%", Run("--summary", "--beta", "0.5", "--gamma", "0.2").Out);

    [Fact]
    public void VaccinationShrinksTheOutbreak() => Assert.Contains("infected overall by day 160: 0.5%", Run("--summary", "--vaccinated", "0.8").Out);

    [Theory]
    [InlineData("--beta", "0")]
    [InlineData("--gamma", "x")]
    [InlineData("--initial", "1")]
    [InlineData("--initial", "0.5", "--vaccinated", "0.5")]
    [InlineData("--days", "0")]
    [InlineData("--width", "2")]
    [InlineData("extra")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
