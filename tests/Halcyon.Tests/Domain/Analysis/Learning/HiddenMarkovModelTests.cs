using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Tests.Domain.Analysis.Learning;

public class HiddenMarkovModelTests
{
    private const string Weather = "start Rainy : 0.6\nstart Sunny : 0.4\nRainy -> Rainy : 0.7\nRainy -> Sunny : 0.3\nSunny -> Rainy : 0.4\nSunny -> Sunny : 0.6\n"
        + "Rainy emits walk : 0.1\nRainy emits shop : 0.4\nRainy emits clean : 0.5\nSunny emits walk : 0.6\nSunny emits shop : 0.3\nSunny emits clean : 0.1\n";

    private static HiddenMarkovModel Model(string text = Weather) => HiddenMarkovModel.Parse(text).Model;

    [Fact]
    public void TheClassicExampleDecodesToSunnyRainyRainy()
    {
        var decoding = Model().Decode(["walk", "shop", "clean"]);

        Assert.Equal(["Sunny", "Rainy", "Rainy"], decoding.States);
        Assert.Equal(0.01344, Math.Exp(decoding.LogProbability), 9);
        Assert.Equal(0.033612, Math.Exp(decoding.LogLikelihood), 9);
    }

    [Fact]
    public void ASingleObservationPicksTheBestStartAndEmission()
    {
        var decoding = Model().Decode(["walk"]);

        Assert.Equal(["Sunny"], decoding.States);
        Assert.Equal(0.24, Math.Exp(decoding.LogProbability), 9);
    }

    [Fact]
    public void ImpossibleObservationsHaveNoProbability()
    {
        var decoding = Model().Decode(["dance"]);

        Assert.True(double.IsNegativeInfinity(decoding.LogProbability));
        Assert.True(double.IsNegativeInfinity(decoding.LogLikelihood));
    }

    [Fact]
    public void LongSequencesDoNotUnderflow()
    {
        var decoding = Model().Decode([.. Enumerable.Repeat(new[] { "walk", "shop", "clean" }, 2000).SelectMany(x => x)]);

        Assert.Equal(6000, decoding.States.Count);
        Assert.True(double.IsFinite(decoding.LogProbability));
        Assert.True(decoding.LogLikelihood >= decoding.LogProbability);
    }

    [Fact]
    public void LikelihoodNeverFallsBelowTheBestPath()
    {
        var decoding = Model().Decode(["clean", "walk", "walk", "shop"]);

        Assert.True(decoding.LogLikelihood >= decoding.LogProbability - 1e-12);
    }

    [Fact]
    public void ProbabilitiesAreScaledSoTheyNeedNotAddUpToOne()
    {
        var scaled = System.Text.RegularExpressions.Regex.Replace(Weather, @": (\d\.\d+)", match => $": {double.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) * 10}");

        Assert.Equal(Model().Decode(["walk", "shop"]).States, Model(scaled).Decode(["walk", "shop"]).States);
    }

    [Fact]
    public void SequencesAndStatesAreCollectedInOrder()
    {
        var (model, sequences) = HiddenMarkovModel.Parse(Weather + "# comment\n? walk shop\n? clean\n");

        Assert.Equal(["Rainy", "Sunny"], model.States);
        Assert.Equal(2, sequences.Count);
        Assert.Equal(["walk", "shop"], sequences[0]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("start A : 1\nA emits x : 1\nnot a line\n")]
    [InlineData("start A : x\nA emits x : 1\n")]
    [InlineData("start A : -1\nA emits x : 1\n")]
    [InlineData("start A : 1\nA -> B : 1\nA emits x : 1\n")]
    [InlineData("A emits x : 1\n")]
    [InlineData("start A : 1\nA emits x : 1\n?\n")]
    public void MalformedModelsAreRefused(string text) => Assert.Throws<FormatException>(() => HiddenMarkovModel.Parse(text));

    [Fact]
    public void DecodingNothingIsRefused() => Assert.Throws<ArgumentException>(() => Model().Decode([]));
}
