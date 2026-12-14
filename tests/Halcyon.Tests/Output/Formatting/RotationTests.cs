using Halcyon.Output.Formatting;

namespace Halcyon.Tests.Output.Formatting;

public class RotationTests
{
    [Fact]
    public void Next_HandsItemsOutInTurnAndWrapsAround()
    {
        var rotation = new Rotation<string>(["a", "b", "c"]);

        Assert.Equal(["a", "b", "c", "a", "b"], Enumerable.Range(0, 5).Select(_ => rotation.Next()).ToArray());
    }

    [Fact]
    public void Next_WithOneItem_AlwaysGivesIt()
    {
        var rotation = new Rotation<int>([7]);

        Assert.Equal([7, 7, 7], new[] { rotation.Next(), rotation.Next(), rotation.Next() });
    }

    [Fact]
    public void IsEmpty_ReflectsTheItems()
    {
        Assert.True(new Rotation<int>([]).IsEmpty);
        Assert.False(new Rotation<int>([1]).IsEmpty);
    }

    [Fact]
    public void Next_OnAnEmptyRotation_Throws() =>
        Assert.Throws<InvalidOperationException>(() => new Rotation<int>([]).Next());

    [Fact]
    public void Constructor_WithNull_Throws() =>
        Assert.Throws<ArgumentNullException>(() => new Rotation<int>(null!));

    [Fact]
    public void Next_OnSeveralThreads_TakesEveryTurnExactlyOnce()
    {
        var rotation = new Rotation<int>([0, 1, 2, 3]);
        var counts = new int[4];

        Parallel.For(0, 4000, _ => Interlocked.Increment(ref counts[rotation.Next()]));

        Assert.Equal([1000, 1000, 1000, 1000], counts);
    }
}
