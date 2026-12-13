using HelloWorld.Application;

namespace HelloWorld.Tests.Application;

public class ArgumentTests
{
    [Fact]
    public void NotNull_ReturnsTheSameInstance()
    {
        var value = new object();

        Assert.Same(value, Argument.NotNull(value));
    }

    [Fact]
    public void NotNull_RejectsNullAndNamesTheArgumentExpression()
    {
        string? missing = null;

        var thrown = Assert.Throws<ArgumentNullException>(() => Argument.NotNull(missing));

        Assert.Equal("missing", thrown.ParamName);
    }
}
