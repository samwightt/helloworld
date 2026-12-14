using Halcyon.Composition.Hosting.Expansion;

namespace Halcyon.Tests.Composition.Hosting.Expansion;

public class AutoInListsTests
{
    private static readonly string[] Options = ["--x"];

    [Theory]
    [InlineData("auto", "NOW")]
    [InlineData("AUTO", "NOW")]
    [InlineData("a=auto", "a=NOW")]
    [InlineData("a=auto,b=night", "a=NOW,b=night")]
    [InlineData("monday, auto", "monday, NOW")]
    [InlineData("a = auto", "a = NOW")]
    [InlineData("auto,auto", "NOW,NOW")]
    public void Replace_SwapsTheMarkerInEntriesAndPairValues(string value, string expected) =>
        Assert.Equal(["--x", expected], AutoInLists.Replace(["--x", value], Options, "auto", () => "NOW"));

    [Theory]
    [InlineData("automatic")]
    [InlineData("auto=night")]
    [InlineData("night")]
    public void Replace_LeavesOtherEntriesAloneWithoutCallingTheReplacement(string value)
    {
        var args = new[] { "--x", value };

        Assert.Same(args, AutoInLists.Replace(args, Options, "auto", () => throw new InvalidOperationException("Must not be called.")));
    }

    [Fact]
    public void Replace_OnlyTouchesTheNamedOptions() =>
        Assert.Equal(["--y", "auto", "--x", "NOW"], AutoInLists.Replace(["--y", "auto", "--x", "auto"], Options, "auto", () => "NOW"));

    [Fact]
    public void Replace_WithATrailingOptionOrNoArguments_ReturnsThem()
    {
        Assert.Equal(["--x"], AutoInLists.Replace(["--x"], Options, "auto", () => "NOW"));
        Assert.Empty(AutoInLists.Replace([], Options, "auto", () => "NOW"));
    }

    [Fact]
    public void Replace_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => AutoInLists.Replace(null!, Options, "auto", () => ""));
        Assert.Throws<ArgumentNullException>(() => AutoInLists.Replace([], null!, "auto", () => ""));
        Assert.Throws<ArgumentNullException>(() => AutoInLists.Replace([], Options, null!, () => ""));
        Assert.Throws<ArgumentNullException>(() => AutoInLists.Replace([], Options, "auto", null!));
    }
}
