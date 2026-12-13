using HelloWorld.Output;

namespace HelloWorld.Tests.Output;

public class ScopedFlagTests
{
    [Fact]
    public void IsRaised_IsFalseToBeginWith() => Assert.False(new ScopedFlag().IsRaised);

    [Fact]
    public void Hold_RaisesTheFlagWhileTheWorkRuns()
    {
        var flag = new ScopedFlag();
        var raisedDuring = false;

        flag.Hold(flag, f => raisedDuring = f.IsRaised);

        Assert.True(raisedDuring);
    }

    [Fact]
    public void Hold_LowersTheFlagAfterTheWork()
    {
        var flag = new ScopedFlag();

        flag.Hold("x", _ => { });

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void Hold_LowersTheFlagWhenTheWorkThrows()
    {
        var flag = new ScopedFlag();

        Assert.Throws<InvalidOperationException>(() => flag.Hold("x", _ => throw new InvalidOperationException()));

        Assert.False(flag.IsRaised);
    }

    [Fact]
    public void Hold_HandsTheStateToTheWork()
    {
        string? seen = null;

        new ScopedFlag().Hold("state", s => seen = s);

        Assert.Equal("state", seen);
    }

    [Fact]
    public void Hold_RejectsNullWorkWithoutRaisingTheFlag()
    {
        var flag = new ScopedFlag();

        Assert.Throws<ArgumentNullException>(() => flag.Hold("x", null!));

        Assert.False(flag.IsRaised);
    }
}
