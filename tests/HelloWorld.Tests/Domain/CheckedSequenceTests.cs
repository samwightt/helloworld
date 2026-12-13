using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class CheckedSequenceTests
{
    [Fact]
    public void Of_Array_KeepsTheElementsInOrder() =>
        Assert.Equal(["a", "b", "c"], CheckedSequence<string>.Of("a", "b", "c").Items);

    [Fact]
    public void Of_Enumerable_KeepsTheElementsInOrder() =>
        Assert.Equal(["x", "y"], CheckedSequence<string>.Of(new List<string> { "x", "y" }).Items);

    [Fact]
    public void Of_Array_CopiesSoLaterChangesAreNotSeen()
    {
        var source = new[] { "a", "b" };
        var sequence = CheckedSequence<string>.Of(source);

        source[0] = "changed";

        Assert.Equal(["a", "b"], sequence.Items);
    }

    [Fact]
    public void Of_MayBeEmpty()
    {
        Assert.Empty(CheckedSequence<string>.Of().Items);
        Assert.Empty(CheckedSequence<string>.Of(Array.Empty<string>().AsEnumerable()).Items);
    }

    [Fact]
    public void Of_RejectsNullsAndNullCollections()
    {
        Assert.Throws<ArgumentNullException>(() => CheckedSequence<string>.Of("a", null!));
        Assert.Throws<ArgumentNullException>(() => CheckedSequence<string>.Of((string[])null!));
        Assert.Throws<ArgumentNullException>(() => CheckedSequence<string>.Of((IEnumerable<string>)null!));
        Assert.Throws<ArgumentNullException>(() => CheckedSequence<string>.Of(new List<string> { "a", null! }));
    }

    [Fact]
    public void Then_AppendsWithoutChangingTheOriginal()
    {
        var original = CheckedSequence<string>.Of("a");

        var grown = original.Then("b");

        Assert.Equal(["a"], original.Items);
        Assert.Equal(["a", "b"], grown.Items);
    }

    [Fact]
    public void Then_RejectsNull() =>
        Assert.Throws<ArgumentNullException>(() => CheckedSequence<string>.Of().Then(null!));

    [Fact]
    public void Fold_ThreadsTheValueThroughEveryElementInOrder() =>
        Assert.Equal("seed-a-b", CheckedSequence<string>.Of("a", "b").Fold("seed", (soFar, item) => soFar + "-" + item));

    [Fact]
    public void Fold_OfAnEmptySequence_ReturnsTheSeed() =>
        Assert.Equal(7, CheckedSequence<string>.Of().Fold(7, (soFar, _) => soFar + 1));

    [Fact]
    public void Fold_RejectsANullStep() =>
        Assert.Throws<ArgumentNullException>(() => CheckedSequence<string>.Of("a").Fold(0, null!));

    [Fact]
    public void Fold_StopsAtTheFirstFailure()
    {
        var visited = new List<string>();

        Assert.Throws<InvalidOperationException>(() => CheckedSequence<string>.Of("a", "b", "c").Fold(0, (soFar, item) =>
        {
            visited.Add(item);
            return item == "b" ? throw new InvalidOperationException() : soFar;
        }));

        Assert.Equal(["a", "b"], visited);
    }
}
