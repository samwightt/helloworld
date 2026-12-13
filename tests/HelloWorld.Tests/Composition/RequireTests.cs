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

    [Fact]
    public void NotBlank_ReturnsTheSameText() =>
        Assert.Equal("text", Require.NotBlank("text"));

    [Fact]
    public void NotBlank_ThrowsArgumentNullForNull() =>
        Assert.Throws<ArgumentNullException>(() => Require.NotBlank(null));

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void NotBlank_ThrowsArgumentExceptionForEmptyOrWhiteSpace(string text) =>
        Assert.Throws<ArgumentException>(() => Require.NotBlank(text));

    [Fact]
    public void NotBlank_NamesTheArgumentExpression()
    {
        var label = " ";

        var ex = Assert.Throws<ArgumentException>(() => Require.NotBlank(label));

        Assert.Equal("label", ex.ParamName);
    }

    [Fact]
    public void NoNulls_ReturnsACopyWithTheSameElementsInOrder()
    {
        var source = new List<string> { "a", "b" };

        var copy = Require.NoNulls(source);
        source.Add("c");

        Assert.Equal(["a", "b"], copy);
    }

    [Fact]
    public void NoNulls_ThrowsForANullSequence()
    {
        IEnumerable<string>? missing = null;

        var ex = Assert.Throws<ArgumentNullException>(() => Require.NoNulls(missing!));

        Assert.Equal("missing", ex.ParamName);
    }

    [Fact]
    public void NoNulls_ThrowsForANullElement()
    {
        var items = new string?[] { "a", null };

        var ex = Assert.Throws<ArgumentNullException>(() => Require.NoNulls(items));

        Assert.Equal("items", ex.ParamName);
    }

    [Fact]
    public void NoNulls_AcceptsAnEmptySequence() =>
        Assert.Empty(Require.NoNulls(Array.Empty<string>()));
}
