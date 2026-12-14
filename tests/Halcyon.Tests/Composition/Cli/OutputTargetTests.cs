using Halcyon.Composition.Cli;

namespace Halcyon.Tests.Composition.Cli;

public class OutputTargetTests
{
    [Fact]
    public void Screen_HasNoPathAndNeverAppends()
    {
        Assert.Null(OutputTarget.Screen.Path);
        Assert.False(OutputTarget.Screen.Append);
    }

    [Fact]
    public void File_NamesThePathAndReplacesByDefault()
    {
        Assert.Equal("out.txt", OutputTarget.File("out.txt").Path);
        Assert.False(OutputTarget.File("out.txt").Append);
    }

    [Fact]
    public void File_CanAppend() =>
        Assert.True(OutputTarget.File("out.txt", append: true).Append);

    [Fact]
    public void Equality_IsByValue()
    {
        Assert.Equal(OutputTarget.File("a", true), OutputTarget.File("a", true));
        Assert.NotEqual(OutputTarget.File("a", true), OutputTarget.File("a", false));
        Assert.NotEqual(OutputTarget.File("a"), OutputTarget.Screen);
    }

    [Fact]
    public void File_RejectsNull() =>
        Assert.Equal("path", Assert.Throws<ArgumentNullException>(() => OutputTarget.File(null!)).ParamName);
}
