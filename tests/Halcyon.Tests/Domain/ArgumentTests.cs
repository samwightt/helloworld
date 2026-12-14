using Halcyon.Domain;

namespace Halcyon.Tests.Domain;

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
 
    [Fact]
    public void NotNull_SaysWhatKindOfObjectWasRequired()
    {
        Recipient? missing = null;

        var thrown = Assert.Throws<ArgumentNullException>(() => Argument.NotNull(missing));

        Assert.StartsWith("A Recipient is required.", thrown.Message);
    }

    [Fact]
    public void NotNull_WithAnOwner_NamesTheOwnerAndTheKindOfObject()
    {
        string? missing = null;

        var thrown = Assert.Throws<ArgumentNullException>(() => Argument.NotNull(missing, typeof(ArgumentTests)));

        Assert.Equal("missing", thrown.ParamName);
        Assert.Contains("An ArgumentTests needs a String, and 'missing' was null.", thrown.Message);
    }

    [Fact]
    public void NotNull_WithAnOwner_ReturnsTheSameInstance()
    {
        var value = new object();

        Assert.Same(value, Argument.NotNull(value, typeof(ArgumentTests)));
    }

    [Fact]
    public void NotNull_WithoutAnOwner_SaysWhatWasRequired()
    {
        string? missing = null;

        Assert.Contains("A String is required.", Assert.Throws<ArgumentNullException>(() => Argument.NotNull(missing)).Message);
    }
}
