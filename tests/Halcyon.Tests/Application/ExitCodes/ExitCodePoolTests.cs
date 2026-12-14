using Halcyon.Domain.Patterns.Lazy;
using Halcyon.Application.ExitCodes;

namespace Halcyon.Tests.Application.ExitCodes;

public class ExitCodePoolTests
{
    [Fact]
    public void Get_ReturnsTheSameInstanceForTheSameValue() =>
        Assert.Same(ExitCodePool.Shared.Get(42), ExitCodePool.Shared.Get(42));

    [Fact]
    public void Get_ReturnsACodeWithTheRequestedValueForEveryValueInTheRange()
    {
        for (var value = ExitCodeRange.Process.Min; value <= ExitCodeRange.Process.Max; value++)
        {
            Assert.Equal(value, ExitCodePool.Shared.Get(value).Value);
        }
    }

    [Fact]
    public void Get_GivesEveryValueItsOwnInstance()
    {
        var distinct = Enumerable.Range(0, 256).Select(ExitCodePool.Shared.Get).Distinct(ReferenceEqualityComparer.Instance).Count();

        Assert.Equal(256, distinct);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(256)]
    public void Get_RefusesValuesOutsideTheRange(int value) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => ExitCodePool.Shared.Get(value));

    [Fact]
    public void WellKnownCodes_AreTheSharedInstances()
    {
        Assert.Same(ExitCodePool.Shared.Get(0), ExitCode.Success);
        Assert.Same(ExitCodePool.Shared.Get(1), ExitCode.Failure);
    }

    [Fact]
    public void Of_ReturnsTheSharedInstance() =>
        Assert.Same(ExitCodePool.Shared.Get(7), ExitCode.Of(7));

    [Fact]
    public void Constructor_StillMakesAnEqualButSeparateCode()
    {
        var made = new ExitCode(7);

        Assert.Equal(ExitCode.Of(7), made);
        Assert.NotSame(ExitCode.Of(7), made);
    }

    [Fact]
    public void Get_UnderRacingReaders_AlwaysSeesTheSameInstance()
    {
        var seen = Enumerable.Range(0, 200).AsParallel().Select(_ => ExitCodePool.Shared.Get(3)).Distinct().Count();

        Assert.Equal(1, seen);
    }

    [Fact]
    public void Get_RefusesAMakerThatMakesTheWrongCode()
    {
        var pool = new ExitCodePool(ExitCodeRange.Process, value => new ExitCode(value + 1 > 255 ? 0 : value + 1));

        var failure = Assert.Throws<LazyTableException>(() => pool.Get(7));

        Assert.Contains("asked for 7 but made 8", failure.InnerException!.Message);
    }

    [Theory]
    [InlineData(7, 3, "-4 away")]
    [InlineData(7, 9, "+2 away")]
    public void Get_SaysHowFarOffTheWrongCodeWasAndThatItWouldBeMixedUp(int asked, int made, string away)
    {
        var pool = new ExitCodePool(ExitCodeRange.Process, _ => new ExitCode(made));

        var failure = Assert.Throws<LazyTableException>(() => pool.Get(asked));

        Assert.Contains(away, failure.InnerException!.Message);
        Assert.Contains("exit statuses would be mixed up", failure.InnerException.Message);
        Assert.Contains("The exit code maker (ExitCodePoolTests", failure.InnerException.Message);
    }

    [Fact]
    public void Get_RefusesAMakerThatMakesNothing()
    {
        var pool = new ExitCodePool(ExitCodeRange.Process, _ => null!);

        var failure = Assert.Throws<LazyTableException>(() => pool.Get(7));

        Assert.Contains("made nothing", failure.InnerException!.Message);
    }

    [Fact]
    public void Get_UsesTheGivenMakerOncePerValue()
    {
        var calls = 0;
        var pool = new ExitCodePool(ExitCodeRange.Process, value => { calls++; return new ExitCode(value); });

        Assert.Same(pool.Get(9), pool.Get(9));
        Assert.Equal(1, calls);
    }

    [Fact]
    public void Constructor_RefusesNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => new ExitCodePool(null!, v => new ExitCode(v)));
        Assert.Throws<ArgumentNullException>(() => new ExitCodePool(ExitCodeRange.Process, null!));
    }
}
