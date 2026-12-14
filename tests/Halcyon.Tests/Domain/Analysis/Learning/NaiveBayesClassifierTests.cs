using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Tests.Domain.Analysis.Learning;

public class NaiveBayesClassifierTests
{
    private const string Training = "spam: win a free prize now\nspam: free money click now\nspam: claim your prize money\nham: meeting at noon tomorrow\nham: lunch with the team today\nham: project meeting notes attached\n";

    [Fact]
    public void ItLabelsTextsByTheirWords()
    {
        var (classifier, _) = NaiveBayesClassifier.Parse(Training);

        Assert.Equal("spam", classifier.Classify("free prize inside")[0].Label);
        Assert.Equal("ham", classifier.Classify("team meeting at noon")[0].Label);
    }

    [Fact]
    public void ProbabilitiesAddUpToOneMostLikelyFirst()
    {
        var scores = NaiveBayesClassifier.Parse(Training).Classifier.Classify("free money");

        Assert.Equal(1, scores.Sum(score => score.Probability), 9);
        Assert.True(scores[0].Probability >= scores[1].Probability);
        Assert.Equal("spam", scores[0].Label);
    }

    [Fact]
    public void UnknownWordsFallBackToThePriors()
    {
        var (classifier, _) = NaiveBayesClassifier.Parse("a: x\na: y\na: z\nb: w\n");

        var scores = classifier.Classify("unseen words only");

        Assert.Equal("a", scores[0].Label);
        Assert.Equal(0.75, scores[0].Probability, 9);
    }

    [Fact]
    public void QuestionsAreCollectedInOrderAndCommentsSkipped()
    {
        var (_, questions) = NaiveBayesClassifier.Parse("# data\na: one\nb: two\n? first one\n\n? second: two\n");

        Assert.Equal(["first one", "second: two"], questions);
    }

    [Fact]
    public void LabelsKeepTheirFirstSeenOrder()
    {
        var (classifier, _) = NaiveBayesClassifier.Parse("z: one\na: two\nz: three");

        Assert.Equal(["z", "a"], classifier.Labels);
        Assert.Equal(3, classifier.Count);
    }

    [Fact]
    public void LeaveOneOutAccuracyIsBetweenZeroAndOne()
    {
        var accuracy = NaiveBayesClassifier.Parse(Training).Classifier.LeaveOneOutAccuracy();

        Assert.InRange(accuracy, 0.6, 1);
    }

    [Fact]
    public void ASingletonLabelCannotBeValidatedAndCountsAsWrong()
    {
        var accuracy = NaiveBayesClassifier.Parse("a: one two\na: one three\nb: lonely").Classifier.LeaveOneOutAccuracy();

        Assert.True(accuracy < 1);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a: only one label\n")]
    [InlineData("a: x\nb: y\nnot a line\n")]
    [InlineData("a: x\nb: !!!\n")]
    [InlineData(": text\nb: y\n")]
    public void MalformedTrainingIsRefused(string text) => Assert.Throws<FormatException>(() => NaiveBayesClassifier.Parse(text));
}
