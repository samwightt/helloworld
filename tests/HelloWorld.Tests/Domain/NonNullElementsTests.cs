using HelloWorld.Domain;

namespace HelloWorld.Tests.Domain;

public class NonNullElementsTests
{
    [Fact]
    public void Copy_ReturnsANewArrayWithTheSameElements()
    {
        var items = new[] { "a", "b" };

        var copy = NonNullElements.Copy(items);

        Assert.Equal(items, copy);
        Assert.NotSame(items, copy);
    }

    [Fact]
    public void Copy_IsUnaffectedByLaterChangesToTheOriginal()
    {
        var items = new[] { "a", "b" };
        var copy = NonNullElements.Copy(items);

        items[0] = "z";

        Assert.Equal(["a", "b"], copy);
    }

    [Fact]
    public void Copy_AcceptsAnEmptyArray() =>
        Assert.Empty(NonNullElements.Copy(Array.Empty<string>()));

    [Fact]
    public void Copy_RejectsANullArrayNamingTheArgument()
    {
        string[] missing = null!;

        var failure = Assert.Throws<ArgumentNullException>(() => NonNullElements.Copy(missing));

        Assert.Equal("missing", failure.ParamName);
    }

    [Fact]
    public void Copy_RejectsNullElements()
    {
        var items = new string?[] { "a", null }!;

        var failure = Assert.Throws<ArgumentNullException>(() => NonNullElements.Copy(items));

        Assert.Equal("items", failure.ParamName);
    }
}
