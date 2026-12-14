using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Tests.Domain.Analysis.Learning;

public class LinearClassifierTests
{
    private const string Separable = "1 1 a\n1 2 a\n2 1 a\n2 2 a\n6 6 b\n6 7 b\n7 6 b\n7 7 b\n";

    [Theory]
    [InlineData((int)LinearLearner.Logistic)]
    [InlineData((int)LinearLearner.Perceptron)]
    public void ASeparableProblemIsLearnedPerfectly(int learner)
    {
        var classifier = LinearClassifier.Learn(Separable, (LinearLearner)learner);

        Assert.Equal(1, classifier.Accuracy);
        Assert.Equal(0, classifier.Side(0, 0));
        Assert.Equal(1, classifier.Side(9, 9));
        Assert.Equal(["a", "b"], classifier.Labels);
    }

    [Fact]
    public void ThePerceptronStopsAsSoonAsNothingIsWrong() => Assert.True(LinearClassifier.Learn(Separable, LinearLearner.Perceptron).Rounds < 20);

    [Fact]
    public void LogisticRegressionAlwaysRunsItsFullPasses() => Assert.Equal(800, LinearClassifier.Learn(Separable, LinearLearner.Logistic).Rounds);

    [Fact]
    public void ANoisyProblemIsMostlyRight()
    {
        var random = new Random(4);
        var lines = Enumerable.Range(0, 100).Select(i => $"{random.NextDouble() * 3 + (i % 2) * 2} {random.NextDouble() * 3 + (i % 2) * 2} {(i % 2 == 0 ? "lo" : "hi")}");

        Assert.InRange(LinearClassifier.Learn(string.Join('\n', lines), LinearLearner.Logistic).Accuracy, 0.8, 1);
    }

    [Fact]
    public void XorCannotBeSeparatedByALine()
    {
        var classifier = LinearClassifier.Learn("0 0 a\n1 1 a\n0 1 b\n1 0 b\n", LinearLearner.Perceptron);

        Assert.True(classifier.Accuracy < 1);
        Assert.Equal(1000, classifier.Rounds);
    }

    [Fact]
    public void TheEquationIsInOriginalCoordinates()
    {
        var classifier = LinearClassifier.Learn("0 0 a\n0 1 a\n10 0 b\n10 1 b\n", LinearLearner.Logistic);

        Assert.Matches(@"^\d+\.\d+\*x [+-] \d+(\.\d+)?\*y [+-] \d+\.\d+ = 0$", classifier.Equation());
        Assert.Equal(0, classifier.Side(2, 0.5));
        Assert.Equal(1, classifier.Side(8, 0.5));
    }

    [Fact]
    public void RenderShadesSidesAndMarksPoints()
    {
        var lines = LinearClassifier.Learn(Separable, LinearLearner.Logistic).Render(30, 10);
        var picture = string.Join('\n', lines);

        Assert.Equal(10, lines.Count);
        Assert.Contains('o', picture);
        Assert.Contains('x', picture);
        Assert.Contains('.', picture);
    }

    [Fact]
    public void ConstantCoordinatesDoNotBreakScaling() => Assert.Equal(1, LinearClassifier.Learn("1 5 a\n2 5 a\n8 5 b\n9 5 b\n", LinearLearner.Perceptron).Accuracy);

    [Theory]
    [InlineData("")]
    [InlineData("1 2 a\n3 4 a\n")]
    [InlineData("1 2 a\n3 4 b\n5 6 c\n")]
    [InlineData("1 2\n")]
    [InlineData("x 2 a\n3 4 b\n")]
    public void MalformedProblemsAreRefused(string text) => Assert.Throws<FormatException>(() => LinearClassifier.Learn(text, LinearLearner.Logistic));

    [Fact]
    public void BadRenderSizesAreRefused()
    {
        var classifier = LinearClassifier.Learn(Separable, LinearLearner.Logistic);

        Assert.Throws<ArgumentOutOfRangeException>(() => classifier.Render(9, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => classifier.Render(30, 101));
    }
}
