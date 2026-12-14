using Halcyon.Domain.Analysis.Learning;

namespace Halcyon.Tests.Domain.Analysis.Learning;

public class DecisionTreeTests
{
    private const string Golf = "outlook,humidity,wind,play\nsunny,high,weak,no\nsunny,high,strong,no\novercast,high,weak,yes\nrain,high,weak,yes\nrain,normal,weak,yes\nrain,normal,strong,no\novercast,normal,strong,yes\nsunny,high,weak,no\nsunny,normal,weak,yes\nrain,normal,weak,yes\nsunny,normal,strong,yes\novercast,high,strong,yes\novercast,normal,weak,yes\nrain,high,strong,no\n";

    private static DecisionTree Tree(string text = Golf) => DecisionTree.Parse(text).Tree;

    [Fact]
    public void TheClassicGolfTableGrowsTheTextbookTree()
    {
        var tree = Tree();

        Assert.Equal(
            ["outlook?", "  sunny -> humidity?", "    high -> no", "    normal -> yes", "  overcast -> yes", "  rain -> wind?", "    weak -> yes", "    strong -> no"],
            tree.Render());
        Assert.Equal(5, tree.Leaves);
        Assert.Equal(2, tree.Depth);
        Assert.Equal(1, tree.Accuracy);
    }

    [Fact]
    public void PredictFollowsTheBranches()
    {
        var tree = Tree();

        Assert.Equal("yes", tree.Predict(["sunny", "normal", "weak"]));
        Assert.Equal("no", tree.Predict(["rain", "high", "strong"]));
        Assert.Equal("yes", tree.Predict(["overcast", "high", "strong"]));
    }

    [Fact]
    public void AnUnseenValueFallsBackToTheMajorityLabelHere() => Assert.Equal("yes", Tree().Predict(["hail", "high", "weak"]));

    [Fact]
    public void QuestionsAreCollected()
    {
        var (_, questions) = DecisionTree.Parse(Golf + "? sunny high weak\n");

        Assert.Equal([["sunny", "high", "weak"]], questions);
    }

    [Fact]
    public void ASingleLabelIsOneLeaf()
    {
        var tree = Tree("a,b,out\nx,y,same\nz,y,same\n");

        Assert.Equal(["same"], tree.Render());
        Assert.Equal(1, tree.Leaves);
        Assert.Equal(0, tree.Depth);
    }

    [Fact]
    public void ContradictoryRowsStopWhenNoFeatureHelps()
    {
        var tree = Tree("a,out\nx,p\nx,q\nx,p\n");

        Assert.Equal(["p"], tree.Render());
        Assert.InRange(tree.Accuracy, 0.66, 0.67);
    }

    [Fact]
    public void ThePredictedLabelIsTheMostCommonWhenThereIsATie() => Assert.Equal("first", Tree("a,out\nx,first\nx,second\n").Predict(["x"]));

    [Theory]
    [InlineData("")]
    [InlineData("a,out\n")]
    [InlineData("out\nx\n")]
    [InlineData("? x\na,out\nx,y\n")]
    [InlineData("a,b,out\nx,y\n")]
    [InlineData("a,out\nx,y\n? x y\n")]
    public void MalformedTablesAreRefused(string text) => Assert.Throws<FormatException>(() => DecisionTree.Parse(text));

    [Fact]
    public void PredictNeedsOneValuePerFeature() => Assert.Throws<ArgumentException>(() => Tree().Predict(["sunny"]));
}
