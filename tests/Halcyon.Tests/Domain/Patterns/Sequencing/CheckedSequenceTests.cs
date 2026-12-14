using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Domain.Patterns.Sequencing;
using Halcyon.Domain.Patterns;

namespace Halcyon.Tests.Domain.Patterns.Sequencing;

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

    [Fact]
    public void Each_VisitsEveryElementInOrderWithTheState()
    {
        var seen = new List<string>();

        CheckedSequence<string>.Of("a", "b", "c").Each(seen, (item, list) => list.Add(item));

        Assert.Equal(["a", "b", "c"], seen);
    }

    [Fact]
    public void Each_OnAnEmptySequence_DoesNothing()
    {
        var calls = 0;

        CheckedSequence<string>.Of().Each(0, (_, _) => calls++);

        Assert.Equal(0, calls);
    }

    [Fact]
    public void Each_RejectsANullAction() =>
        Assert.Throws<ArgumentNullException>(() => CheckedSequence<string>.Of("a").Each(0, null!));

    [Fact]
    public void Each_StillVisitsLaterElementsAfterAFailure()
    {
        var seen = new List<string>();

        Assert.Throws<InvalidOperationException>(() => CheckedSequence<string>.Of("a", "b", "c").Each(seen, (item, list) =>
        {
            list.Add(item);
            if (item == "b")
            {
                throw new InvalidOperationException();
            }
        }));

        Assert.Equal(["a", "b", "c"], seen);
    }

    [Fact]
    public void Each_RethrowsALoneFailureWithItsOwnTypeAndStack()
    {
        var failure = new InvalidOperationException("only one");

        var thrown = Assert.Throws<InvalidOperationException>(() =>
            CheckedSequence<string>.Of("a", "b").Each(0, (item, _) =>
            {
                if (item == "b")
                {
                    throw failure;
                }
            }));

        Assert.Same(failure, thrown);
        Assert.Contains(nameof(Each_RethrowsALoneFailureWithItsOwnTypeAndStack), thrown.StackTrace);
    }

    [Fact]
    public void Each_GathersSeveralFailuresInVisitingOrder()
    {
        var first = new InvalidOperationException("first");
        var second = new ArgumentException("second");

        var thrown = Assert.ThrowsAny<AggregateException>(() =>
            CheckedSequence<string>.Of("a", "b", "c", "d").Each(0, (item, _) =>
            {
                if (item == "a") { throw first; }
                if (item == "c") { throw second; }
            }));

        Assert.Equal([first, second], thrown.InnerExceptions);
        var broadcast = Assert.IsType<BroadcastFailure>(thrown);
        Assert.Equal([1, 3], broadcast.Positions);
        Assert.Equal(4, broadcast.Members);
        Assert.StartsWith("2 of 4 elements failed: #1 String: first. #3 String: second.", thrown.Message);
    }

    [Fact]
    public void Each_ThrowsNothingWhenNoElementFails()
    {
        var seen = new List<string>();

        CheckedSequence<string>.Of("a", "b").Each(seen, (item, list) => list.Add(item));

        Assert.Equal(["a", "b"], seen);
    }

    [Fact]
    public void Each_StopsAtAFatalFailureWithoutVisitingTheRestOrCollectingIt()
    {
        var visited = new List<string>();

        Assert.Throws<OutOfMemoryException>(() => CheckedSequence<string>.Of("a", "b", "c").Each(visited, (item, list) =>
        {
            list.Add(item);
            if (item == "b")
            {
                throw new OutOfMemoryException();
            }
        }));

        Assert.Equal(["a", "b"], visited);
    }

    [Fact]
    public void Each_DoesNotHideAnEarlierOrdinaryFailureBehindALaterFatalOne() =>
        Assert.Throws<OutOfMemoryException>(() => CheckedSequence<string>.Of("a", "b").Each(0, (item, _) =>
        {
            throw item == "a" ? new InvalidOperationException("ordinary") : new OutOfMemoryException();
        }));

    [Fact]
    public void Of_AcceptsExactlyTheMostItemsAndRefusesOneMore()
    {
        var full = Enumerable.Range(0, CheckedSequence<string>.MostItems).Select(i => $"i{i}").ToArray();

        var sequence = CheckedSequence<string>.Of(full);
        var tooMany = Assert.Throws<ArgumentException>(() => sequence.Then("one more"));

        Assert.Equal(CheckedSequence<string>.MostItems, sequence.Items.Count);
        Assert.Contains("at most 64 items, but 65 were given", tooMany.Message);
        Assert.Contains("String", tooMany.Message);
    }

    [Fact]
    public void EachAndFold_NameTheElementTypeWhenTheirFunctionIsMissing()
    {
        var each = Assert.Throws<ArgumentNullException>(() => CheckedSequence<string>.Of("a").Each(0, null!));
        var fold = Assert.Throws<ArgumentNullException>(() => CheckedSequence<string>.Of("a").Fold(0, null!));

        Assert.Contains("A sequence of String was asked to run a missing action", each.Message);
        Assert.Contains("A sequence of String was asked to fold with a missing step", fold.Message);
    }
}
