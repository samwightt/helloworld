using Halcyon.Application.ExitCodes;
using Halcyon.Composition.Subcommands.Transforms.Analysis;

namespace Halcyon.Tests.Composition.Subcommands.Transforms.Analysis;

public class ViterbiSubcommandTests
{
    private const string Weather = "start Rainy : 0.6\nstart Sunny : 0.4\nRainy -> Rainy : 0.7\nRainy -> Sunny : 0.3\nSunny -> Rainy : 0.4\nSunny -> Sunny : 0.6\n"
        + "Rainy emits walk : 0.1\nRainy emits shop : 0.4\nRainy emits clean : 0.5\nSunny emits walk : 0.6\nSunny emits shop : 0.3\nSunny emits clean : 0.1\n";

    private static (ExitCode Code, string Out, string Error) Run(string input, params string[] args) => SubcommandTestHost.Run(new ViterbiSubcommand(), args, input);

    [Fact]
    public void ItDecodesEachSequence()
    {
        var (code, output, _) = Run(Weather + "? walk shop clean\n? dance\n");

        Assert.Equal(ExitCode.Success, code);
        Assert.Contains("walk shop clean: Sunny Rainy Rainy (probability 0.01344)", output);
        Assert.Contains("dance: impossible under this model", output);
    }

    [Fact]
    public void LikelihoodAddsTheTotalProbability() => Assert.Contains("likelihood 0.033612", Run(Weather + "? walk shop clean\n", "--likelihood").Out);

    [Fact]
    public void WithoutSequencesItDescribesTheModel() => Assert.Contains("2 states (Rainy, Sunny); add '? word word ...' lines to decode", Run(Weather).Out);

    [Theory]
    [InlineData("")]
    [InlineData("start A : 1\nA -> B : 1\nA emits x : 1\n")]
    [InlineData("junk\n")]
    public void BadModelsAreRefused(string input) => Assert.Equal(ExitCode.Of(2), Run(input).Code);
}
