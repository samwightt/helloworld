using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Generators.Mathematics;

namespace Halcyon.Tests.Composition.Subcommands.Generators.Mathematics;

public class AbtestSubcommandTests
{
    private static (ExitCode Code, string Out, string Error) Run(params string[] args) => SubcommandTestHost.Run(new AbtestSubcommand(), args);

    [Fact]
    public void ItReportsTheRatesTestAndVerdict()
    {
        var (code, output, _) = Run("--a", "120/1000", "--b", "150/1000", "--seed", "1");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("A: 120/1000 = 12%   B: 150/1000 = 15%   (lift +25%)", output);
        Assert.Contains("z = 1.963, p = 0.0496", output);
        Assert.Contains("chance B is really better than A:", output);
        Assert.Contains("statistically significant", output);
    }

    [Fact]
    public void ASmallSampleIsNotSignificant() => Assert.Contains("not significant at the 5% level", Run("--a", "10/100", "--b", "12/100", "--seed", "1").Out);

    [Fact]
    public void ALossShowsANegativeLift() => Assert.Contains("lift -", Run("--a", "150/1000", "--b", "120/1000", "--seed", "1").Out);

    [Fact]
    public void AFromZeroLiftIsInfinite() => Assert.Contains("lift infinite", Run("--a", "0/100", "--b", "5/100", "--seed", "1").Out);

    [Fact]
    public void TheSameSeedGivesTheSameOutput() =>
        Assert.Equal(Run("--a", "10/100", "--b", "15/100", "--seed", "4").Out, Run("--a", "10/100", "--b", "15/100", "--seed", "4").Out);

    [Theory]
    [InlineData("--b", "1/10")]
    [InlineData("--a", "1/10")]
    [InlineData("--a", "11/10", "--b", "1/10")]
    [InlineData("--a", "1/0", "--b", "1/10")]
    [InlineData("--a", "x", "--b", "1/10")]
    [InlineData("--a", "-1/10", "--b", "1/10")]
    [InlineData("--a", "1/10", "--b", "1/10", "--draws", "99")]
    public void BadInputIsRefused(params string[] args) => Assert.Equal(ExitCode.Of(2), Run(args).Code);
}
