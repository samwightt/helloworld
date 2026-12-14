using Halcyon.Domain.Patterns.Concurrency.Holders;
using Halcyon.Domain.Patterns.Lazy;

namespace Halcyon.Tests.Domain.Patterns.Lazy;

public class BoundedMemoTests
{
    private sealed class Box(int key)
    {
        public int Key { get; } = key;
    }

    private static Func<int, Box?> Counting(List<int> made) => key =>
    {
        made.Add(key);
        return new Box(key);
    };

    [Fact]
    public void GetOrCreate_CreatesOnceAndRemembersWhileThereIsRoom()
    {
        var made = new List<int>();
        var memo = BoundedMemo<int, Box>.Holding(2);

        var first = memo.GetOrCreate(1, Counting(made));
        var again = memo.GetOrCreate(1, Counting(made));

        Assert.Same(first, again);
        Assert.Equal([1], made);
    }

    [Fact]
    public void GetOrCreate_ForgetsTheLeastRecentlyUsedKeyWhenFull()
    {
        var made = new List<int>();
        var memo = BoundedMemo<int, Box>.Holding(2);
        memo.GetOrCreate(1, Counting(made));
        memo.GetOrCreate(2, Counting(made));
        memo.GetOrCreate(1, Counting(made));
        memo.GetOrCreate(3, Counting(made));

        memo.GetOrCreate(1, Counting(made));
        memo.GetOrCreate(2, Counting(made));

        Assert.Equal([1, 2, 3, 2], made);
    }

    [Fact]
    public void GetOrCreate_RemembersNothingWhenCreationFails()
    {
        var memo = BoundedMemo<int, Box>.Holding(2);
        Assert.Throws<IOException>(() => memo.GetOrCreate(1, _ => throw new IOException("boom")));

        var made = new List<int>();
        memo.GetOrCreate(1, Counting(made));

        Assert.Equal([1], made);
    }

    [Fact]
    public void GetOrCreate_NamesTheKeyTypeWhenCreationMakesNothing()
    {
        var failure = Assert.Throws<InvalidOperationException>(() => BoundedMemo<int, Box>.Holding(1).GetOrCreate(7, _ => null));

        Assert.Equal("The memo's creation produced nothing for a Int32 key (a lambda in BoundedMemoTests made it).", failure.Message);
    }

    [Fact]
    public void GetOrCreate_UnderRacingCallers_CreatesEachKeyOnce()
    {
        var created = 0;
        var memo = BoundedMemo<int, Box>.Holding(4);

        var boxes = Enumerable.Range(0, 16).AsParallel()
            .Select(_ => memo.GetOrCreate(5, key =>
            {
                Interlocked.Increment(ref created);
                return new Box(key);
            }))
            .ToArray();

        Assert.Equal(1, created);
        Assert.All(boxes, box => Assert.Same(boxes[0], box));
    }

    [Fact]
    public void Holding_RejectsACapacityThatIsNotPositive() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BoundedMemo<int, Box>.Holding(0));

    [Fact]
    public void GetOrCreate_RejectsMissingArguments()
    {
        var memo = BoundedMemo<string, Box>.Holding(1);

        Assert.Throws<ArgumentNullException>(() => memo.GetOrCreate(null!, _ => new Box(0)));
        Assert.Throws<ArgumentNullException>(() => memo.GetOrCreate("k", null!));
    }

    [Fact]
    public void GetOrCreate_RefusesACreationThatAsksTheSameMemoAndStaysUsableAfterwards()
    {
        var memo = BoundedMemo<int, Box>.Holding(2);

        var failure = Assert.Throws<InvalidOperationException>(() => memo.GetOrCreate(1, key => memo.GetOrCreate(key + 1, k => new Box(k))));

        Assert.Equal("A Box was requested from the memo while the memo was creating one. It is being re-entered on the thread that is already running it.", failure.Message);
        Assert.Equal(3, memo.GetOrCreate(3, k => new Box(k)).Key);
    }

    [Fact]
    public void GetOrCreate_NamesTheTypesInvolvedWhenAnArgumentIsMissing()
    {
        var memo = BoundedMemo<string, Box>.Holding(1);

        var key = Assert.Throws<ArgumentNullException>(() => memo.GetOrCreate(null!, _ => new Box(0)));
        var create = Assert.Throws<ArgumentNullException>(() => memo.GetOrCreate("k", null!));

        Assert.Contains("missing String key", key.Message);
        Assert.Contains("cannot make a Box without a function to make it with", create.Message);
    }

    [Fact]
    public void Holding_NamesTheCapacityItRefused() =>
        Assert.Contains("A bounded memo's capacity must be positive, but was 0.", Assert.Throws<ArgumentOutOfRangeException>(() => BoundedMemo<int, Box>.Holding(0)).Message);
}
