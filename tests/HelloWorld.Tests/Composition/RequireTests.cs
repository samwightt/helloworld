using HelloWorld.Composition;

namespace HelloWorld.Tests.Composition;

public class RequireTests
{
    [Fact]
    public void NotNull_ReturnsTheSameInstance()
    {
        var value = new object();

        Assert.Same(value, Require.NotNull(value));
    }

    [Fact]
    public void NotNull_ThrowsForNull() =>
        Assert.Throws<ArgumentNullException>(() => Require.NotNull<object>(null));

    [Fact]
    public void NotNull_NamesTheArgumentExpression()
    {
        string? missing = null;

        var ex = Assert.Throws<ArgumentNullException>(() => Require.NotNull(missing));

        Assert.Equal("missing", ex.ParamName);
    }
}
