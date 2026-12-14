using Halcyon.Composition.Support;
using Halcyon.Composition;

namespace Halcyon.Tests.Composition.Support;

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
    public void NotNull_SaysWhatKindOfObjectWasRequired()
    {
        string? missing = null;

        var thrown = Assert.Throws<ArgumentNullException>(() => Require.NotNull(missing));

        Assert.StartsWith("A String is required.", thrown.Message);
    }

    [Fact]
    public void NotNullFor_NamesTheOwnerAndTheTypeNeeded()
    {
        var failure = Assert.Throws<ArgumentNullException>(() => Require.NotNull<string>(null, typeof(RequireTests)));

        Assert.Equal("null", failure.ParamName);
        Assert.Contains("A RequireTests needs a String, and 'null' was null.", failure.Message);
    }

    [Fact]
    public void NotNullFor_ReturnsThePresentValue() =>
        Assert.Equal("x", Require.NotNull("x", typeof(RequireTests)));
}
